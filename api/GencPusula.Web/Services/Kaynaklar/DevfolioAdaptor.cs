using System.Text.Json;
using System.Text.RegularExpressions;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

// Devfolio hackathon'lari: __NEXT_DATA__ icindeki name/slug/starts_at'li nesneler;
// kayit bitisi settings.reg_ends_at alanindadir.
public class DevfolioAdaptor : IKaynakAdaptor
{
    public const string ListeUrl = "https://devfolio.co/hackathons";

    private static readonly Regex NextDataRegex =
        new("<script id=\"__NEXT_DATA__\" type=\"application/json\">(.*?)</script>",
            RegexOptions.Singleline | RegexOptions.Compiled);

    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var html = await http.GetStringAsync(ListeUrl);
        return MetindenAyristir(html);
    }

    public static List<Firsat> MetindenAyristir(string html)
    {
        var m = NextDataRegex.Match(html);
        if (!m.Success) return [];

        var liste = new List<Firsat>();
        Yuru(JsonDocument.Parse(m.Groups[1].Value).RootElement);
        return liste;

        void Yuru(JsonElement el)
        {
            if (el.ValueKind == JsonValueKind.Array)
            {
                foreach (var x in el.EnumerateArray()) Yuru(x);
                return;
            }
            if (el.ValueKind != JsonValueKind.Object) return;

            if (Alan(el, "name") is { } baslik && Alan(el, "slug") is { } slug
                && Alan(el, "starts_at") != null
                && el.TryGetProperty("settings", out var settings)
                && KaynakYardimci.TarihUtc(Alan(settings, "reg_ends_at")) is { } bitis
                && bitis >= DateTime.UtcNow.Date)
            {
                var online = el.TryGetProperty("is_online", out var o) && o.ValueKind == JsonValueKind.True;
                var temalar = el.TryGetProperty("themes", out var t) && t.ValueKind == JsonValueKind.Array
                    ? string.Join(", ", t.EnumerateArray().Select(x =>
                        x.ValueKind == JsonValueKind.String ? x.GetString() : Alan(x, "name")).Where(x => !string.IsNullOrEmpty(x)))
                    : "";
                var katilimci = el.TryGetProperty("participants_count", out var pc) && pc.ValueKind == JsonValueKind.Number
                    && pc.GetInt64() > 0 ? pc.GetInt64().ToString() : "";

                liste.Add(new Firsat
                {
                    Baslik = baslik.Trim(),
                    Aciklama = KaynakYardimci.Kisalt(
                        $"Devfolio hackathonu.{(temalar.Length > 0 ? " Temalar: " + temalar + "." : "")}" +
                        $"{(katilimci.Length > 0 ? " Katılımcı sayısı: " + katilimci + "." : "")}" +
                        " Detay ve başvuru için kaynak bağlantısını ziyaret edin."),
                    KaynakBaglantisi = $"https://{slug}.devfolio.co",
                    FirsatTuru = "Yarisma",
                    Sehir = online ? "Online" : "Türkiye Geneli",
                    SonBasvuruTarihi = bitis
                });
            }

            foreach (var p in el.EnumerateObject()) Yuru(p.Value);
        }
    }

    private static string? Alan(JsonElement el, string ad) =>
        el.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
