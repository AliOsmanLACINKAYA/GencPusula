using System.Globalization;
using System.Text.RegularExpressions;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

public class TeknofestHtmlAdaptor : IKaynakAdaptor
{
    public const string ListeUrl = "https://www.teknofest.org/tr/yarismalar/";

    private static readonly HashSet<string> AtlanacakSluglar =
        ["finalist-takimlar", "nasil-basvurulur"];

    private static readonly Regex BaglantiRegex =
        new("href=\"(/tr/yarismalar/([a-z0-9-]+))/?\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex SonBasvuruRegex =
        new(@"Son Başvuru Tarihi\s*(\d{2}\.\d{2}\.\d{4})", RegexOptions.Compiled);

    private static readonly Regex BaslikRegex =
        new("<title>(.*?)</title>", RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex AciklamaRegex =
        new("<meta[^>]+name=\"description\"[^>]+content=\"([^\"]*)\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var listeHtml = await http.GetStringAsync(ListeUrl);
        var liste = new List<Firsat>();

        foreach (var detayUrl in BaglantilariCikar(listeHtml))
        {
            var detayHtml = await http.GetStringAsync(detayUrl);
            var firsat = DetaydanAyristir(detayHtml, detayUrl);
            if (firsat != null) liste.Add(firsat);
        }

        return liste;
    }

    public static List<string> BaglantilariCikar(string html) =>
        BaglantiRegex.Matches(html)
            .Select(m => m.Groups[2].Value)
            .Distinct()
            .Where(slug => !AtlanacakSluglar.Contains(slug))
            .Select(slug => $"https://www.teknofest.org/tr/yarismalar/{slug}/")
            .ToList();

    public static Firsat? DetaydanAyristir(string html, string url)
    {
        var eslesme = SonBasvuruRegex.Match(KaynakYardimci.HtmlTemizle(html));
        if (!eslesme.Success) return null;

        if (!DateTime.TryParseExact(
                eslesme.Groups[1].Value, "dd.MM.yyyy",
                CultureInfo.GetCultureInfo("tr-TR"), DateTimeStyles.None, out var tarih))
            return null;

        if (tarih.Date <= DateTime.Today) return null;

        var baslik = KaynakYardimci.HtmlTemizle(BaslikRegex.Match(html).Groups[1].Value)
            .Replace("| TEKNOFEST", "").Trim();
        if (baslik.Length == 0) return null;

        var aciklama = KaynakYardimci.HtmlTemizle(AciklamaRegex.Match(html).Groups[1].Value);
        if (aciklama.Length < 120)
        {
            // Meta aciklama kisa ise govdedeki takvim bolumunu ekle.
            var metin = KaynakYardimci.HtmlTemizle(html);
            var i = metin.LastIndexOf("Yarışma Takvimi", StringComparison.Ordinal);
            if (i >= 0) aciklama = KaynakYardimci.Kisalt(aciklama + " " + metin[i..], 700);
        }
        if (aciklama.Length == 0) aciklama = $"{baslik} - TEKNOFEST yarışma duyurusu.";

        return new Firsat
        {
            Baslik = baslik,
            Aciklama = aciklama,
            KaynakBaglantisi = url,
            FirsatTuru = "Yarisma",
            Sehir = "Türkiye Geneli",
            SonBasvuruTarihi = DateTime.SpecifyKind(tarih.Date, DateTimeKind.Utc)
        };
    }
}
