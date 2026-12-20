using System.ComponentModel.DataAnnotations;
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

    private bool YoneticiMi => User.YoneticiMi();

    private Task<KullaniciProfili?> ProfilGetirAsync() =>
        _db.KullaniciProfilleri
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.KullaniciId == User.KullaniciId());

    private static IActionResult Bulunamadi() =>
        new NotFoundObjectResult(new { kod = "Bulunamadi", mesaj = "Fırsat bulunamadı." });

    private async Task KategoriDogrulaAsync(string firsatTuru)
    {
        if (!await _db.Kategoriler.AnyAsync(k => k.Ad == firsatTuru))
            ModelState.AddModelError(nameof(Firsat.FirsatTuru), FirsatKurallari.GecerliKategoriMesaji);
    }

    [HttpGet]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public async Task<IActionResult> Listele([FromQuery] string? onayDurumu = null)
    {
        var sorgu = _db.Firsatlar.AsNoTracking().AsQueryable().OnayDurumunaGore(YoneticiMi, onayDurumu);

        var firsatlar = await sorgu
            .AktifOnceSirala()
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
            sorgu = sorgu.KategoriIceren(kategori);

        if (!string.IsNullOrWhiteSpace(sehir))
            sorgu = sorgu.SehirIceren(sehir);

        if (!string.IsNullOrWhiteSpace(arama))
            sorgu = sorgu.AramaIceren(arama);

        var toplamKayit = await sorgu.CountAsync();
        var kayitlar = await sorgu
            .AktifOnceSirala()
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
        await KategoriDogrulaAsync(istek.FirsatTuru);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var firsat = new Firsat();
        FirsatKurallari.BilgileriUygula(firsat, istek);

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

        await KategoriDogrulaAsync(istek.FirsatTuru);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        FirsatKurallari.BilgileriUygula(firsat, istek);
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
    [Required(ErrorMessage = "Onay durumu zorunludur.")]
    [MaxLength(20, ErrorMessage = "Onay durumu en fazla 20 karakter olabilir.")]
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
    public string KaynakBaglantisi { get; set; } = string.Empty;
    public string? OnayDurumu { get; set; }
    public string? GerekliBolum { get; set; }
    public string? GerekliSinif { get; set; }
    public decimal? MinNotOrtalamasi { get; set; }
    public string? GerekliDilSeviyesi { get; set; }
    public UygunlukDto Uygunluk { get; set; } = new();

    public static FirsatDto Olustur(Firsat firsat, KullaniciProfili? profil, bool yoneticiMi = false)
    {
        var sonuc = UygunlukKurallari.Degerlendir(firsat, profil);

        return new FirsatDto
        {
            Id = firsat.Id,
            Baslik = firsat.Baslik,
            Aciklama = firsat.Aciklama,
            FirsatTuru = firsat.FirsatTuru,
            Sehir = KonumBolgeleri.Normalle(firsat.Sehir),
            SonBasvuruTarihi = firsat.SonBasvuruTarihi,
            SonKontrolTarihi = yoneticiMi ? firsat.SonKontrolTarihi : null,
            KaynakBaglantisi = firsat.KaynakBaglantisi,
            OnayDurumu = yoneticiMi ? firsat.OnayDurumu : null,
            GerekliBolum = firsat.GerekliBolum,
            GerekliSinif = firsat.GerekliSinif,
            MinNotOrtalamasi = firsat.MinNotOrtalamasi,
            GerekliDilSeviyesi = firsat.GerekliDilSeviyesi,
            Uygunluk = new UygunlukDto
            {
                Durum = sonuc.Durum,
                Neden = sonuc.Neden,
                ProfilUyarilari = sonuc.ProfilUyarilari,
                IlanUyarilari = sonuc.IlanUyarilari,
                Karsilananlar = sonuc.Karsilananlar,
                Karsilanmayanlar = sonuc.Karsilanmayanlar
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
    public List<string> Karsilananlar { get; set; } = new();
    public List<string> Karsilanmayanlar { get; set; } = new();
}

public class SayfaliFirsatCevabi
{
    public int ToplamKayit { get; set; }
    public int Sayfa { get; set; }
    public int SayfaBoyutu { get; set; }
    public int ToplamSayfa { get; set; }
    public List<FirsatDto> Kayitlar { get; set; } = new();
}
