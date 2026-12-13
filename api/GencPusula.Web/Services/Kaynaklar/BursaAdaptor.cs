using System.Globalization;
using System.Text.RegularExpressions;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

// Bursa Buyuksehir Belediyesi etkinlikleri: ana sayfadaki /etkinlik/<slug> baglantilari,
// detayda baslik + tarih araligi ("11.12.2026 - 15.12.2026") metin icinde yer alir.
public class BursaAdaptor : IKaynakAdaptor
{
    public const string ListeUrl = "https://www.bursa.bel.tr/";

    private static readonly Regex BaglantiRegex =
        new("href=\"(/etkinlik/[^\"]+)\"", RegexOptions.Compiled);

    private static readonly Regex BaslikRegex =
        new("<title>(.*?)</title>", RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex TarihRegex =
        new("(\\d{2}\\.\\d{2}\\.\\d{4})(?:\\s*-\\s*\\d{2}\\.\\d{2}\\.\\d{4})?", RegexOptions.Compiled);

    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var listeHtml = await http.GetStringAsync(ListeUrl);
        return await KaynakYardimci.DetaylariCekAsync(http, BaglantilariCikar(listeHtml), DetaydanAyristir);
    }

    public static List<string> BaglantilariCikar(string html) =>
        BaglantiRegex.Matches(html).Select(m => $"https://www.bursa.bel.tr{m.Groups[1].Value}")
            .Distinct().Take(12).ToList();

    public static Firsat? DetaydanAyristir(string html, string url)
    {
        var baslik = KaynakYardimci.HtmlTemizle(BaslikRegex.Match(html).Groups[1].Value)
            .Replace(" - Bursa Büyükşehir Belediyesi", "").Trim();
        var metin = KaynakYardimci.HtmlTemizle(html);
        var tarih = TarihParse(metin);
        if (baslik.Length == 0 || tarih == null || tarih.Value < DateTime.UtcNow.Date) return null;

        var baslangic = metin.LastIndexOf(baslik, StringComparison.Ordinal);
        var aciklama = baslangic >= 0 ? metin[baslangic..] : metin;

        return new Firsat
        {
            Baslik = baslik,
            Aciklama = KaynakYardimci.Kisalt(aciklama),
            KaynakBaglantisi = url,
            FirsatTuru = "Etkinlik",
            Sehir = "Bursa",
            SonBasvuruTarihi = tarih.Value
        };
    }

    public static DateTime? TarihParse(string metin)
    {
        var m = TarihRegex.Match(metin);
        if (!m.Success) return null;

        return DateTime.TryParseExact(m.Groups[1].Value, "dd.MM.yyyy",
            CultureInfo.GetCultureInfo("tr-TR"), DateTimeStyles.None, out var d)
            ? DateTime.SpecifyKind(d.Date, DateTimeKind.Utc)
            : null;
    }
}
