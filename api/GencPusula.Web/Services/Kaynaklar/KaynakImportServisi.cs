using GencPusula.Web.Data;
using GencPusula.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Services.Kaynaklar;

public class KaynakImportServisi
{
    private static readonly IKaynakAdaptor[] Adaptorler =
    [
        new TubitakRssAdaptor(), new TevBursAdaptor(),
        JsonLdAdaptor.Eleman, JsonLdAdaptor.Yenibiris,
        new TeknofestHtmlAdaptor(), new DevpostAdaptor(),
        JsonLdAdaptor.DevletTiyatrolari, JsonLdAdaptor.EtkinlikIo,
        JsonLdAdaptor.Youthall, new DevfolioAdaptor(), new KulturIstanbulAdaptor(), new BursaBelediyeAdaptor(),
        new BiletixAdaptor(), UniversiteEtkinlikAdaptor.Hacettepe, UniversiteEtkinlikAdaptor.Marmara,
        new LeverAdaptor(), new GreenhouseAdaptor()
    ];

    private readonly ApplicationDbContext _db;
    private readonly IHttpClientFactory _httpFactory;

    public KaynakImportServisi(ApplicationDbContext db, IHttpClientFactory httpFactory)
    {
        _db = db;
        _httpFactory = httpFactory;
    }

    public static string UrlNormalizeEt(string? url) => (url ?? "").Trim().TrimEnd('/');

    public async Task<(int Eklenen, int Tekrar)> CalistirAsync()
    {
        var http = _httpFactory.CreateClient();
        http.Timeout = TimeSpan.FromSeconds(30);
        http.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0 Safari/537.36");

        var adaylar = new List<Firsat>();
        foreach (var adaptor in Adaptorler)
        {
            try { adaylar.AddRange(await adaptor.CekAsync(http)); }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException) { }
        }

        return await KaydetAsync(adaylar);
    }
    public async Task<(int Eklenen, int Tekrar)> KaydetAsync(IEnumerable<Firsat> adaylar)
    {
        var mevcut = new Dictionary<string, Firsat>();
        foreach (var firsat in await _db.Firsatlar.ToListAsync())
            mevcut.TryAdd(UrlNormalizeEt(firsat.KaynakBaglantisi), firsat);

        var eklenen = 0;
        var tekrar = 0;

        foreach (var aday in adaylar)
        {
            aday.Sehir = KonumBolgeleri.Normalle(aday.Sehir);
            var anahtar = UrlNormalizeEt(aday.KaynakBaglantisi);
            if (anahtar.Length == 0 || string.IsNullOrWhiteSpace(aday.Baslik)) continue;

            if (mevcut.TryGetValue(anahtar, out var eski))
            {
                if (string.IsNullOrWhiteSpace(eski.Sehir))
                    eski.Sehir = aday.Sehir;
                eski.SonKontrolTarihi = DateTime.UtcNow;
                if (string.IsNullOrWhiteSpace(eski.GerekliBolum)) eski.GerekliBolum = aday.GerekliBolum;
                if (string.IsNullOrWhiteSpace(eski.GerekliSinif)) eski.GerekliSinif = aday.GerekliSinif;
                if (!eski.MinNotOrtalamasi.HasValue) eski.MinNotOrtalamasi = aday.MinNotOrtalamasi;
                if (string.IsNullOrWhiteSpace(eski.GerekliDilSeviyesi)) eski.GerekliDilSeviyesi = aday.GerekliDilSeviyesi;
                tekrar++;
            }
            else
            {
                aday.OnayDurumu = OnayDurumlari.OnayBekliyor;
                aday.SonKontrolTarihi = DateTime.UtcNow;
                _db.Firsatlar.Add(aday);
                mevcut[anahtar] = aday;
                eklenen++;
            }
        }

        if (eklenen + tekrar > 0)
            await _db.SaveChangesAsync();

        return (eklenen, tekrar);
    }
}
