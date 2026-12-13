using System.Text.Json;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

// Lever: sirket ilanlari JSON API. Son basvuru tarihi kaynakta yok;
// yayim tarihine (createdAt) 45 gun eklenir ve aciklamada belirtilir. Yalniz intern/staj ilanlari alinir.
public class LeverAdaptor : IKaynakAdaptor
{
    private static readonly string[] Sirketler = ["trendyol", "peakgames"];


    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var liste = new List<Firsat>();

        foreach (var sirket in Sirketler)
        {
            try
            {
                var json = await http.GetStringAsync($"https://api.lever.co/v0/postings/{sirket}?mode=json");
                liste.AddRange(MetindenAyristir(json));
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException) { }
        }

        return liste;
    }

    public static List<Firsat> MetindenAyristir(string json)
    {
        var liste = new List<Firsat>();

        foreach (var ilan in JsonDocument.Parse(json).RootElement.EnumerateArray())
        {
            var baslik = Alan(ilan, "text")?.Trim() ?? "";
            if (!KaynakYardimci.InternMi(baslik)) continue;

            var url = Alan(ilan, "hostedUrl") ?? Alan(ilan, "applyUrl") ?? "";
            if (url.Length == 0) continue;

            var tarih = TarihGetir(ilan);
            if (tarih < DateTime.UtcNow.Date) continue;

            var konum = ilan.TryGetProperty("categories", out var cats) ? Alan(cats, "location") : null;
            var sehir = konum != null && !konum.Contains("time", StringComparison.OrdinalIgnoreCase)
                ? konum.Split('/')[0].Trim() : "Türkiye Geneli";

            liste.Add(new Firsat
            {
                Baslik = baslik,
                Aciklama = KaynakYardimci.Kisalt(
                    (Alan(ilan, "descriptionPlain") ?? "") +
                    " Son başvuru tarihi kaynakta belirtilmemiştir; gösterilen tarih yayım tarihine 45 gün eklenerek hesaplanmıştır."),
                KaynakBaglantisi = url,
                FirsatTuru = "Staj",
                Sehir = sehir.Length > 0 ? sehir : "Türkiye Geneli",
                SonBasvuruTarihi = tarih
            });
        }

        return liste;
    }

    private static DateTime TarihGetir(JsonElement ilan)
    {
        if (Alan(ilan, "application_deadline") is { } deadline
            && KaynakYardimci.TarihUtc(deadline) is { } d)
            return d;

        if (ilan.TryGetProperty("createdAt", out var c) && c.ValueKind == JsonValueKind.Number)
            return DateTimeOffset.FromUnixTimeMilliseconds(c.GetInt64()).UtcDateTime.Date.AddDays(45);

        return DateTime.UtcNow.Date.AddDays(45);
    }

    private static string? Alan(JsonElement el, string ad) =>
        el.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
