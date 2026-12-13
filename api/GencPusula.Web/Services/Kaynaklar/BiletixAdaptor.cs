using System.Text.RegularExpressions;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

// Biletix: event sitemap'inde 6000+ URL; desen /etkinlik/<kod>/TURKIYE/tr/<baslik>-<gg-aa-yyyy>-<sehir>
// Baslik/tarih/sehir slug'dan cikarilir (detay sayfasi JS, LD yok).
public class BiletixAdaptor : IKaynakAdaptor
{
    public const string SitemapUrl = "https://www.biletix.com/wbtxapi/api/v1/siteMap/event";

    private static readonly Regex BaglantiRegex = new(
        "<loc>(https://www\\.biletix\\.com/etkinlik/[^<]+/TURKIYE/tr/[^<]+)-(\\d{2})-(\\d{2})-(\\d{4})-([a-z]+)</loc>",
        RegexOptions.Compiled);

    private const int AzamiKayit = 12;

    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var sitemap = await http.GetStringAsync(SitemapUrl);
        return MetindenAyristir(sitemap);
    }

    public static List<Firsat> MetindenAyristir(string sitemap)
    {
        var liste = new List<Firsat>();

        foreach (Match m in BaglantiRegex.Matches(sitemap))
        {
            var url = m.Groups[1].Value + $"-{m.Groups[2].Value}-{m.Groups[3].Value}-{m.Groups[4].Value}-{m.Groups[5].Value}";
            if (url.Contains("upsell")) continue;

            var tarih = new DateTime(
                int.Parse(m.Groups[4].Value), int.Parse(m.Groups[3].Value), int.Parse(m.Groups[2].Value),
                0, 0, 0, DateTimeKind.Utc);
            if (tarih < DateTime.UtcNow.Date) continue;

            var slug = m.Groups[1].Value.Split("/tr/").Last();
            var baslik = string.Join(" ", slug.Split('-').Select(KelimeBuyut));

            liste.Add(new Firsat
            {
                Baslik = baslik,
                Aciklama = KaynakYardimci.Kisalt(
                    $"{baslik} - Biletix etkinliği. Detay ve bilet için kaynak bağlantısını ziyaret edin."),
                KaynakBaglantisi = url,
                FirsatTuru = "Etkinlik",
                Sehir = SehirDuzelt(m.Groups[5].Value),
                SonBasvuruTarihi = tarih
            });

            if (liste.Count >= AzamiKayit) break;
        }

        return liste;
    }

    // Slug sehirleri ASCII katlanmis gelir (istanbul, izmir); ilk harfi Turkce kuraliyla buyut.
    private static string KelimeBuyut(string kelime) =>
        kelime.Length == 0 ? kelime : kelime[0] switch
        {
            'i' => "İ" + kelime[1..],
            'ı' => "I" + kelime[1..],
            _ => char.ToUpperInvariant(kelime[0]) + kelime[1..]
        };

    private static string SehirDuzelt(string sehir) => KelimeBuyut(sehir);
}
