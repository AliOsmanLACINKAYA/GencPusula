using System.Globalization;
using System.Text.Json;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

// Devpost acik hackathon'lari: herkese acik JSON API (ayrica HTML ayrıştırma gerekmez).
public class DevpostAdaptor : IKaynakAdaptor
{
    public const string ApiUrl = "https://devpost.com/api/hackathons.json?status=open";

    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var json = await http.GetStringAsync(ApiUrl);
        return MetindenAyristir(json);
    }

    public static List<Firsat> MetindenAyristir(string json)
    {
        var liste = new List<Firsat>();

        foreach (var h in JsonDocument.Parse(json).RootElement.GetProperty("hackathons").EnumerateArray())
        {
            var baslik = Alan(h, "title")?.Trim() ?? "";
            var url = Alan(h, "url")?.Trim() ?? "";
            var bitis = BitisTarihiParse(Alan(h, "submission_period_dates"));
            if (baslik.Length == 0 || url.Length == 0 || bitis == null || bitis.Value < DateTime.UtcNow.Date)
                continue;

            var sehir = h.TryGetProperty("displayed_location", out var loc) ? Alan(loc, "location") : null;
            var org = Alan(h, "organization_name") ?? "Devpost";
            var temalar = h.TryGetProperty("themes", out var t) && t.ValueKind == JsonValueKind.Array
                ? string.Join(", ", t.EnumerateArray().Select(x =>
                    x.ValueKind == JsonValueKind.String ? x.GetString()
                    : x.ValueKind == JsonValueKind.Object ? Alan(x, "name") : null)
                    .Where(x => !string.IsNullOrEmpty(x)))
                : "";

            liste.Add(new Firsat
            {
                Baslik = baslik,
                Aciklama = KaynakYardimci.Kisalt($"{org} tarafından düzenlenen hackathon.{(temalar.Length > 0 ? " Temalar: " + temalar + "." : "")} Detay ve başvuru için kaynak baglantisini ziyaret edin."),
                KaynakBaglantisi = url,
                FirsatTuru = "Yarisma",
                Sehir = string.IsNullOrWhiteSpace(sehir) ? "Online" : sehir,
                SonBasvuruTarihi = bitis.Value
            });
        }

        return liste;
    }

    // "Oct 27 - Dec 22, 2026" / "Nov 11, 2026 - Jan 11, 2027" -> bitis tarihi
    public static DateTime? BitisTarihiParse(string? aralik)
    {
        if (string.IsNullOrWhiteSpace(aralik)) return null;

        var sonParca = aralik.Split('-').Last().Trim();
        return DateTime.TryParseExact(sonParca, "MMM d, yyyy",
            CultureInfo.GetCultureInfo("en-US"), DateTimeStyles.None, out var d)
            ? DateTime.SpecifyKind(d.Date, DateTimeKind.Utc)
            : null;
    }

    private static string? Alan(JsonElement el, string ad) =>
        el.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
