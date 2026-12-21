using System.ComponentModel.DataAnnotations;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Controllers.Api;

[ApiController]
[Route("api/kayitli-firsatlar")]
[Authorize(AuthenticationSchemes = "Bearer")]
public class KayitliFirsatlarController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public KayitliFirsatlarController(ApplicationDbContext db)
    {
        _db = db;
    }

    private bool YoneticiMi => User.YoneticiMi();

    private static IActionResult Bulunamadi(string mesaj) =>
        new NotFoundObjectResult(new { kod = "Bulunamadi", mesaj });

    private async Task<BasvuruKaydi?> KayitGetirAsync(int id, int? profilId, bool firsatDahil = false)
    {
        if (profilId is null) return null;

        var sorgu = _db.BasvuruKayitlari.Where(b => b.Id == id && b.KullaniciProfiliId == profilId);
        return await (firsatDahil ? sorgu.Include(b => b.Firsat) : sorgu).FirstOrDefaultAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Listele()
    {
        var profil = await _db.ProfilGetirAsync(User.KullaniciId());
        if (profil is null) return Ok(new List<KayitliFirsatDto>());

        var kayitlar = await _db.BasvuruKayitlari
            .AsNoTracking()
            .Include(b => b.Firsat)
            .Where(b => b.KullaniciProfiliId == profil.Id
                && (YoneticiMi || b.Firsat!.OnayDurumu == OnayDurumlari.Onayli))
            .OrderByDescending(b => b.KayitTarihi)
            .ToListAsync();

        return Ok(kayitlar
            .Select(k => KayitliFirsatDto.Olustur(k, k.Firsat!, profil))
            .ToList());
    }

    [HttpPost]
    public async Task<IActionResult> Ekle(KayitliFirsatIstegi istek)
    {
        var firsat = await _db.Firsatlar
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == istek.FirsatId);

        if (firsat is null || (!YoneticiMi && firsat.OnayDurumu != OnayDurumlari.Onayli))
            return Bulunamadi("Fırsat bulunamadı.");

        var profil = await _db.ProfilGetirAsync(User.KullaniciId());
        if (profil is null)
        {
            return Conflict(new
            {
                kod = "ProfilGerekli",
                mesaj = "Önce profil oluşturmalısınız."
            });
        }

        var zatenKayitli = await _db.BasvuruKayitlari
            .AnyAsync(b => b.KullaniciProfiliId == profil.Id && b.FirsatId == istek.FirsatId);

        if (zatenKayitli)
        {
            return Conflict(new
            {
                kod = "ZatenKayitli",
                mesaj = "Bu fırsat zaten kayıtlı."
            });
        }

        var kayit = new BasvuruKaydi
        {
            KullaniciProfiliId = profil.Id,
            FirsatId = istek.FirsatId
        };

        _db.BasvuruKayitlari.Add(kayit);
        await _db.SaveChangesAsync();

        return StatusCode(201, KayitliFirsatDto.Olustur(kayit, firsat, profil));
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Guncelle(int id, KayitliFirsatGuncelleIstegi istek)
    {
        if (!BasvuruDurumlari.GecerliMi(istek.BasvuruDurumu))
            ModelState.AddModelError(nameof(istek.BasvuruDurumu), "Geçerli bir başvuru durumu seçin.");

        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var profil = await _db.ProfilGetirAsync(User.KullaniciId());
        var kayit = await KayitGetirAsync(id, profil?.Id, firsatDahil: true);

        if (kayit?.Firsat is null || (!YoneticiMi && kayit.Firsat.OnayDurumu != OnayDurumlari.Onayli))
            return Bulunamadi("Kayıt bulunamadı.");

        kayit.BasvuruDurumu = istek.BasvuruDurumu;
        kayit.KisiselNotlar = istek.KisiselNotlar;
        await _db.SaveChangesAsync();

        return Ok(KayitliFirsatDto.Olustur(kayit, kayit.Firsat, profil));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id)
    {
        var profil = await _db.ProfilGetirAsync(User.KullaniciId());
        var kayit = await KayitGetirAsync(id, profil?.Id);

        if (kayit is null) return Bulunamadi("Kayıt bulunamadı.");

        _db.BasvuruKayitlari.Remove(kayit);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public class KayitliFirsatIstegi
{
    [Range(1, int.MaxValue, ErrorMessage = "Fırsat seçilmelidir.")]
    public int FirsatId { get; set; }
}

public class KayitliFirsatGuncelleIstegi
{
    [Required(ErrorMessage = "Başvuru durumu zorunludur.")]
    [MaxLength(50, ErrorMessage = "Başvuru durumu en fazla 50 karakter olabilir.")]
    public string BasvuruDurumu { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Kişisel not en fazla 1000 karakter olabilir.")]
    public string? KisiselNotlar { get; set; }
}

public class KayitliFirsatDto
{
    public int Id { get; set; }
    public int FirsatId { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string FirsatTuru { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public DateTime SonBasvuruTarihi { get; set; }
    public string BasvuruDurumu { get; set; } = string.Empty;
    public string? KisiselNotlar { get; set; }
    public DateTime KayitTarihi { get; set; }
    public UygunlukDto Uygunluk { get; set; } = new();

    public static KayitliFirsatDto Olustur(
        BasvuruKaydi kayit,
        Firsat firsat,
        KullaniciProfili? profil = null) => new()
    {
        Id = kayit.Id,
        FirsatId = kayit.FirsatId,
        Baslik = firsat.Baslik,
        FirsatTuru = firsat.FirsatTuru,
        Sehir = KonumBolgeleri.Normalle(firsat.Sehir),
        SonBasvuruTarihi = firsat.SonBasvuruTarihi,
        BasvuruDurumu = kayit.BasvuruDurumu,
        KisiselNotlar = kayit.KisiselNotlar,
        KayitTarihi = kayit.KayitTarihi,
        Uygunluk = UygunlukDto.Olustur(UygunlukKurallari.Degerlendir(firsat, profil))
    };
}
