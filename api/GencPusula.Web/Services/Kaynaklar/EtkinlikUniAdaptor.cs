using System.Globalization;
using System.Text.RegularExpressions;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

// Universite etkinlik sayfalari: liste sayfasindaki detay baglantilari cekilir,
// baslik <title>'dan, tarih detay metnindeki ilk DD.MM.YYYY deseninden alinir.
public class EtkinlikUniAdaptor(
    string listeUrl,
    Regex baglantiRegex,
    string sehir,
    string? tabanUrl = null) : IKaynakAdaptor
{
    private static readonly Regex BaslikRegex =
        new("<title>(.*?)</title>", RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex BaslikDivRegex =
        new("<div class=\"[^\"]*baslik[^\"]*\"[^>]*>(.*?)</div>", RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex TarihRegex = new("\\d{2}\\.\\d{2}\\.\\d{4}", RegexOptions.Compiled);

    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var listeHtml = await http.GetStringAsync(listeUrl);
        return await KaynakYardimci.DetaylariCekAsync(http, BaglantilariCikar(listeHtml),
            (html, url) => DetaydanAyristir(html, url, sehir));
    }

    public List<string> BaglantilariCikar(string html) =>
        baglantiRegex.Matches(html)
            .Select(m => tabanUrl == null ? m.Groups[1].Value : $"{tabanUrl}{m.Groups[1].Value}")
            .Distinct().Take(10).ToList();

    public static Firsat? DetaydanAyristir(string html, string url, string sehir)
    {
        var baslikDiv = BaslikDivRegex.Match(html);
        var baslik = baslikDiv.Success
            ? KaynakYardimci.HtmlTemizle(baslikDiv.Groups[1].Value)
            : KaynakYardimci.HtmlTemizle(BaslikRegex.Match(html).Groups[1].Value).Split('|')[0].Trim();
        var metin = KaynakYardimci.HtmlTemizle(html);
        var tarih = IlkGelecekTarih(metin);
        if (baslik.Length == 0 || tarih == null) return null;

        var baslangic = metin.IndexOf(baslik, StringComparison.Ordinal);
        var aciklama = baslangic >= 0 ? metin[baslangic..] : metin;

        return new Firsat
        {
            Baslik = baslik,
            Aciklama = KaynakYardimci.Kisalt(aciklama),
            KaynakBaglantisi = url,
            FirsatTuru = "Etkinlik",
            Sehir = sehir,
            SonBasvuruTarihi = tarih.Value
        };
    }

    private static DateTime? IlkGelecekTarih(string metin)
    {
        foreach (Match m in TarihRegex.Matches(metin))
        {
            if (DateTime.TryParseExact(m.Value, "dd.MM.yyyy",
                    CultureInfo.GetCultureInfo("tr-TR"), DateTimeStyles.None, out var d)
                && d.Date >= DateTime.UtcNow.Date)
                return DateTime.SpecifyKind(d.Date, DateTimeKind.Utc);
        }
        return null;
    }

    public static readonly EtkinlikUniAdaptor Hacettepe = new(
        "https://etkinlikler.hacettepe.edu.tr/",
        new Regex("href=\"(/tr/(?!menu/|etkinlikler/)[^\"]+-\\d+)\"", RegexOptions.Compiled),
        "Ankara", tabanUrl: "https://etkinlikler.hacettepe.edu.tr");

    public static readonly EtkinlikUniAdaptor Marmara = new(
        "https://www.marmara.edu.tr/allevents",
        new Regex("href=\"(/event/[^\"]+)\"", RegexOptions.Compiled),
        "İstanbul", tabanUrl: "https://www.marmara.edu.tr");
}
