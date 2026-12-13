using System.Globalization;
using System.Text.RegularExpressions;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

// TEV duyurulari: liste sayfasindaki duyuru/tr/<id>/<slug> baglantilari.
// Detayda basvuru tarih araligi metin icinde ("14 Eylül-8 Ekim 2026") yer alir.
public class TevAdaptor : IKaynakAdaptor
{
    public const string ListeUrl = "https://www.tev.org.tr/duyurular";

    private static readonly Regex BaglantiRegex =
        new("href=\"(?:\\.\\./)*(duyuru/tr/\\d+/[^\"']+)\"", RegexOptions.Compiled);

    private static readonly Regex BaslikRegex =
        new("<title>(.*?)</title>", RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex TarihAraligiRegex = new(
        @"\d{1,2}\s+(?:Ocak|Şubat|Mart|Nisan|Mayıs|Haziran|Temmuz|Ağustos|Eylül|Ekim|Kasım|Aralık)\s*-\s*(?<gun>\d{1,2})\s+(?<ay>Ocak|Şubat|Mart|Nisan|Mayıs|Haziran|Temmuz|Ağustos|Eylül|Ekim|Kasım|Aralık)\s+(?<yil>\d{4})",
        RegexOptions.Compiled);

    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var listeHtml = await http.GetStringAsync(ListeUrl);
        return await KaynakYardimci.DetaylariCekAsync(http, BaglantilariCikar(listeHtml), DetaydanAyristir);
    }

    public static List<string> BaglantilariCikar(string html) =>
        BaglantiRegex.Matches(html).Select(m => $"https://www.tev.org.tr/{m.Groups[1].Value}")
            .Distinct().ToList();

    public static Firsat? DetaydanAyristir(string html, string url)
    {
        var baslik = KaynakYardimci.HtmlTemizle(BaslikRegex.Match(html).Groups[1].Value)
            .Replace("TEV - ", "").Trim();
        var tarih = BitisTarihiParse(KaynakYardimci.HtmlTemizle(html));
        if (baslik.Length == 0 || tarih == null || tarih.Value < DateTime.UtcNow.Date) return null;

        return new Firsat
        {
            Baslik = baslik,
            Aciklama = KaynakYardimci.Kisalt(
                $"{baslik} - TEV burs duyurusu. Başvuru bitiş tarihi: {tarih.Value:dd.MM.yyyy}. Detay için kaynak bağlantısını ziyaret edin."),
            KaynakBaglantisi = url,
            FirsatTuru = "Burs",
            Sehir = "Türkiye Geneli",
            SonBasvuruTarihi = tarih.Value,
            GerekliSinif = SinifCikar(baslik, KaynakYardimci.HtmlTemizle(html))
        };
    }

    // Basliktaki seviye veya metindeki "1. sinif, 2. sinif" deseni; yoksa Lisans varsayimi.
    public static string? SinifCikar(string baslik, string metin)
    {
        var yuksekLisans = baslik.Contains("Yüksek Lisans");
        var doktora = baslik.Contains("Doktora");
        if (yuksekLisans && doktora) return null;
        if (yuksekLisans) return "Yüksek Lisans";
        if (doktora) return "Doktora";

        var siniflar = new List<string>();
        if (metin.Contains("hazırlık")) siniflar.Add("Hazırlık");
        siniflar.AddRange(Regex.Matches(metin, @"(\d)\.\s*sınıf").Select(m => m.Groups[1].Value)
            .Distinct().OrderBy(x => x).Select(x => $"{x}. Sınıf"));

        return siniflar.Count > 0 ? string.Join(", ", siniflar) : "Lisans";
    }

    // "14 Eylül-8 Ekim 2026" -> 2026-10-08 (aralik yoksa tek tarih de kabul edilir)
    public static DateTime? BitisTarihiParse(string metin)
    {
        var m = TarihAraligiRegex.Match(metin);
        if (!m.Success) return null;

        var bicim = $"{m.Groups["gun"].Value} {m.Groups["ay"].Value} {m.Groups["yil"].Value}";
        return DateTime.TryParseExact(bicim, "d MMMM yyyy",
            CultureInfo.GetCultureInfo("tr-TR"), DateTimeStyles.None, out var d)
            ? DateTime.SpecifyKind(d.Date, DateTimeKind.Utc)
            : null;
    }
}
