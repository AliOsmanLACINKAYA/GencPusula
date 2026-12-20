using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Controllers.Api;

[ApiController]
[Route("api/firsatlar")]
public class FirsatlarController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public FirsatlarController(ApplicationDbContext db)
    {
        _db = db;
    }

    private string KullaniciId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? string.Empty;

    private bool YoneticiMi => User.IsInRole(Roller.Yonetici);

    private Task<KullaniciProfili?> ProfilGetirAsync() =>
        _db.KullaniciProfilleri
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.KullaniciId == KullaniciId);

    private static IActionResult Bulunamadi() =>
        new NotFoundObjectResult(new { kod = "Bulunamadi", mesaj = "Fırsat bulunamadı." });

    private static void Doldur(Firsat hedef, Firsat istek)
    {
        hedef.FirsatTuru = istek.FirsatTuru;
        hedef.Baslik = istek.Baslik;
        hedef.Aciklama = istek.Aciklama;
        hedef.SonBasvuruTarihi = DateTime.SpecifyKind(istek.SonBasvuruTarihi, DateTimeKind.Utc);
        hedef.Sehir = istek.Sehir;
        hedef.KaynakBaglantisi = istek.KaynakBaglantisi;
        hedef.GerekliBolum = istek.GerekliBolum;
        hedef.GerekliSinif = istek.GerekliSinif;
        hedef.MinNotOrtalamasi = istek.MinNotOrtalamasi;
        hedef.GerekliDilSeviyesi = istek.GerekliDilSeviyesi;
        hedef.SonKontrolTarihi = DateTime.UtcNow;
    }

    [HttpGet]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public async Task<IActionResult> Listele([FromQuery] string? onayDurumu = null)
    {
        var sorgu = _db.Firsatlar.AsNoTracking().AsQueryable().OnayDurumunaGore(YoneticiMi, onayDurumu);

        var firsatlar = await sorgu
            .OrderBy(f => f.SonBasvuruTarihi)
            .ToListAsync();

        var profil = await ProfilGetirAsync();

        return Ok(firsatlar.Select(f => FirsatDto.Olustur(f, profil, YoneticiMi)).ToList());
    }

    [HttpGet("ara")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public async Task<IActionResult> Ara(
        [FromQuery] string? kategori,
        [FromQuery] string? sehir,
        [FromQuery] string? arama,
        [FromQuery] string? onayDurumu = null,
        [FromQuery] int sayfa = 1,
        [FromQuery] int sayfaBoyutu = 10)
    {
        sayfa = Math.Max(1, sayfa);
        sayfaBoyutu = Math.Clamp(sayfaBoyutu, 1, 50);

        var sorgu = _db.Firsatlar.AsNoTracking().AsQueryable().OnayDurumunaGore(YoneticiMi, onayDurumu);

        if (!string.IsNullOrWhiteSpace(kategori))
        {
            var kategoriAranan = ApplicationDbContext.AramaNormalle(kategori);
            sorgu = sorgu.Where(f =>
                ApplicationDbContext.Translate(f.FirsatTuru, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(kategoriAranan));
        }

        if (!string.IsNullOrWhiteSpace(sehir))
        {
            var sehirAranan = ApplicationDbContext.AramaNormalle(sehir);
            sorgu = sorgu.Where(f =>
                ApplicationDbContext.Translate(f.Sehir, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(sehirAranan));
        }

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var aranan = ApplicationDbContext.AramaNormalle(arama);
            sorgu = sorgu.Where(f =>
                ApplicationDbContext.Translate(f.Baslik, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan) ||
                ApplicationDbContext.Translate(f.Aciklama, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan) ||
                ApplicationDbContext.Translate(f.Sehir, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan));
        }

        var toplamKayit = await sorgu.CountAsync();
        var kayitlar = await sorgu
            .OrderBy(f => f.SonBasvuruTarihi)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .ToListAsync();

        var profil = await ProfilGetirAsync();

        return Ok(new SayfaliFirsatCevabi
        {
            ToplamKayit = toplamKayit,
            Sayfa = sayfa,
            SayfaBoyutu = sayfaBoyutu,
            ToplamSayfa = (int)Math.Ceiling((double)toplamKayit / sayfaBoyutu),
            Kayitlar = kayitlar.Select(f => FirsatDto.Olustur(f, profil, YoneticiMi)).ToList()
        });
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = "Bearer", Roles = Roller.Yonetici)]
    public async Task<IActionResult> Ekle(Firsat istek)
    {
        if (!await _db.Kategoriler.AnyAsync(k => k.Ad == istek.FirsatTuru))
            ModelState.AddModelError(nameof(istek.FirsatTuru), "Geçerli bir kategori seçin.");

        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var firsat = new Firsat();
        Doldur(firsat, istek);

        _db.Firsatlar.Add(firsat);
        await _db.SaveChangesAsync();

        return StatusCode(201, FirsatDto.Olustur(firsat, null, YoneticiMi));
    }

    [HttpPut("{id:int}")]
    [Authorize(AuthenticationSchemes = "Bearer", Roles = Roller.Yonetici)]
    public async Task<IActionResult> Guncelle(int id, Firsat istek)
    {
        var firsat = await _db.Firsatlar.FindAsync(id);

        if (firsat is null) return Bulunamadi();

        if (!await _db.Kategoriler.AnyAsync(k => k.Ad == istek.FirsatTuru))
            ModelState.AddModelError(nameof(istek.FirsatTuru), "Geçerli bir kategori seçin.");

        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        Doldur(firsat, istek);

        await _db.SaveChangesAsync();

        return Ok(FirsatDto.Olustur(firsat, null, YoneticiMi));
    }

    [HttpDelete("{id:int}")]
    [Authorize(AuthenticationSchemes = "Bearer", Roles = Roller.Yonetici)]
    public async Task<IActionResult> Sil(int id)
    {
        var firsat = await _db.Firsatlar.FindAsync(id);

        if (firsat is null) return Bulunamadi();

        _db.Firsatlar.Remove(firsat);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("{id:int}/onay")]
    [Authorize(AuthenticationSchemes = "Bearer,Identity.Application", Roles = Roller.Yonetici)]
    public async Task<IActionResult> Onayla(int id, OnayIstegi istek)
    {
        if (!OnayDurumlari.GecerliMi(istek.OnayDurumu))
            ModelState.AddModelError(nameof(istek.OnayDurumu), "Geçerli bir onay durumu seçin.");

        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var firsat = await _db.Firsatlar.FindAsync(id);

        if (firsat is null) return Bulunamadi();

        firsat.OnayDurumu = istek.OnayDurumu;
        await _db.SaveChangesAsync();

        return Ok(FirsatDto.Olustur(firsat, null, YoneticiMi));
    }

    [HttpGet("{id:int}")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public async Task<IActionResult> Detay(int id)
    {
        var firsat = await _db.Firsatlar
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id);

        if (firsat is null || (!YoneticiMi && firsat.OnayDurumu != OnayDurumlari.Onayli))
            return Bulunamadi();

        var profil = await ProfilGetirAsync();

        return Ok(FirsatDto.Olustur(firsat, profil, YoneticiMi));
    }
}

public class OnayIstegi
{
    [Required]
    [MaxLength(20)]
    public string OnayDurumu { get; set; } = string.Empty;
}

public class FirsatDto
{
    public int Id { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public string FirsatTuru { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public DateTime SonBasvuruTarihi { get; set; }
    public DateTime? SonKontrolTarihi { get; set; }
    public string GuncellikEtiketi { get; set; } = string.Empty;
    public string KaynakBaglantisi { get; set; } = string.Empty;
    public string OnayDurumu { get; set; } = string.Empty;
    public string? GerekliBolum { get; set; }
    public string? GerekliSinif { get; set; }
    public decimal? MinNotOrtalamasi { get; set; }
    public string? GerekliDilSeviyesi { get; set; }
    public UygunlukDto Uygunluk { get; set; } = new();

    public static FirsatDto Olustur(Firsat firsat, KullaniciProfili? profil, bool sonKontroluGoster = false)
    {
        var sonuc = UygunlukKurallari.Degerlendir(firsat, profil);

        return new FirsatDto
        {
            Id = firsat.Id,
            Baslik = firsat.Baslik,
            Aciklama = firsat.Aciklama,
            FirsatTuru = firsat.FirsatTuru,
            Sehir = firsat.Sehir,
            SonBasvuruTarihi = firsat.SonBasvuruTarihi,
            SonKontrolTarihi = sonKontroluGoster ? firsat.SonKontrolTarihi : null,
            GuncellikEtiketi = GuncellikDurumu.Hesapla(firsat.SonKontrolTarihi).Etiket,
            KaynakBaglantisi = firsat.KaynakBaglantisi,
            OnayDurumu = firsat.OnayDurumu,
            GerekliBolum = firsat.GerekliBolum,
            GerekliSinif = firsat.GerekliSinif,
            MinNotOrtalamasi = firsat.MinNotOrtalamasi,
            GerekliDilSeviyesi = firsat.GerekliDilSeviyesi,
            Uygunluk = new UygunlukDto
            {
                Durum = sonuc.Durum,
                Neden = sonuc.Neden,
                ProfilUyarilari = sonuc.ProfilUyarilari,
                IlanUyarilari = sonuc.IlanUyarilari
            }
        };
    }
}

public class UygunlukDto
{
    public string Durum { get; set; } = string.Empty;
    public string Neden { get; set; } = string.Empty;
    public List<string> ProfilUyarilari { get; set; } = new();
    public List<string> IlanUyarilari { get; set; } = new();
}

public class SayfaliFirsatCevabi
{
    public int ToplamKayit { get; set; }
    public int Sayfa { get; set; }
    public int SayfaBoyutu { get; set; }
    public int ToplamSayfa { get; set; }
    public List<FirsatDto> Kayitlar { get; set; } = new();
}