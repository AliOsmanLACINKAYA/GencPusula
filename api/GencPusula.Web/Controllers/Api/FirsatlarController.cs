using System.ComponentModel.DataAnnotations;
using System.Globalization;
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

    private static IActionResult Bulunamadi() =>
        new NotFoundObjectResult(new { kod = "Bulunamadi", mesaj = "Fırsat bulunamadı." });

    private static readonly CultureInfo TurkceKultur = CultureInfo.GetCultureInfo("tr-TR");

    private static bool TarihCoz(string? metin, out DateTime tarih)
    {
        tarih = default;
        var deger = (metin ?? string.Empty).Trim();
        if (deger.Length == 0) return false;

        if (!DateTime.TryParse(deger, TurkceKultur, DateTimeStyles.None, out tarih)
            && !DateTime.TryParse(deger, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out tarih))
            return false;

        tarih = tarih.Date;
        return true;
    }

    private async Task<Firsat?> IstekDogrulaAsync(FirsatIstegi istek)
    {
        var kategori = await FirsatKurallari.KategoriEsleAsync(_db, istek.FirsatTuru);
        if (kategori is null)
            ModelState.AddModelError(nameof(FirsatIstegi.FirsatTuru), FirsatKurallari.GecerliKategoriMesaji);

        if (!TarihCoz(istek.SonBasvuruTarihi, out var tarih))
            ModelState.AddModelError(nameof(FirsatIstegi.SonBasvuruTarihi), "Geçerli bir tarih giriniz.");
        else if (tarih.Date < DateTime.Today)
            ModelState.AddModelError(nameof(FirsatIstegi.SonBasvuruTarihi), "Son başvuru tarihi geçmiş olamaz.");

        if (!ModelState.IsValid) return null;

        return new Firsat
        {
            FirsatTuru = kategori!,
            Baslik = istek.Baslik,
            Aciklama = istek.Aciklama,
            SonBasvuruTarihi = tarih.Date,
            Sehir = istek.Sehir,
            KaynakBaglantisi = istek.KaynakBaglantisi,
            GerekliBolum = istek.GerekliBolum,
            GerekliSinif = istek.GerekliSinif,
            MinNotOrtalamasi = istek.MinNotOrtalamasi,
            GerekliDilSeviyesi = istek.GerekliDilSeviyesi
        };
    }

    [HttpGet]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public async Task<IActionResult> Listele([FromQuery] string? onayDurumu = null)
    {
        var sorgu = _db.Firsatlar.AsNoTracking().AsQueryable().OnayDurumunaGore(YoneticiMi, onayDurumu);

        var firsatlar = await sorgu
            .AktifOnceSirala()
            .ToListAsync();

        var profil = await _db.ProfilGetirAsync(User.KullaniciId());

        return Ok(firsatlar.Select(f => FirsatDto.Olustur(f, profil, YoneticiMi)).ToList());
    }

    [HttpGet("sehirler")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public async Task<IActionResult> Sehirler()
    {
        var sehirler = await _db.Firsatlar
            .AsNoTracking()
            .OnayDurumunaGore(YoneticiMi, null)
            .Where(f => f.Sehir != "")
            .Select(f => f.Sehir)
            .Distinct()
            .ToListAsync();

        return Ok(sehirler
            .Select(KonumBolgeleri.Normalle)
            .Distinct()
            .OrderBy(s => s)
            .ToList());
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
        var atlama = (long)(sayfa - 1) * sayfaBoyutu;
        var kayitlar = atlama > int.MaxValue
            ? new List<Firsat>()
            : await sorgu
                .AktifOnceSirala()
                .Skip((int)atlama)
                .Take(sayfaBoyutu)
                .ToListAsync();

        var profil = await _db.ProfilGetirAsync(User.KullaniciId());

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
    public async Task<IActionResult> Ekle(FirsatIstegi istek)
    {
        var kaynak = await IstekDogrulaAsync(istek);
        if (kaynak is null) return ValidationProblem(ModelState);

        var firsat = new Firsat();
        FirsatKurallari.BilgileriUygula(firsat, kaynak);

        _db.Firsatlar.Add(firsat);
        await _db.SaveChangesAsync();

        return StatusCode(201, FirsatDto.Olustur(firsat, await _db.ProfilGetirAsync(User.KullaniciId()), YoneticiMi));
    }

    [HttpPut("{id:int}")]
    [Authorize(AuthenticationSchemes = "Bearer", Roles = Roller.Yonetici)]
    public async Task<IActionResult> Guncelle(int id, FirsatIstegi istek)
    {
        var firsat = await _db.Firsatlar.FindAsync(id);
        if (firsat is null) return Bulunamadi();

        var kaynak = await IstekDogrulaAsync(istek);
        if (kaynak is null) return ValidationProblem(ModelState);

        FirsatKurallari.BilgileriUygula(firsat, kaynak);
        await _db.SaveChangesAsync();

        return Ok(FirsatDto.Olustur(firsat, await _db.ProfilGetirAsync(User.KullaniciId()), YoneticiMi));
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

        return Ok(FirsatDto.Olustur(firsat, await _db.ProfilGetirAsync(User.KullaniciId()), YoneticiMi));
    }

    private async Task<Firsat?> GorunurFirsatGetirAsync(int id)
    {
        var firsat = await _db.Firsatlar.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
        return firsat is not null && (YoneticiMi || firsat.OnayDurumu == OnayDurumlari.Onayli)
            ? firsat
            : null;
    }

    [HttpGet("{id:int}/kontrol-listesi")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public async Task<IActionResult> KontrolListesi(int id)
    {
        var firsat = await GorunurFirsatGetirAsync(id);
        if (firsat is null) return Bulunamadi();

        var maddeler = await KontrolListesiKurallari.GetirVeyaOlusturAsync(_db, firsat);
        var kullaniciId = User.KullaniciId();
        var maddeIdleri = maddeler.Select(m => m.Id).ToList();
        var ilerlemeler = await _db.KullaniciKontrolMaddeleri
            .AsNoTracking()
            .Where(k => k.KullaniciId == kullaniciId && maddeIdleri.Contains(k.KontrolListesiMaddesiId))
            .ToListAsync();
        var harita = ilerlemeler.ToDictionary(k => k.KontrolListesiMaddesiId);

        return Ok(maddeler
            .Select(m => KontrolMaddesiDto.Olustur(m, harita.GetValueOrDefault(m.Id)))
            .ToList());
    }

    [HttpPatch("{id:int}/kontrol-listesi/{maddeId:int}")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public async Task<IActionResult> KontrolMaddesiDegistir(int id, int maddeId)
    {
        var firsat = await GorunurFirsatGetirAsync(id);
        if (firsat is null) return Bulunamadi();

        var madde = await _db.KontrolListesiMaddeleri
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == maddeId && m.FirsatId == id);
        if (madde is null) return Bulunamadi();

        var kullaniciId = User.KullaniciId();
        var ilerleme = await _db.KullaniciKontrolMaddeleri
            .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId && k.KontrolListesiMaddesiId == maddeId);
        if (ilerleme is null)
        {
            ilerleme = new KullaniciKontrolMaddesi
            {
                KullaniciId = kullaniciId,
                KontrolListesiMaddesiId = maddeId
            };
            _db.KullaniciKontrolMaddeleri.Add(ilerleme);
        }

        ilerleme.TamamlandiMi = !ilerleme.TamamlandiMi;
        ilerleme.TamamlanmaTarihi = ilerleme.TamamlandiMi ? DateTime.UtcNow : null;
        await _db.SaveChangesAsync();

        return Ok(KontrolMaddesiDto.Olustur(madde, ilerleme));
    }

    [HttpDelete("{id:int}/kontrol-listesi")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public async Task<IActionResult> KontrolListesiSifirla(int id)
    {
        var firsat = await GorunurFirsatGetirAsync(id);
        if (firsat is null) return Bulunamadi();

        var kullaniciId = User.KullaniciId();
        var maddeIdleri = await _db.KontrolListesiMaddeleri
            .Where(m => m.FirsatId == id)
            .Select(m => m.Id)
            .ToListAsync();
        var kayitlar = await _db.KullaniciKontrolMaddeleri
            .Where(k => k.KullaniciId == kullaniciId && maddeIdleri.Contains(k.KontrolListesiMaddesiId))
            .ToListAsync();
        if (kayitlar.Count > 0)
        {
            _db.KullaniciKontrolMaddeleri.RemoveRange(kayitlar);
            await _db.SaveChangesAsync();
        }

        return NoContent();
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

        var profil = await _db.ProfilGetirAsync(User.KullaniciId());
        return Ok(FirsatDto.Olustur(firsat, profil, YoneticiMi));
    }
}

public class FirsatIstegi
{
    [Required(ErrorMessage = "Fırsat türü zorunludur.")]
    [StringLength(50, ErrorMessage = "Fırsat türü en fazla 50 karakter olabilir.")]
    public string FirsatTuru { get; set; } = string.Empty;

    [Required(ErrorMessage = "Başlık alanı zorunludur.")]
    [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
    public string Baslik { get; set; } = string.Empty;

    [Required(ErrorMessage = "Açıklama alanı zorunludur.")]
    public string Aciklama { get; set; } = string.Empty;

    [Required(ErrorMessage = "Son başvuru tarihi zorunludur.")]
    public string SonBasvuruTarihi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şehir / bölge bilgisi zorunludur.")]
    [StringLength(100, ErrorMessage = "Şehir / bölge bilgisi en fazla 100 karakter olabilir.")]
    public string Sehir { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kaynak bağlantısı zorunludur.")]
    [Url(ErrorMessage = "Geçerli bir web adresi (http:// veya https://) giriniz.")]
    [StringLength(500, ErrorMessage = "Kaynak bağlantısı en fazla 500 karakter olabilir.")]
    public string KaynakBaglantisi { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Bölüm şartı en fazla 250 karakter olabilir.")]
    public string? GerekliBolum { get; set; }

    [StringLength(100, ErrorMessage = "Sınıf şartı en fazla 100 karakter olabilir.")]
    public string? GerekliSinif { get; set; }

    [Range(0.00, 4.00, ErrorMessage = "Minimum not ortalaması 0.00 ile 4.00 arasında olmalıdır.")]
    public decimal? MinNotOrtalamasi { get; set; }

    [StringLength(50, ErrorMessage = "Yabancı dil şartı en fazla 50 karakter olabilir.")]
    public string? GerekliDilSeviyesi { get; set; }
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
            Uygunluk = UygunlukDto.Olustur(sonuc)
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

    public static UygunlukDto Olustur(UygunlukSonucu sonuc) => new()
    {
        Durum = sonuc.Durum,
        Neden = sonuc.Neden,
        ProfilUyarilari = sonuc.ProfilUyarilari,
        IlanUyarilari = sonuc.IlanUyarilari,
        Karsilananlar = sonuc.Karsilananlar,
        Karsilanmayanlar = sonuc.Karsilanmayanlar
    };
}

public class KontrolMaddesiDto
{
    public int Id { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public bool TamamlandiMi { get; set; }
    public DateTime? TamamlanmaTarihi { get; set; }

    public static KontrolMaddesiDto Olustur(
        KontrolListesiMaddesi madde,
        KullaniciKontrolMaddesi? ilerleme) => new()
    {
        Id = madde.Id,
        Baslik = madde.Baslik,
        Aciklama = madde.Aciklama,
        TamamlandiMi = ilerleme?.TamamlandiMi == true,
        TamamlanmaTarihi = ilerleme?.TamamlandiMi == true ? ilerleme.TamamlanmaTarihi : null
    };
}

public class SayfaliFirsatCevabi
{
    public int ToplamKayit { get; set; }
    public int Sayfa { get; set; }
    public int SayfaBoyutu { get; set; }
    public int ToplamSayfa { get; set; }
    public List<FirsatDto> Kayitlar { get; set; } = new();
}
