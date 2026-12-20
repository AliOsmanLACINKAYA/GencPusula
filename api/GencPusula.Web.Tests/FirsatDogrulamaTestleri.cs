using System.ComponentModel.DataAnnotations;
using GencPusula.Web.Models;
using GencPusula.Web.Pages;
using GencPusula.Web.Pages.Yonetim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Primitives;

namespace GencPusula.Web.Tests;

public class FirsatDogrulamaTestleri
{
    private static DefaultHttpContext YoneticiBaglami()
    {
        var http = TestYardimcilari.HttpBaglami("admin-1", Roller.Yonetici);
        http.Request.ContentType = "application/x-www-form-urlencoded";
        http.Request.Form = new FormCollection(new Dictionary<string, StringValues>
        {
            ["Firsat.SonBasvuruTarihi"] = string.Empty
        });
        return http;
    }

    private static Firsat OrnekFirsat(DateTime tarih) => new()
    {
        FirsatTuru = "Staj",
        Baslik = "Staj İlanı",
        Aciklama = "Açıklama",
        SonBasvuruTarihi = tarih,
        Sehir = "Ankara",
        KaynakBaglantisi = "https://ornek.com/ilan"
    };

    private static PageContext BosTarihBaglami()
    {
        var http = TestYardimcilari.HttpBaglami();
        http.Request.ContentType = "application/x-www-form-urlencoded";
        http.Request.Form = new FormCollection(new Dictionary<string, StringValues>
        {
            ["Firsat.SonBasvuruTarihi"] = string.Empty
        });
        return new PageContext { HttpContext = http };
    }

    [Fact]
    public void Gecmis_SonBasvuruTarihi_Hata_Verir()
    {
        var firsat = new Firsat { SonBasvuruTarihi = DateTime.Today.AddDays(-1) };

        var sonuclar = firsat.Validate(new ValidationContext(firsat)).ToList();

        var hata = Assert.Single(sonuclar);
        Assert.Contains(nameof(Firsat.SonBasvuruTarihi), hata.MemberNames);
        Assert.Contains("geçmiş", hata.ErrorMessage);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Bugun_Veya_Gelecek_Tarih_Hata_Vermez(int gunSonra)
    {
        var firsat = new Firsat { SonBasvuruTarihi = DateTime.Today.AddDays(gunSonra) };

        Assert.Empty(firsat.Validate(new ValidationContext(firsat)));
    }

    [Fact]
    public async Task FirsatEkle_BosTarih_ZorunlulukHatasiEkler()
    {
        using var db = TestYardimcilari.BellekDb();
        var sayfa = new FirsatEkleModel(db) { PageContext = BosTarihBaglami() };

        var sonuc = await sayfa.OnPostAsync();

        Assert.IsType<PageResult>(sonuc);
        Assert.Contains(
            sayfa.ModelState["Firsat.SonBasvuruTarihi"]!.Errors,
            h => h.ErrorMessage == "Son başvuru tarihi zorunludur.");
    }

    [Fact]
    public async Task FirsatEkle_DigerAlanlarHataliIkenDe_GecmisTarihHatasiEkler()
    {
        using var db = TestYardimcilari.BellekDb();
        var sayfa = new FirsatEkleModel(db)
        {
            PageContext = new PageContext { HttpContext = new DefaultHttpContext() },
            Firsat = new Firsat { SonBasvuruTarihi = DateTime.Today.AddDays(-1) }
        };
        sayfa.ModelState.AddModelError("Firsat.Baslik", "Başlık alanı zorunludur.");

        var sonuc = await sayfa.OnPostAsync();

        Assert.IsType<PageResult>(sonuc);
        var hatalar = sayfa.ModelState["Firsat.SonBasvuruTarihi"]?.Errors;
        Assert.NotNull(hatalar);
        Assert.Contains(hatalar, h => h.ErrorMessage == "Son başvuru tarihi geçmiş olamaz.");
    }

    [Fact]
    public async Task FirsatDetay_Duzenleme_BosTarih_ZorunlulukHatasiEkler()
    {
        using var db = TestYardimcilari.BellekDb(kategoriEkle: true);
        var mevcut = OrnekFirsat(DateTime.Today.AddDays(5));
        db.Firsatlar.Add(mevcut);
        await db.SaveChangesAsync();
        var http = YoneticiBaglami();
        var sayfa = new FirsatDetayModel(db)
        {
            PageContext = new PageContext { HttpContext = http },
            TempData = TestYardimcilari.TempDataOlustur(http),
            Firsat = new Firsat
            {
                Id = mevcut.Id,
                FirsatTuru = mevcut.FirsatTuru,
                SonBasvuruTarihi = mevcut.SonBasvuruTarihi
            }
        };

        var sonuc = await sayfa.OnPostKaydetAsync(mevcut.Id);

        Assert.IsType<PageResult>(sonuc);
        Assert.Contains(
            sayfa.ModelState["Firsat.SonBasvuruTarihi"]!.Errors,
            h => h.ErrorMessage == "Son başvuru tarihi zorunludur.");
    }

    [Fact]
    public async Task FirsatDetay_Duzenleme_GecmisTarih_HatasiEkler()
    {
        using var db = TestYardimcilari.BellekDb(kategoriEkle: true);
        var mevcut = OrnekFirsat(DateTime.Today.AddDays(5));
        db.Firsatlar.Add(mevcut);
        await db.SaveChangesAsync();
        var http = TestYardimcilari.HttpBaglami("admin-1", Roller.Yonetici);
        var sayfa = new FirsatDetayModel(db)
        {
            PageContext = new PageContext { HttpContext = http },
            TempData = TestYardimcilari.TempDataOlustur(http),
            Firsat = new Firsat
            {
                Id = mevcut.Id,
                FirsatTuru = mevcut.FirsatTuru,
                SonBasvuruTarihi = DateTime.Today.AddDays(-1)
            }
        };

        var sonuc = await sayfa.OnPostKaydetAsync(mevcut.Id);

        Assert.IsType<PageResult>(sonuc);
        Assert.Contains(
            sayfa.ModelState["Firsat.SonBasvuruTarihi"]!.Errors,
            h => h.ErrorMessage == "Son başvuru tarihi geçmiş olamaz.");
    }
}
