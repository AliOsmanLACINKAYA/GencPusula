using System.Security.Claims;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Tests;

internal static class TestYardimcilari
{
    public static ApplicationDbContext BellekDb(bool kategoriEkle = false)
    {
        var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.Database.EnsureCreated();

        if (kategoriEkle)
        {
            db.Kategoriler.Add(new Kategori { Ad = "Staj" });
            db.SaveChanges();
        }

        return db;
    }

    public static ClaimsPrincipal Kimlik(string kullaniciId = "user-1", string rol = Roller.Kullanici) =>
        new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, kullaniciId),
            new Claim(ClaimTypes.Role, rol)
        ], "Test"));

    public static DefaultHttpContext HttpBaglami(string kullaniciId = "ogrenci-1", string rol = Roller.Kullanici) =>
        new() { User = Kimlik(kullaniciId, rol) };

    public static TempDataDictionary TempDataOlustur(HttpContext http) =>
        new(http, new SahteTempDataProvider());

    public static void ControllerKur(ControllerBase controller, HttpContext http) =>
        controller.ControllerContext = new ControllerContext { HttpContext = http };

    public static KullaniciProfili OrnekProfil(string kullaniciId = "ogrenci-1") => new()
    {
        KullaniciId = kullaniciId,
        AdSoyad = "Test Öğrenci",
        Bolum = "Bilgisayar Mühendisliği",
        Sinif = "3. Sınıf",
        IlgiAlanlari = "Yazılım",
        TercihEdilenTurler = "Burs",
        Sehir = "Ankara"
    };

    private sealed class SahteTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
