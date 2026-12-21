using GencPusula.Web.Models;

namespace GencPusula.Web.Services.Kaynaklar;

public interface IKaynakAdaptor
{
    Task<List<Firsat>> CekAsync(HttpClient http);
}
