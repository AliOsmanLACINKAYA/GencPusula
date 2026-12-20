using System.Security.Claims;
using GencPusula.Web.Controllers.Api;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Pages;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Tests;

public class YetkiVeGorunurlukTestleri
{
    private static ApplicationDbContext Db() => TestYardimcilari.BellekDb();

    private static DefaultHttpContext Baglam(string rol = Roller.Kullanici) =>
        TestYardimcilari.HttpBaglami("ogrenci-1", rol);

    private static async Task<(Firsat Firsat, BasvuruKaydi Kayit)> KayitliOnaysizFirsatAsync(
        ApplicationDbContext db, string onay = OnayDurumlari.OnayBekliyor)
    {
        var firsat = new Firsat
        {
            FirsatTuru = "Burs",
            Baslik = "Onaysız İlan",
            Aciklama = "Açıklama",
            SonBasvuruTarihi = DateTime.UtcNow.AddDays(20),
            Sehir = "Ankara",
            KaynakBaglantisi = "https://ornek.com/ilan",
            OnayDurumu = onay
        };
        var profil = new KullaniciProfili
        {
            KullaniciId = "ogrenci-1",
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
    public async Task KayitliFirsatApi_OnaysizFirsatinKaydiGuncellenemez()
    {
        using var db = Db();
        var (_, kayit) = await KayitliOnaysizFirsatAsync(db);
        var api = new KayitliFirsatlarController(db);
        TestYardimcilari.ControllerKur(api, Baglam());

        var sonuc = await api.Guncelle(kayit.Id, new KayitliFirsatGuncelleIstegi
        {
            BasvuruDurumu = BasvuruDurumlari.Basvurdum,
            KisiselNotlar = "Değişmemeli"
        });

        Assert.IsType<NotFoundObjectResult>(sonuc);
        var dbKayit = db.BasvuruKayitlari.Single();
        Assert.Equal(BasvuruDurumlari.Ilgileniyorum, dbKayit.BasvuruDurumu);
        Assert.Null(dbKayit.KisiselNotlar);
    }

    [Fact]
    public async Task FirsatDetay_OnaysizFirsatinDurumuGuncellenemez()
    {
        using var db = Db();
        var (firsat, _) = await KayitliOnaysizFirsatAsync(db);
        var http = Baglam();
        var sayfa = new FirsatDetayModel(db)
        {
            PageContext = new PageContext { HttpContext = http },
            TempData = TestYardimcilari.TempDataOlustur(http)
        };

        var sonuc = await sayfa.OnPostDurumGuncelleAsync(firsat.Id, BasvuruDurumlari.Basvurdum);

        var yonlendirme = Assert.IsType<RedirectToPageResult>(sonuc);
        Assert.Equal("/Firsatlar", yonlendirme.PageName);
        Assert.Equal(BasvuruDurumlari.Ilgileniyorum, db.BasvuruKayitlari.Single().BasvuruDurumu);
    }

    [Fact]
    public async Task KayitliFirsatlarSayfasi_OnaysizFirsatinDurumuGuncellenemez()
    {
        using var db = Db();
        var (firsat, _) = await KayitliOnaysizFirsatAsync(db);
        var http = Baglam();
        var sayfa = new KayitliFirsatlarModel(db)
        {
            PageContext = new PageContext { HttpContext = http },
            TempData = TestYardimcilari.TempDataOlustur(http)
        };

        var sonuc = await sayfa.OnPostDurumGuncelleAsync(firsat.Id, BasvuruDurumlari.Basvurdum, "Not");

        Assert.IsType<RedirectToPageResult>(sonuc);
        var kayit = db.BasvuruKayitlari.Single();
        Assert.Equal(BasvuruDurumlari.Ilgileniyorum, kayit.BasvuruDurumu);
        Assert.Null(kayit.KisiselNotlar);
    }

    [Fact]
    public async Task FirsatlarSayfasi_IlceAdiylaGelenBolgeFiltresini_Kanoniklestirir()
    {
        using var db = Db();
        db.Firsatlar.Add(new Firsat
        {
            FirsatTuru = "Etkinlik",
            Baslik = "Pera Müzesi",
            Aciklama = "Açıklama",
            SonBasvuruTarihi = DateTime.UtcNow.AddDays(20),
            Sehir = "İstanbul",
            KaynakBaglantisi = "https://ornek.com/pera",
            OnayDurumu = OnayDurumlari.Onayli
        });
        await db.SaveChangesAsync();

        var sayfa = new FirsatlarModel(db)
        {
            PageContext = new PageContext { HttpContext = Baglam() },
            SeciliSehir = "Beyoğlu"
        };

        await sayfa.OnGetAsync();

        Assert.Equal("İstanbul", sayfa.SeciliSehir);
        Assert.Single(sayfa.FirsatListesi);
        Assert.Equal("Pera Müzesi", sayfa.FirsatListesi[0].Baslik);
    }

    [Fact]
    public void Uygunluk_BolumVeSinifAyiricilari_SlashVeNoktaliVirguluDestekler()
    {
        var firsat = new Firsat
        {
            GerekliBolum = "Bilgisayar Mühendisliği / Yazılım Mühendisliği",
            GerekliSinif = "3. Sınıf; 4. Sınıf"
        };
        var profil = new KullaniciProfili
        {
            Bolum = "Yazılım Mühendisliği",
            Sinif = "4. Sınıf"
        };

        var sonuc = UygunlukKurallari.Degerlendir(firsat, profil);

        Assert.Equal("Uygun", sonuc.Durum);
    }

    [Fact]
    public void TarihUtc_SaatDilimiOlanTarihte_GunuKaydirmaz()
    {
        var tarih = GencPusula.Web.Services.Kaynaklar.KaynakYardimci.TarihUtc("2099-12-12T00:00:00+03:00");

        Assert.Equal(new DateTime(2099, 12, 12, 0, 0, 0, DateTimeKind.Utc), tarih);
    }
}
