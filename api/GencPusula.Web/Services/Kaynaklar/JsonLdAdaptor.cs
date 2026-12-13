using System.Text.Json;
using System.Text.RegularExpressions;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

// JSON-LD detayli kaynaklarin ortak adaptoru (Eleman, Yenibiris, Devlet Tiyatrolari, etkinlik.io).
// Liste sayfasindan baglantilar regex ile alinir, detayda @type nesnesi ayristirilir.
public class JsonLdAdaptor(
    string listeUrl,
    Regex baglantiRegex,
    string[] tipler,
    string firsatTuru,
    string? tabanUrl = null,
    int azamiDetay = 10,
    Func<JsonElement, bool>? kabul = null) : IKaynakAdaptor
{
    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var listeIcerik = await http.GetStringAsync(listeUrl);
        return await KaynakYardimci.DetaylariCekAsync(
            http, BaglantilariCikar(listeIcerik),
            (html, url) => DetaydanAyristir(html, url, tipler, firsatTuru, kabul));
    }

    public List<string> BaglantilariCikar(string icerik) =>
        baglantiRegex.Matches(icerik)
            .Select(m => tabanUrl == null ? m.Groups[1].Value : $"{tabanUrl}{m.Groups[1].Value}")
            .Distinct().Take(azamiDetay).ToList();

    public static Firsat? DetaydanAyristir(string html, string url, string[] tipler, string firsatTuru,
        Func<JsonElement, bool>? kabul = null)
    {
        var adaylar = KaynakYardimci.JsonLdNesneleri(html, tipler)
            .Where(e => kabul == null || kabul(e))
            .Select(e => (Nesne: e, Tarih: KaynakYardimci.TarihUtc(
                KaynakYardimci.Alan(e, "validThrough") ?? KaynakYardimci.Alan(e, "startDate"))))
            .Where(x => x.Tarih != null && x.Tarih.Value >= DateTime.UtcNow.Date)
            .OrderBy(x => x.Tarih)
            .ToList();

        if (adaylar.Count == 0) return null;

        var ilk = adaylar[0];
        var baslik = KaynakYardimci.Alan(ilk.Nesne, "title") ?? KaynakYardimci.Alan(ilk.Nesne, "name");
        if (string.IsNullOrWhiteSpace(baslik)) return null;

        string? sehir = null;
        if (ilk.Nesne.TryGetProperty("jobLocation", out var loc1)) sehir = KaynakYardimci.SehirBul(loc1);
        if (sehir == null && ilk.Nesne.TryGetProperty("location", out var loc2)) sehir = KaynakYardimci.SehirBul(loc2);

        return new Firsat
        {
            Baslik = baslik.Trim(),
            Aciklama = KaynakYardimci.Kisalt(KaynakYardimci.Alan(ilk.Nesne, "description")),
            KaynakBaglantisi = url,
            FirsatTuru = firsatTuru,
            Sehir = sehir ?? "Türkiye Geneli",
            SonBasvuruTarihi = ilk.Tarih!.Value,
            GerekliSinif = SeviyeCikar(KaynakYardimci.Alan(ilk.Nesne, "educationRequirements"))
        };
    }

    private static string? SeviyeCikar(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return null;
        var s = UygunlukKurallari.Sadele(metin);
        if (s.Contains("yuksek lisans")) return "Yüksek Lisans";
        if (s.Contains("doktora")) return "Doktora";
        if (s.Contains("lisans")) return "Lisans";
        if (s.Contains("onlisans")) return "Önlisans";
        return null;
    }

    public static readonly JsonLdAdaptor Eleman = new(
        "https://www.eleman.net/is-ilanlari/stajyer",
        new Regex("href=\"(https://www\\.eleman\\.net/is-ilani/[^\"]+-i\\d+)\"", RegexOptions.Compiled),
        ["JobPosting"], "Staj", azamiDetay: 8);

    public static readonly JsonLdAdaptor Yenibiris = new(
        "https://www.yenibiris.com/is-ilanlari/staj",
        new Regex("href=\"(?:https://www\\.yenibiris\\.com)?(/is-ilani/[^\"]+/\\d+)\"", RegexOptions.Compiled),
        ["JobPosting"], "Staj", tabanUrl: "https://www.yenibiris.com", azamiDetay: 8);

    public static readonly JsonLdAdaptor DevletTiyatrolari = new(
        "https://devtiyatro.gov.tr/plays-sitemap.xml",
        new Regex("<loc>(https://devtiyatro\\.gov\\.tr/oyunlar/[^<]+)</loc>", RegexOptions.Compiled),
        ["TheaterEvent", "Event"], "Etkinlik");

    public static readonly JsonLdAdaptor EtkinlikIo = new(
        "https://etkinlik.io/sitemap/etkinlikler",
        new Regex(@"^(https://etkinlik\.io/etkinlik/\d+/[^/\s]+)$", RegexOptions.Compiled | RegexOptions.Multiline),
        ["Event"], "Etkinlik", azamiDetay: 12);

    // Youthall: ilanlar yalniz sitemap'te; yalniz staj ilanlari alinir.
    public static bool StajKabulMu(JsonElement e)
    {
        var tur = KaynakYardimci.Alan(e, "employmentType") ?? "";
        var baslik = KaynakYardimci.Alan(e, "title") ?? "";
        return tur.Contains("INTERN", StringComparison.OrdinalIgnoreCase)
            || UygunlukKurallari.Sadele(baslik).Contains("staj");
    }

    public static readonly JsonLdAdaptor Youthall = new(
        "https://www.youthall.com/sitemap.tr-jobs.xml",
        new Regex("<loc>(https://www\\.youthall\\.com/tr/[A-Za-z0-9-]+/[A-Za-z0-9-]+_\\d+/)</loc>", RegexOptions.Compiled),
        ["JobPosting"], "Staj", azamiDetay: 12,
        kabul: StajKabulMu);
}
