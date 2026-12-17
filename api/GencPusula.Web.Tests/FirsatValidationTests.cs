using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Pages.Yonetim;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;

namespace GencPusula.Web.Tests;

public class FirsatValidationTests
{
    private static ApplicationDbContext BellekDb()
    {
        var secenekler = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(secenekler);
    }

    [Fact]
    public void Gecmis_SonBasvuruTarihi_Hata_Verir()
    {
        var firsat = new Firsat
        {
            SonBasvuruTarihi = DateTime.Today.AddDays(-1)
        };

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
        var firsat = new Firsat
        {
            SonBasvuruTarihi = DateTime.Today.AddDays(gunSonra)
        };

        Assert.Empty(firsat.Validate(new ValidationContext(firsat)));
    }

    private static PageContext BosTarihBaglami()
    {
        var http = new DefaultHttpContext();
        http.Request.ContentType = "application/x-www-form-urlencoded";
        http.Request.Form = new FormCollection(new Dictionary<string, StringValues>
        {
            ["Firsat.SonBasvuruTarihi"] = string.Empty
        });
        return new PageContext { HttpContext = http };
    }

    [Fact]
    public async Task FirsatEkle_BosTarih_ZorunlulukHatasiEkler()
    {
        using var db = BellekDb();
        var sayfa = new FirsatEkleModel(db) { PageContext = BosTarihBaglami() };

        var sonuc = await sayfa.OnPostAsync();

        Assert.IsType<PageResult>(sonuc);
        Assert.Contains(
            sayfa.ModelState["Firsat.SonBasvuruTarihi"]!.Errors,
            h => h.ErrorMessage == "Son başvuru tarihi zorunludur.");
    }

    [Fact]
    public async Task FirsatDuzenle_BosTarih_ZorunlulukHatasiEkler()
    {
        using var db = BellekDb();
        var sayfa = new FirsatDuzenleModel(db) { PageContext = BosTarihBaglami() };

        var sonuc = await sayfa.OnPostAsync();

        Assert.IsType<PageResult>(sonuc);
        Assert.Contains(
            sayfa.ModelState["Firsat.SonBasvuruTarihi"]!.Errors,
            h => h.ErrorMessage == "Son başvuru tarihi zorunludur.");
    }

    [Fact]
    public async Task FirsatEkle_DigerAlanlarHataliIkenDe_GecmisTarihHatasiEkler()
    {
        using var db = BellekDb();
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
    public async Task FirsatDuzenle_DigerAlanlarHataliIkenDe_GecmisTarihHatasiEkler()
    {
        using var db = BellekDb();
        var sayfa = new FirsatDuzenleModel(db)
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
}