using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Pages;
using GencPusula.Web.Pages.Yonetim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Tests;

public class Hafta9SenaryoTests
{
    private sealed class SahteTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }

    private static ApplicationDbContext BellekDb()
    {
        var secenekler = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(secenekler);
    }

    private static DefaultHttpContext KullaniciBaglami(string kullaniciId = "ogrenci-1", string rol = Roller.Kullanici)
    {
        var kimlik = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, kullaniciId),
            new Claim(ClaimTypes.Role, rol)
        ], "Test"));

        return new DefaultHttpContext { User = kimlik };
    }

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
            TempData = new TempDataDictionary(httpContext, new SahteTempDataProvider())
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
            TempData = new TempDataDictionary(httpContext, new SahteTempDataProvider())
        };

        var sonuc = await sayfa.OnPostDurumGuncelleAsync(firsat.Id, "GecersizDurum");

        Assert.IsType<RedirectToPageResult>(sonuc);
        Assert.Equal("Geçersiz bir başvuru durumu seçildi.", sayfa.TempData["UyariMesaji"]);
        Assert.Equal(BasvuruDurumlari.Ilgileniyorum, db.BasvuruKayitlari.Single(b => b.Id == kayit.Id).BasvuruDurumu);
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
            TempData = new TempDataDictionary(httpContext, new SahteTempDataProvider())
        };

        var uzunNot = new string('a', 1005);
        var sonuc = await sayfa.OnPostDurumGuncelleAsync(firsat.Id, BasvuruDurumlari.Hazirlaniyorum, uzunNot);

        Assert.IsType<RedirectToPageResult>(sonuc);
        Assert.Equal("Kişisel not en fazla 1000 karakter olabilir.", sayfa.TempData["UyariMesaji"]);
        Assert.Null(db.BasvuruKayitlari.Single(b => b.Id == kayit.Id).KisiselNotlar);
    }

    [Fact]
    public async Task E5_FirsatOnay_BekleyenKayitYoksa_BosDurumDoner()
    {
        using var db = BellekDb();
        db.Firsatlar.AddRange(
            OrnekFirsat("Onaylı İlan", OnayDurumlari.Onayli),
            OrnekFirsat("Reddedilen İlan", OnayDurumlari.Reddedildi));
        await db.SaveChangesAsync();

        var sayfa = new FirsatOnayModel(db)
        {
            PageContext = new PageContext { HttpContext = KullaniciBaglami("admin-1", Roller.Yonetici) }
        };

        await sayfa.OnGetAsync();

        Assert.Empty(sayfa.OnayBekleyenler);
        Assert.Equal(0, sayfa.OnayBekleyenSayisi);
        Assert.Equal(1, sayfa.OnayliSayisi);
        Assert.Equal(1, sayfa.ReddedilenSayisi);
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
    }
}