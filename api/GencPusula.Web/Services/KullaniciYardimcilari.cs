using System.Security.Claims;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Services;

public static class KullaniciYardimcilari
{
    public static string KullaniciId(this ClaimsPrincipal kullanici) =>
        kullanici.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? kullanici.FindFirstValue("sub")
        ?? string.Empty;

    public static bool YoneticiMi(this ClaimsPrincipal kullanici) =>
        kullanici.IsInRole(Roller.Yonetici);

    public static Task<KullaniciProfili?> ProfilGetirAsync(this ApplicationDbContext db, string kullaniciId) =>
        db.KullaniciProfilleri
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId);

    public static Task<int?> ProfilIdGetirAsync(this ApplicationDbContext db, string kullaniciId) =>
        db.KullaniciProfilleri
            .Where(p => p.KullaniciId == kullaniciId)
            .Select(p => (int?)p.Id)
            .FirstOrDefaultAsync();
}
