using System.Net;
using System.Text.Json;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

// Greenhouse: sirket ilanlari JSON API. Son basvuru tarihi genelde yok
// (application_deadline null); yoksa ilk yayim tarihine 45 gun eklenir ve aciklamada belirtilir.
// Yalniz intern/staj baslikli ilanlar alinir.
public class GreenhouseAdaptor : IKaynakAdaptor
{
    private static readonly string[] Panolar = ["dreamgames"];


    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var liste = new List<Firsat>();

        foreach (var pano in Panolar)
        {
            try
            {
                var json = await http.GetStringAsync(
                    $"https://boards-api.greenhouse.io/v1/boards/{pano}/jobs?content=true");
                liste.AddRange(MetindenAyristir(json));
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException) { }
        }

        return liste;
    }

    public static List<Firsat> MetindenAyristir(string json)
    {
        var liste = new List<Firsat>();

        foreach (var ilan in JsonDocument.Parse(json).RootElement.GetProperty("jobs").EnumerateArray())
        {
            var baslik = Alan(ilan, "title")?.Trim() ?? "";
            if (!KaynakYardimci.InternMi(baslik)) continue;

            var url = Alan(ilan, "absolute_url") ?? "";
            if (url.Length == 0) continue;

            var tarih = TarihGetir(ilan);
            if (tarih < DateTime.UtcNow.Date) continue;

            var sehir = ilan.TryGetProperty("location", out var loc) ? Alan(loc, "name") : null;
            var icerik = Alan(ilan, "content") is { } c ? KaynakYardimci.Kisalt(WebUtility.HtmlDecode(c)) : "";

            liste.Add(new Firsat
            {
                Baslik = baslik,
                Aciklama = KaynakYardimci.Kisalt(icerik +
                    " Son başvuru tarihi kaynakta belirtilmemiştir; gösterilen tarih yayım tarihine 45 gün eklenerek hesaplanmıştır."),
                KaynakBaglantisi = url,
                FirsatTuru = "Staj",
                Sehir = string.IsNullOrWhiteSpace(sehir) ? "Türkiye Geneli" : sehir.Trim(),
                SonBasvuruTarihi = tarih
            });
        }

        return liste;
    }

    private static DateTime TarihGetir(JsonElement ilan)
    {
        if (KaynakYardimci.TarihUtc(Alan(ilan, "application_deadline")) is { } d) return d;
        if (KaynakYardimci.TarihUtc(Alan(ilan, "first_published")) is { } p) return p.AddDays(45);
        return DateTime.UtcNow.Date.AddDays(45);
    }

    private static string? Alan(JsonElement el, string ad) =>
        el.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
