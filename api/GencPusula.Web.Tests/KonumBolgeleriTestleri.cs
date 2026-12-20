using System.Security.Claims;
using GencPusula.Web.Controllers.Api;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services.Kaynaklar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Tests;

public class KonumBolgeleriTestleri
{
    private static ApplicationDbContext BellekDb() => TestYardimcilari.BellekDb();

    private static FirsatlarController Api(ApplicationDbContext db, string rol = Roller.Kullanici)
    {
        var api = new FirsatlarController(db);
        TestYardimcilari.ControllerKur(api, TestYardimcilari.HttpBaglami("kullanici-1", rol));
        return api;
    }

    private static Firsat Ilan(string baslik, string sehir, DateTime sonTarih, string onay = OnayDurumlari.Onayli) => new()
    {
        FirsatTuru = "Etkinlik",
        Baslik = baslik,
        Aciklama = "Test açıklaması",
        SonBasvuruTarihi = sonTarih,
        Sehir = sehir,
        KaynakBaglantisi = $"https://ornek.com/{baslik}",
        OnayDurumu = onay
    };

    [Theory]
    [InlineData("Beyoğlu", "İstanbul")]
    [InlineData("Beşiktaş", "İstanbul")]
    [InlineData("İstanbul, Kadıköy", "İstanbul")]
    [InlineData("İstanbul,Tümü", "İstanbul")]
    [InlineData("Ankara, Çankaya", "Ankara")]
    [InlineData("Kocaeli,Gebze", "Kocaeli")]
    [InlineData("Sakarya,Akyazı", "Sakarya")]
    [InlineData("Muratpaşa", "Antalya")]
    [InlineData("Osmangazi", "Bursa")]
    [InlineData("Çorlu", "Tekirdağ")]
    [InlineData("istanbul", "İstanbul")]
    [InlineData("İzmir, Türkiye", "İzmir")]
    [InlineData("Türkiye Geneli", "Türkiye Geneli")]
    [InlineData("Remote", "Online")]
    public void Normalle_IlceVeSerbestMetinleri_BolgeyeCevirir(string ham, string beklenen)
    {
        Assert.Equal(beklenen, KonumBolgeleri.Normalle(ham));
    }

    [Fact]
    public async Task KaynakImportu_Sehirleri_BolgeyeCevirir()
    {
        using var db = BellekDb();
        var servis = new KaynakImportServisi(db, null!);

        await servis.KaydetAsync([Ilan("Pera", "Beyoğlu", DateTime.UtcNow.AddDays(30))]);

        Assert.Equal("İstanbul", db.Firsatlar.Single().Sehir);
    }

    [Fact]
    public async Task KaynakImportu_MevcutIlaninSehriniEzmez()
    {
        using var db = BellekDb();
        db.Firsatlar.Add(Ilan("Pera", "Ankara", DateTime.UtcNow.AddDays(30)));
        await db.SaveChangesAsync();
        var servis = new KaynakImportServisi(db, null!);

        var (eklenen, tekrar) = await servis.KaydetAsync(
            [Ilan("Pera", "Beyoğlu", DateTime.UtcNow.AddDays(30))]);

        Assert.Equal((0, 1), (eklenen, tekrar));
        Assert.Equal("Ankara", db.Firsatlar.Single().Sehir);
    }

    [Fact]
    public async Task ApiArama_IlceAdiyla_Araninca_IliBulur()
    {
        using var db = BellekDb();
        db.Firsatlar.Add(Ilan("Pera", "İstanbul", DateTime.UtcNow.AddDays(30)));
        await db.SaveChangesAsync();

        var sonuc = await Api(db).Ara(null, "Beyoğlu", null);

        var ok = Assert.IsType<OkObjectResult>(sonuc);
        var cevap = Assert.IsType<SayfaliFirsatCevabi>(ok.Value);
        Assert.Single(cevap.Kayitlar);
        Assert.Equal("İstanbul", cevap.Kayitlar[0].Sehir);
    }

    [Fact]
    public async Task ApiListe_OnaysizIlanlari_NormalKullaniciyaGostermez()
    {
        using var db = BellekDb();
        db.Firsatlar.AddRange(
            Ilan("Aktif", "Ankara", DateTime.UtcNow.AddDays(5)),
            Ilan("Süresi Dolmuş", "Ankara", DateTime.UtcNow.AddDays(-1)),
            Ilan("Onay Bekliyor", "Ankara", DateTime.UtcNow.AddDays(5), OnayDurumlari.OnayBekliyor));
        await db.SaveChangesAsync();

        var kullaniciSonuc = await Api(db).Listele();
        var kullaniciListe = Assert.IsType<OkObjectResult>(kullaniciSonuc).Value as List<FirsatDto>;
        Assert.NotNull(kullaniciListe);
        Assert.Equal(2, kullaniciListe!.Count);
        Assert.Contains(kullaniciListe, f => f.Baslik == "Aktif");
        Assert.Contains(kullaniciListe, f => f.Baslik == "Süresi Dolmuş");

        var yoneticiSonuc = await Api(db, Roller.Yonetici).Listele();
        var yoneticiListe = Assert.IsType<OkObjectResult>(yoneticiSonuc).Value as List<FirsatDto>;
        Assert.Equal(3, yoneticiListe!.Count);
    }
}
