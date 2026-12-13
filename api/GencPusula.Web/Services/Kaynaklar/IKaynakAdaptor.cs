using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

public interface IKaynakAdaptor
{
    Task<List<Firsat>> CekAsync(HttpClient http);
}

public static class KaynakYardimci
{
    public static string HtmlTemizle(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return "";

        // Once decode et (cift-encoded &lt;br&gt; gercek etikete donssun), sonra script/style'i
        // ic ice kapanan stringlere takilmayacak sekilde donguyle sil.
        var metin = WebUtility.HtmlDecode(html);
        string onceki;
        do
        {
            onceki = metin;
            metin = Regex.Replace(metin, @"<script.*?</script>|<style.*?</style>", " ",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);
        } while (metin != onceki);

        metin = Regex.Replace(metin, "<[^>]+>", " ");
        metin = WebUtility.HtmlDecode(metin);
        return Regex.Replace(metin, @"\s+", " ").Trim();
    }

    public static string Kisalt(string? metin, int azami = 2000)
    {
        var temiz = HtmlTemizle(metin);
        return temiz.Length <= azami ? temiz : temiz[..azami].Trim();
    }

    public static bool InternMi(string? baslik)
    {
        if (string.IsNullOrWhiteSpace(baslik)) return false;
        var s = UygunlukKurallari.Sadele(baslik);
        return s.Contains("staj") || Regex.IsMatch(s, @"\bintern(ship)?\b");
    }

    // <script ld+json> bloklarindan istenen @type'lara uyan nesneleri doner.
    public static List<JsonElement> JsonLdNesneleri(string html, params string[] tipler)
    {
        var sonuc = new List<JsonElement>();

        foreach (Match m in Regex.Matches(html, @"<script[^>]*application/ld\+json[^>]*>(.*?)</script>",
                    RegexOptions.Singleline | RegexOptions.IgnoreCase))
        {
            try
            {
                using var doc = JsonDocument.Parse(m.Groups[1].Value);
                Topla(doc.RootElement);

                void Topla(JsonElement el)
                {
                    if (el.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var x in el.EnumerateArray()) Topla(x);
                    }
                    else if (el.ValueKind == JsonValueKind.Object)
                    {
                        if (el.TryGetProperty("@type", out var tip)
                            && tip.ValueKind == JsonValueKind.String
                            && tipler.Contains(tip.GetString()))
                        {
                            sonuc.Add(el.Clone());
                            return;
                        }

                        foreach (var p in el.EnumerateObject()) Topla(p.Value);
                    }
                }
            }
            catch (JsonException) { }
        }

        return sonuc;
    }

    public static string? Alan(JsonElement el, string ad) =>
        el.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    public static DateTime? TarihUtc(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return null;
        if (DateTime.TryParseExact(metin.Trim(), "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var sadeceTarih))
            return DateTime.SpecifyKind(sadeceTarih.Date, DateTimeKind.Utc);
        if (DateTimeOffset.TryParse(metin, out var dto)) return dto.UtcDateTime.Date;
        if (DateTime.TryParse(metin, out var d)) return DateTime.SpecifyKind(d.Date, DateTimeKind.Utc);
        return null;
    }

    // JSON-LD location: {"@type":"Place","address":{...,"addressLocality":"İstanbul"}} veya dizi
    public static string? SehirBul(JsonElement? konum)
    {
        if (konum == null) return null;
        var el = konum.Value;
        if (el.ValueKind == JsonValueKind.Array && el.GetArrayLength() > 0) el = el[0];
        if (el.ValueKind != JsonValueKind.Object) return null;

        if (el.TryGetProperty("address", out var adres))
        {
            var adresEl = adres.ValueKind == JsonValueKind.Array && adres.GetArrayLength() > 0 ? adres[0] : adres;
            if (adresEl.ValueKind == JsonValueKind.Object && Alan(adresEl, "addressLocality") is { } sehir)
                return sehir;
        }

        return Alan(el, "name");
    }

    public static async Task<List<Firsat>> DetaylariCekAsync(
        HttpClient http, IEnumerable<string> urlListesi, Func<string, string, Firsat?> ayristir)
    {
        var liste = new List<Firsat>();
        foreach (var url in urlListesi.Distinct())
        {
            try
            {
                var html = await http.GetStringAsync(url);
                var f = ayristir(html, url);
                if (f != null) liste.Add(f);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { }
        }
        return liste;
    }
}
