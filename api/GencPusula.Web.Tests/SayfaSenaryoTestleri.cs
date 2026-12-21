using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GencPusula.Web.Controllers.Api;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Pages;
using GencPusula.Web.Pages.Yonetim;
using GencPusula.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Tests;

public class SayfaSenaryoTestleri
{
    private static ApplicationDbContext BellekDb() => TestYardimcilari.BellekDb();

    private static DefaultHttpContext KullaniciBaglami(string kullaniciId = "ogrenci-1", string rol = Roller.Kullanici) =>
        TestYardimcilari.HttpBaglami(kullaniciId, rol);

    private static Firsat OrnekFirsat(string baslik, string onayDurumu) => new()
    {
        FirsatTuru = "Burs",
        Baslik = baslik,
        Aciklama = "Test açıklaması",
        SonBasvuruTarihi = DateTime.UtcNow.AddDays(20),
        Sehir = "Ankara",
        KaynakBaglantisi = "https://ornek.com/ilan",
        OnayDurumu = onayDurumu
    };

    private static async Task<(Firsat Firsat, BasvuruKaydi Kayit)> KayitliBasvuruOlusturAsync(
        ApplicationDbContext db,
        string kullaniciId = "ogrenci-1")
    {
        var firsat = OrnekFirsat("Test Bursu", OnayDurumlari.Onayli);
        var profil = new KullaniciProfili
        {
            KullaniciId = kullaniciId,
            AdSoyad = "Test Öğrenci",
            Bolum = "Bilgisayar Mühendisliği",
            Sinif = "3. Sınıf",
            IlgiAlanlari = "Yazılım",
            TercihEdilenTurler = "Burs",
            Sehir = "Ankara"
        };

        db.Firsatlar.Add(firsat);
        db.KullaniciProfilleri.Add(profil);
        await db.SaveChangesAsync();

        var kayit = new BasvuruKaydi
        {
            FirsatId = firsat.Id,
            KullaniciProfiliId = profil.Id,
            BasvuruDurumu = BasvuruDurumlari.Ilgileniyorum
        };

        db.BasvuruKayitlari.Add(kayit);
        await db.SaveChangesAsync();

        return (firsat, kayit);
    }

    [Fact]
    public async Task B4_KayitliFirsatlar_GecersizBasvuruDurumu_Reddedilir()
    {
        using var db = BellekDb();
        var (firsat, kayit) = await KayitliBasvuruOlusturAsync(db);
        var httpContext = KullaniciBaglami();

        var sayfa = new KayitliFirsatlarModel(db)
        {
            PageContext = new PageContext { HttpContext = httpContext },
            TempData = TestYardimcilari.TempDataOlustur(httpContext)
        };

        var sonuc = await sayfa.OnPostDurumGuncelleAsync(firsat.Id, "GecersizDurum", "Not");

        Assert.IsType<RedirectToPageResult>(sonuc);
        Assert.Equal("Geçersiz bir başvuru durumu seçildi.", sayfa.TempData["UyariMesaji"]);
        Assert.Equal(BasvuruDurumlari.Ilgileniyorum, db.BasvuruKayitlari.Single(b => b.Id == kayit.Id).BasvuruDurumu);
    }

    [Fact]
    public async Task B4_FirsatDetay_GecersizBasvuruDurumu_Reddedilir()
    {
        using var db = BellekDb();
        var (firsat, kayit) = await KayitliBasvuruOlusturAsync(db);
        var httpContext = KullaniciBaglami();

        var sayfa = new FirsatDetayModel(db)
        {
            PageContext = new PageContext { HttpContext = httpContext },
            TempData = TestYardimcilari.TempDataOlustur(httpContext)
        };

        var sonuc = await sayfa.OnPostDurumGuncelleAsync(firsat.Id, "GecersizDurum");

        Assert.IsType<RedirectToPageResult>(sonuc);
        Assert.Equal("Geçersiz bir başvuru durumu seçildi.", sayfa.TempData["UyariMesaji"]);
        Assert.Equal(BasvuruDurumlari.Ilgileniyorum, db.BasvuruKayitlari.Single(b => b.Id == kayit.Id).BasvuruDurumu);
    }

    [Fact]
    public async Task FirsatDetay_GirisliKullaniciIcinUygunlukBadgeVerisiniUretir()
    {
        using var db = BellekDb();
        var (firsat, _) = await KayitliBasvuruOlusturAsync(db);
        var http = KullaniciBaglami();
        var sayfa = new FirsatDetayModel(db)
        {
            PageContext = new PageContext { HttpContext = http },
            TempData = TestYardimcilari.TempDataOlustur(http)
        };

        var sonuc = await sayfa.OnGetAsync(firsat.Id);

        Assert.IsType<PageResult>(sonuc);
        Assert.NotNull(sayfa.UygunlukSonucu);
        Assert.False(string.IsNullOrWhiteSpace(sayfa.UygunlukSonucu!.Durum));
    }

    [Fact]
    public async Task F6_KayitliFirsatlar_1000KarakteriAsanNot_Reddedilir()
    {
        using var db = BellekDb();
        var (firsat, kayit) = await KayitliBasvuruOlusturAsync(db);
        var httpContext = KullaniciBaglami();

        var sayfa = new KayitliFirsatlarModel(db)
        {
            PageContext = new PageContext { HttpContext = httpContext },
            TempData = TestYardimcilari.TempDataOlustur(httpContext)
        };

        var uzunNot = new string('a', 1005);
        var sonuc = await sayfa.OnPostDurumGuncelleAsync(firsat.Id, BasvuruDurumlari.Hazirlaniyorum, uzunNot);

        Assert.IsType<RedirectToPageResult>(sonuc);
        Assert.Equal("Kişisel not en fazla 1000 karakter olabilir.", sayfa.TempData["UyariMesaji"]);
        Assert.Null(db.BasvuruKayitlari.Single(b => b.Id == kayit.Id).KisiselNotlar);
    }

    [Fact]
    public async Task E6_YonetimFirsatlar_KaydiOlmayanOnayDurumuFiltrelenince_BosListeDoner()
    {
        using var db = BellekDb();
        db.Firsatlar.Add(OrnekFirsat("Sadece Onaylı İlan", OnayDurumlari.Onayli));
        await db.SaveChangesAsync();

        var sayfa = new GencPusula.Web.Pages.Yonetim.FirsatlarModel(db)
        {
            PageContext = new PageContext { HttpContext = KullaniciBaglami("admin-1", Roller.Yonetici) },
            SeciliOnayDurumu = OnayDurumlari.OnayBekliyor
        };

        await sayfa.OnGetAsync();

        Assert.Empty(sayfa.Firsatlar);
    }
    [Theory]
    [InlineData("TÜBİTAK")]
    [InlineData("tübitak")]
    [InlineData("TUBITAK")]
    [InlineData("tubitak")]
    public async Task FirsatlarArama_TurkceBuyukKucukHarfFarkiniGozArdiEder(string aramaMetni)
    {
        using var db = BellekDb();
        db.Firsatlar.Add(OrnekFirsat("TÜBİTAK Lisans Bursu", OnayDurumlari.Onayli));
        await db.SaveChangesAsync();

        var sayfa = new GencPusula.Web.Pages.FirsatlarModel(db)
        {
            PageContext = new PageContext { HttpContext = KullaniciBaglami() },
            AramaMetni = aramaMetni
        };

        await sayfa.OnGetAsync();

        var sonuc = Assert.Single(sayfa.FirsatListesi);
        Assert.Equal("TÜBİTAK Lisans Bursu", sonuc.Baslik);

        var yonetim = new GencPusula.Web.Pages.Yonetim.FirsatlarModel(db)
        {
            PageContext = new PageContext { HttpContext = KullaniciBaglami("admin-1", Roller.Yonetici) },
            AramaMetni = aramaMetni
        };
        await yonetim.OnGetAsync();
        Assert.Equal("TÜBİTAK Lisans Bursu", Assert.Single(yonetim.Firsatlar).Baslik);
    }

    [Fact]
    public async Task KayitliFirsatlar_OnaysizFirsatKaydedilemez()
    {
        using var db = BellekDb();
        var firsat = OrnekFirsat("Onay Bekleyen İlan", OnayDurumlari.OnayBekliyor);
        db.Firsatlar.Add(firsat);
        db.KullaniciProfilleri.Add(new KullaniciProfili
        {
            KullaniciId = "ogrenci-1",
            AdSoyad = "Test Öğrenci",
            Bolum = "Bilgisayar Mühendisliği",
            Sinif = "3. Sınıf",
            IlgiAlanlari = "Yazılım",
            TercihEdilenTurler = "Staj",
            Sehir = "Ankara"
        });
        await db.SaveChangesAsync();

        var api = new KayitliFirsatlarController(db)
        {
            ControllerContext = new ControllerContext { HttpContext = KullaniciBaglami() }
        };

        var cevap = await api.Ekle(new KayitliFirsatIstegi { FirsatId = firsat.Id });

        Assert.IsType<NotFoundObjectResult>(cevap);
        Assert.Empty(db.BasvuruKayitlari);
    }

    [Fact]
    public async Task KayitliFirsatlar_OnayliFirsatKaydedilir()
    {
        using var db = BellekDb();
        var firsat = OrnekFirsat("Onaylı İlan", OnayDurumlari.Onayli);
        db.Firsatlar.Add(firsat);
        db.KullaniciProfilleri.Add(new KullaniciProfili
        {
            KullaniciId = "ogrenci-1",
            AdSoyad = "Test Öğrenci",
            Bolum = "Bilgisayar Mühendisliği",
            Sinif = "3. Sınıf",
            IlgiAlanlari = "Yazılım",
            TercihEdilenTurler = "Staj",
            Sehir = "Ankara"
        });
        await db.SaveChangesAsync();

        var api = new KayitliFirsatlarController(db)
        {
            ControllerContext = new ControllerContext { HttpContext = KullaniciBaglami() }
        };

        var sonuc = await api.Ekle(new KayitliFirsatIstegi { FirsatId = firsat.Id });

        var olusturulan = Assert.IsType<ObjectResult>(sonuc);
        Assert.Equal(201, olusturulan.StatusCode);
        Assert.Single(db.BasvuruKayitlari);
    }

    [Fact]
    public async Task KayitliFirsatlar_GecersizBasvuruDurumu_ApiReddeder()
    {
        using var db = BellekDb();
        var (_, kayit) = await KayitliBasvuruOlusturAsync(db);
        var api = new KayitliFirsatlarController(db)
        {
            ControllerContext = new ControllerContext { HttpContext = KullaniciBaglami() }
        };

        var sonuc = await api.Guncelle(kayit.Id, new KayitliFirsatGuncelleIstegi
        {
            BasvuruDurumu = "GecersizDurum",
            KisiselNotlar = "Not"
        });

        var cevap = Assert.IsType<ObjectResult>(sonuc);
        var hata = Assert.IsType<ValidationProblemDetails>(cevap.Value);
        Assert.Contains("Geçerli bir başvuru durumu seçin.", hata.Errors[nameof(KayitliFirsatGuncelleIstegi.BasvuruDurumu)]);
    }

    [Fact]
    public async Task Kategoriler_TekrarlananYarismaKaydini_TekillestirirVeTurkceGosterir()
    {
        using var db = BellekDb();
        db.Kategoriler.AddRange(
            new Kategori { Ad = "Yarisma" },
            new Kategori { Ad = "Yarışma" });
        await db.SaveChangesAsync();

        var kategoriler = await KategoriListesi.YukleAsync(db);

        Assert.Equal("Yarisma", Assert.Single(kategoriler));
        Assert.Equal("Yarışma", KategoriGorselleri.GorunenAd(kategoriler[0]));
    }

    [Fact]
    public async Task FirsatlarSayfasi_KategoriFiltresi_TurkceVeAsciiAyniSonucuVerir()
    {
        using var db = BellekDb();
        var firsat = OrnekFirsat("Yarışma İlanı", OnayDurumlari.Onayli);
        firsat.FirsatTuru = "Yarisma";
        db.Firsatlar.Add(firsat);
        await db.SaveChangesAsync();

        var sayfa = new GencPusula.Web.Pages.FirsatlarModel(db)
        {
            PageContext = new PageContext { HttpContext = KullaniciBaglami() },
            SeciliKategori = "Yarışma"
        };

        await sayfa.OnGetAsync();

        Assert.Equal("Yarışma İlanı", Assert.Single(sayfa.FirsatListesi).Baslik);
    }

}
