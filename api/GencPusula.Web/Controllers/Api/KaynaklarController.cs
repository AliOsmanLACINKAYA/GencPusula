using GencPusula.Web.Models;
using GencPusula.Web.Services;
using GencPusula.Web.Services.Kaynaklar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GencPusula.Web.Controllers.Api;

[ApiController]
[Route("api/kaynaklar")]
public class KaynaklarController : ControllerBase
{
    private readonly KaynakImportServisi _servis;

    public KaynaklarController(KaynakImportServisi servis) => _servis = servis;

    [HttpPost("cek")]
    [Authorize(AuthenticationSchemes = "Bearer,Identity.Application", Roles = Roller.Yonetici)]
    public async Task<IActionResult> Cek()
    {
        var (eklenen, tekrar) = await _servis.CalistirAsync();

        return Ok(new
        {
            eklenen,
            tekrar,
            mesaj = $"{eklenen} kayıt 'Onay Bekliyor' kuyruğuna eklendi; {tekrar} kayıt zaten mevcuttu."
        });
    }
}
