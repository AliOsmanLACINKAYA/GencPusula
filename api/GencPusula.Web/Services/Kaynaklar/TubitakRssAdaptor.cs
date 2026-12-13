using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

public class TubitakRssAdaptor : IKaynakAdaptor
{
    public const string FeedUrl = "https://tubitak.gov.tr/tr/rss.xml";

    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var xml = await http.GetStringAsync(FeedUrl);
        var liste = MetindenAyristir(xml);

        // RSS şart içermez; burs öğelerinde detay sayfasındaki koşullardan çıkarılabilenleri doldur.
        foreach (var f in liste.Where(f => f.FirsatTuru == "Burs"))
        {
            try
            {
                var detayHtml = await http.GetStringAsync(f.KaynakBaglantisi);
                SartlariDoldur(f, KaynakYardimci.HtmlTemizle(detayHtml));
            }
            catch (HttpRequestException) { }
        }

        return liste;
    }

    public static void SartlariDoldur(Firsat f, string detayMetni)
    {
        if (f.GerekliSinif == null)
        {
            f.GerekliSinif = f.Baslik switch
            {
                var b when b.Contains("Yüksek Lisans") => "Yüksek Lisans",
                var b when b.Contains("Doktora Sonrası") => null,
                var b when b.Contains("Doktora") => "Doktora",
                var b when b.Contains("Lisans") && !b.Contains("Lisansüstü") => "Lisans",
                _ => null
            };
        }

        if (!f.MinNotOrtalamasi.HasValue)
        {
            var m = Regex.Match(detayMetni,
                @"(?:AGNO|genel not ortalaması|not ortalaması)[^0-9]{0,40}?(\d[.,]\d{2})",
                RegexOptions.IgnoreCase);
            if (m.Success
                && decimal.TryParse(m.Groups[1].Value.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var not)
                && not is >= 0m and <= 4m)
                f.MinNotOrtalamasi = not;
        }

        if (f.GerekliDilSeviyesi == null)
        {
            var m = Regex.Match(detayMetni,
                @"(?:dil seviyesi|YDS|YÖKDİL)[^A-Za-z0-9]{0,15}([ABC][12])\b",
                RegexOptions.IgnoreCase);
            if (m.Success) f.GerekliDilSeviyesi = m.Groups[1].Value.ToUpperInvariant();
        }
    }

    public static List<Firsat> MetindenAyristir(string xml)
    {
        var liste = new List<Firsat>();

        foreach (var item in XDocument.Parse(xml).Descendants("item"))
        {
            var baslik = item.Element("title")?.Value.Trim() ?? "";
            var link = item.Element("link")?.Value.Trim() ?? "";
            if (baslik.Length == 0 || link.Length == 0) continue;

            var pubDate = item.Element("pubDate")?.Value ?? "";
            var tarih = DateTimeOffset.TryParse(
                    pubDate, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var dto)
                ? dto.UtcDateTime.Date
                : DateTime.UtcNow.Date;

            // Burs programlari 14 gunluk pencerede tutulur; diger duyurular yalniz bugunku.
            var tur = TurBelirle(baslik);
            var esik = tur == "Burs" ? DateTime.UtcNow.Date.AddDays(-14) : DateTime.UtcNow.Date;
            if (tarih < esik) continue;

            var aciklama = KaynakYardimci.Kisalt(item.Element("description")?.Value, 1500);
            if (aciklama.StartsWith(baslik, StringComparison.Ordinal))
                aciklama = aciklama[baslik.Length..].TrimStart(' ', '-', ':');

            liste.Add(new Firsat
            {
                Baslik = baslik,
                Aciklama = aciklama,
                KaynakBaglantisi = link,
                FirsatTuru = tur,
                Sehir = "Türkiye Geneli",
                SonBasvuruTarihi = tarih
            });
        }

        return liste;
    }

    private static string TurBelirle(string baslik) =>
        UygunlukKurallari.Sadele(baslik) switch
        {
            var s when s.Contains("burs") => "Burs",
            var s when s.Contains("staj") => "Staj",
            var s when s.Contains("yarisma") => "Yarisma",
            _ => "Etkinlik"
        };
}
