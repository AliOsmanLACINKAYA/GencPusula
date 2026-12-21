using System.ComponentModel.DataAnnotations;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Controllers.Api;

[ApiController]
[Route("api/profil")]
[Authorize(AuthenticationSchemes = "Bearer")]
public class ProfilController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ProfilController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Getir()
    {
        var profil = await _db.ProfilGetirAsync(User.KullaniciId());
        return Ok(ProfilDto.Olustur(profil));
    }

    [HttpGet("secenekler")]
    public IActionResult Secenekler() => Ok(new
    {
        bolumler = SecenekListeleri.Bolumler,
        sehirler = SecenekListeleri.Sehirler,
        siniflar = SecenekListeleri.Siniflar
    });

    [HttpPut]
    public async Task<IActionResult> Guncelle(ProfilIstegi istek)
    {
        var kullaniciId = User.KullaniciId();
        var profil = await _db.KullaniciProfilleri
            .FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId);

        if (profil is null)
        {
            profil = new KullaniciProfili { KullaniciId = kullaniciId };
            _db.KullaniciProfilleri.Add(profil);
        }

        if (!string.IsNullOrWhiteSpace(istek.Ad) || !string.IsNullOrWhiteSpace(istek.Soyad))
        {
            profil.Ad = istek.Ad!.Trim();
            profil.Soyad = istek.Soyad!.Trim();
        }
        else
        {
            profil.AdSoyad = istek.AdSoyad ?? string.Empty;
        }
        profil.Bolum = istek.Bolum;
        profil.Sinif = istek.Sinif;
        profil.IlgiAlanlari = istek.IlgiAlanlari ?? string.Empty;
        profil.TercihEdilenTurler = istek.TercihEdilenTurler ?? string.Empty;
        profil.Sehir = istek.Sehir ?? string.Empty;
        profil.GenelNotOrtalamasi = istek.GenelNotOrtalamasi;
        profil.YabanciDilSeviyesi = istek.YabanciDilSeviyesi;
        profil.GuncellenmeTarihi = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(ProfilDto.Olustur(profil));
    }

    [HttpPost("fotografi")]
    public async Task<IActionResult> FotografiYukle(IFormFile? dosya, [FromServices] IWebHostEnvironment env)
    {
        var hata = ProfilFotografiYardimci.Dogrula(dosya);
        if (hata != null)
            return BadRequest(new { kod = "GecersizDosya", mesaj = hata });

        var kullaniciId = User.KullaniciId();
        var profil = await _db.KullaniciProfilleri
            .FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId);
        if (profil is null)
            return BadRequest(new { kod = "ProfilYok", mesaj = "Önce profil bilgilerinizi oluşturmalısınız." });

        var eskiYol = profil.ProfilFotografiYolu;
        var yeniYol = await ProfilFotografiYardimci.KaydetAsync(dosya!, env.WebRootPath);
        profil.ProfilFotografiYolu = yeniYol;
        profil.GuncellenmeTarihi = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        ProfilFotografiYardimci.Sil(eskiYol, env.WebRootPath);

        return Ok(ProfilDto.Olustur(profil));
    }
}

public class ProfilIstegi : IValidatableObject
{
    [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
    public string? Ad { get; set; }

    [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
    public string? Soyad { get; set; }

    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    public string? AdSoyad { get; set; }

    [Required(ErrorMessage = "Bölüm zorunludur.")]
    [StringLength(150, ErrorMessage = "Bölüm en fazla 150 karakter olabilir.")]
    public string Bolum { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sınıf zorunludur.")]
    [StringLength(50, ErrorMessage = "Sınıf en fazla 50 karakter olabilir.")]
    public string Sinif { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "İlgi alanları en fazla 500 karakter olabilir.")]
    public string? IlgiAlanlari { get; set; }

    [StringLength(200, ErrorMessage = "Tercih edilen türler en fazla 200 karakter olabilir.")]
    public string? TercihEdilenTurler { get; set; }

    [StringLength(100, ErrorMessage = "Şehir en fazla 100 karakter olabilir.")]
    public string? Sehir { get; set; }

    [Range(0.00, 4.00, ErrorMessage = "Genel not ortalaması 0 ile 4 arasında olmalıdır.")]
    public decimal? GenelNotOrtalamasi { get; set; }

    [StringLength(50, ErrorMessage = "Yabancı dil seviyesi en fazla 50 karakter olabilir.")]
    public string? YabanciDilSeviyesi { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var adSoyadAyrilmis = !string.IsNullOrWhiteSpace(Ad) || !string.IsNullOrWhiteSpace(Soyad);
        if (adSoyadAyrilmis)
        {
            if (string.IsNullOrWhiteSpace(Ad))
                yield return new ValidationResult("Ad zorunludur.", new[] { nameof(Ad) });
            if (string.IsNullOrWhiteSpace(Soyad))
                yield return new ValidationResult("Soyad zorunludur.", new[] { nameof(Soyad) });
        }
        else if (string.IsNullOrWhiteSpace(AdSoyad))
        {
            yield return new ValidationResult("Ad ve soyad zorunludur.", new[] { nameof(Ad), nameof(Soyad) });
        }
    }
}

public class ProfilDto
{
    public bool ProfilVar { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public string Bolum { get; set; } = string.Empty;
    public string Sinif { get; set; } = string.Empty;
    public string IlgiAlanlari { get; set; } = string.Empty;
    public string TercihEdilenTurler { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public decimal? GenelNotOrtalamasi { get; set; }
    public string? YabanciDilSeviyesi { get; set; }
    public string? ProfilFotografiYolu { get; set; }
    public DateTime? GuncellenmeTarihi { get; set; }
    public bool ProfilTamamlandi { get; set; }
    public List<string> EksikAlanlar { get; set; } = new();

    public static ProfilDto Olustur(KullaniciProfili? profil) => new()
    {
        ProfilVar = profil is not null,
        Ad = profil?.Ad ?? string.Empty,
        Soyad = profil?.Soyad ?? string.Empty,
        AdSoyad = profil?.AdSoyad ?? string.Empty,
        Bolum = profil?.Bolum ?? string.Empty,
        Sinif = profil?.Sinif ?? string.Empty,
        IlgiAlanlari = profil?.IlgiAlanlari ?? string.Empty,
        TercihEdilenTurler = profil?.TercihEdilenTurler ?? string.Empty,
        Sehir = profil?.Sehir ?? string.Empty,
        GenelNotOrtalamasi = profil?.GenelNotOrtalamasi,
        YabanciDilSeviyesi = profil?.YabanciDilSeviyesi,
        ProfilFotografiYolu = profil?.ProfilFotografiYolu,
        GuncellenmeTarihi = profil?.GuncellenmeTarihi,
        ProfilTamamlandi = ProfilKurallari.Tamamlandi(profil),
        EksikAlanlar = ProfilKurallari.EksikAlanlar(profil)
    };
}
