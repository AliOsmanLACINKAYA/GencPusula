using System.Text.Json;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

// Kultur Istanbul (IBB): WordPress REST event_listing listesi, detayda Event JSON-LD.
public class KulturIstanbulAdaptor : IKaynakAdaptor
{
    public const string ListeUrl =
        "https://kultur.istanbul/wp-json/wp/v2/event_listing?per_page=12&orderby=date&order=desc";

    public async Task<List<Firsat>> CekAsync(HttpClient http)
    {
        var listeJson = await http.GetStringAsync(ListeUrl);
        var liste = await KaynakYardimci.DetaylariCekAsync(http, BaglantilariCikar(listeJson),
            (html, url) => JsonLdAdaptor.DetaydanAyristir(html, url, ["Event"], "Etkinlik"));

        foreach (var f in liste.Where(f => f.Sehir == "Türkiye Geneli")) f.Sehir = "İstanbul";
        return liste;
    }

    public static List<string> BaglantilariCikar(string json)
    {
        var liste = new List<string>();

        foreach (var item in JsonDocument.Parse(json).RootElement.EnumerateArray())
        {
            if (item.TryGetProperty("link", out var link) && link.ValueKind == JsonValueKind.String
                && link.GetString() is { } url && url.Contains("/etkinlik/"))
                liste.Add(url);
        }

        return liste.Distinct().ToList();
    }
}
