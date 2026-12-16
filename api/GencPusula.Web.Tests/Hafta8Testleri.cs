using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Security.Claims;
using GencPusula.Web.Controllers.Api;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Tests;

// Hafta 8 (Kadirhan TOPAL): otomatik veri akışı, CRUD + PATCH onay + rol testleri,
// profil kaydetme ve uygunluk kontrolleri.
public class Hafta8Testleri
{
    private static ApplicationDbContext Db()
    {
        var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.Database.EnsureCreated();
        db.Kategoriler.Add(new Kategori { Ad = "Staj" });
        db.SaveChanges();
        return db;
    }

    private static ClaimsPrincipal Kimlik(string id = "user-1", string rol = Roller.Kullanici) =>
        new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, id),
            new Claim(ClaimTypes.Role, rol)
        ], "Test"));

    private static FirsatlarController FirsatApi(ApplicationDbContext db, ClaimsPrincipal kimlik)
    {
        var api = new FirsatlarController(db);
        api.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = kimlik }
        };
        return api;
    }

    private static ProfilController ProfilApi(ApplicationDbContext db, ClaimsPrincipal kimlik)
    {
        var api = new ProfilController(db);
        api.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = kimlik }
        };
        return api;
    }

    private static Firsat GecerliFirsat(string url = "https://ornek.com/ilan/1") => new()
    {
        FirsatTuru = "Staj",
        Baslik = "Yazılım Stajı",
        Aciklama = "Yazılım stajı ilanı",
        SonBasvuruTarihi = DateTime.UtcNow.AddDays(30),
        Sehir = "İstanbul",
        KaynakBaglantisi = url,
        GerekliBolum = "Bilgisayar",
        GerekliSinif = "2",
        MinNotOrtalamasi = 2.50m,
        GerekliDilSeviyesi = "B1"
    };

    private static ProfilIstegi GecerliProfil(decimal? not = 3.20m) => new()
    {
        AdSoyad = "Test Kullanıcı",
        Bolum = "Bilgisayar Mühendisliği",
        Sinif = "2. Sınıf",
        IlgiAlanlari = "yazılım",
        TercihEdilenTurler = "Staj",
        Sehir = "Ankara",
        GenelNotOrtalamasi = not,
        YabanciDilSeviyesi = "B2"
    };

    private static KullaniciProfili Profil(
        string bolum = "Bilgisayar Mühendisliği", string sinif = "2. Sınıf",
        decimal? not = 3.20m, string? dil = "B2") => new()
    {
        KullaniciId = "user-1",
        AdSoyad = "Test Kullanıcı",
        Bolum = bolum,
        Sinif = sinif,
        GenelNotOrtalamasi = not,
        YabanciDilSeviyesi = dil
    };

    private static List<string> Dogrula(object nesne)
    {
        var sonuclar = new List<ValidationResult>();
        Validator.TryValidateObject(nesne, new ValidationContext(nesne), sonuclar, true);
        return sonuclar.SelectMany(s => s.MemberNames).ToList();
    }

    // --- Görev 1: kaynak -> "Onay Bekliyor" -> yönetici onayı -> kullanıcıda görünürlük ---

    [Fact]
    public async Task KaynakAkisi_UctanUca_Calisir()
    {
        var db = Db();
        var yonetici = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));
        var kullanici = FirsatApi(db, Kimlik());
        var servis = new KaynakImportServisi(db, new SahteHttpFactory());

        // Kaynaktan aday geldi, "Onay Bekliyor" olarak kaydedildi.
        var (eklenen, tekrar) = await servis.KaydetAsync([GecerliFirsat()]);
        Assert.Equal((1, 0), (eklenen, tekrar));
        var id = db.Firsatlar.Single().Id;
        Assert.Equal(OnayDurumlari.OnayBekliyor, db.Firsatlar.Single().OnayDurumu);

        // Aynı kaynak bağlantısı tekrar çekilse tekilleştirilir, ikinci kayıt açılmaz.
        var (eklenen2, tekrar2) = await servis.KaydetAsync([GecerliFirsat()]);
        Assert.Equal((0, 1), (eklenen2, tekrar2));
        Assert.Single(db.Firsatlar);

        // Kullanıcı onaylanmamış kaydı listede ve detayda göremez; yönetici görür.
        Assert.IsType<NotFoundObjectResult>(await kullanici.Detay(id));
        Assert.DoesNotContain(await ListeGetir(kullanici), f => f.Id == id);
        Assert.IsType<OkObjectResult>(await yonetici.Detay(id));

        // Yönetici onaylar; kullanıcı artık görür.
        Assert.IsType<OkObjectResult>(
            await yonetici.Onayla(id, new OnayIstegi { OnayDurumu = OnayDurumlari.Onayli }));
        Assert.IsType<OkObjectResult>(await kullanici.Detay(id));
        Assert.Contains(await ListeGetir(kullanici), f => f.Id == id);
    }

    private static async Task<List<FirsatDto>> ListeGetir(FirsatlarController api) =>
        (List<FirsatDto>)((ObjectResult)await api.Listele()).Value!;

    private sealed class SahteHttpFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new();
    }

    // --- Görev 2: CRUD, PATCH onay ve rol kontrolleri ---

    [Fact]
    public async Task Ekle_GecerliIcerik_201Doner_VeKaydedilir()
    {
        var db = Db();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));

        var sonuc = Assert.IsAssignableFrom<ObjectResult>(await api.Ekle(GecerliFirsat()));

        Assert.Equal(201, sonuc.StatusCode);
        Assert.Single(db.Firsatlar);
    }

    [Fact]
    public async Task Ekle_GecersizKategori_400Doner_VeKaydetmez()
    {
        var db = Db();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));
        var istek = GecerliFirsat();
        istek.FirsatTuru = "OlmayanKategori";

        var sonuc = Assert.IsAssignableFrom<ObjectResult>(await api.Ekle(istek));
        Assert.IsType<ValidationProblemDetails>(sonuc.Value);
        Assert.Empty(db.Firsatlar);
    }

    [Fact]
    public async Task Guncelle_BasligiDegistirir_VeSonKontrolTarihiniYeniler()
    {
        var db = Db();
        var mevcut = GecerliFirsat();
        mevcut.SonKontrolTarihi = DateTime.UtcNow.AddDays(-10);
        db.Firsatlar.Add(mevcut);
        await db.SaveChangesAsync();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));
        var istek = GecerliFirsat();
        istek.Baslik = "Güncel Başlık";

        Assert.IsType<OkObjectResult>(await api.Guncelle(mevcut.Id, istek));

        Assert.Equal("Güncel Başlık", db.Firsatlar.Single().Baslik);
        Assert.True(db.Firsatlar.Single().SonKontrolTarihi > DateTime.UtcNow.AddDays(-1));
    }

    [Theory]
    [InlineData("guncelle")]
    [InlineData("sil")]
    public async Task GuncelleSil_Yoksa_404Doner(string islem)
    {
        var db = Db();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));

        var sonuc = islem == "guncelle"
            ? await api.Guncelle(999, GecerliFirsat())
            : await api.Sil(999);

        Assert.IsType<NotFoundObjectResult>(sonuc);
    }

    [Fact]
    public async Task Sil_VarOlanKaydiSiler_204Doner()
    {
        var db = Db();
        db.Firsatlar.Add(GecerliFirsat());
        await db.SaveChangesAsync();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));

        Assert.IsType<NoContentResult>(await api.Sil(db.Firsatlar.Single().Id));
        Assert.Empty(db.Firsatlar);
    }

    [Fact]
    public async Task Onayla_GecersizDurum_400Doner_VeDegistirmez()
    {
        var db = Db();
        var bekleyen = GecerliFirsat();
        bekleyen.OnayDurumu = OnayDurumlari.OnayBekliyor;
        db.Firsatlar.Add(bekleyen);
        await db.SaveChangesAsync();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));

        var sonuc = Assert.IsAssignableFrom<ObjectResult>(
            await api.Onayla(bekleyen.Id, new OnayIstegi { OnayDurumu = "Bozuk" }));
        Assert.IsType<ValidationProblemDetails>(sonuc.Value);
        Assert.Equal(OnayDurumlari.OnayBekliyor, db.Firsatlar.Single().OnayDurumu);
    }

    [Theory]
    [InlineData("Ekle")]
    [InlineData("Guncelle")]
    [InlineData("Sil")]
    [InlineData("Onayla")]
    public void MutasyonUclari_YoneticiRoluIster(string metotAdi)
    {
        var attr = typeof(FirsatlarController).GetMethod(metotAdi)!
            .GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(attr);
        Assert.Contains(Roller.Yonetici, attr.Roles!.Split(','));
    }

    [Theory]
    [InlineData("Listele")]
    [InlineData("Detay")]
    [InlineData("Ara")]
    public void OkumaUclari_GirisIster_RolKisitlamasiYok(string metotAdi)
    {
        var attr = typeof(FirsatlarController).GetMethod(metotAdi)!
            .GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(attr);
        Assert.True(string.IsNullOrWhiteSpace(attr.Roles));
    }

    [Fact]
    public void KaynakCekVeProfilUclari_YetkiKontroluVar()
    {
        var cekAttr = typeof(KaynaklarController).GetMethod("Cek")!
            .GetCustomAttribute<AuthorizeAttribute>();
        Assert.Contains(Roller.Yonetici, cekAttr!.Roles!.Split(','));

        Assert.NotNull(typeof(ProfilController)
            .GetCustomAttribute<AuthorizeAttribute>());
    }

    [Fact]
    public void Dogrulama_GecersizUrl_AralikDisiNot_BosOnayDurumu_HataVerir()
    {
        var firsat = GecerliFirsat();
        firsat.KaynakBaglantisi = "adres-degil";
        Assert.Contains(nameof(Firsat.KaynakBaglantisi), Dogrula(firsat));

        Assert.Contains(nameof(ProfilIstegi.GenelNotOrtalamasi),
            Dogrula(GecerliProfil(4.50m)));

        Assert.Contains(nameof(OnayIstegi.OnayDurumu), Dogrula(new OnayIstegi()));
    }

    [Fact]
    public void SonKontrolTarihi_SadeceYoneticiyeGosterilir()
    {
        var firsat = GecerliFirsat();
        firsat.SonKontrolTarihi = DateTime.UtcNow;

        Assert.Null(FirsatDto.Olustur(firsat, null).SonKontrolTarihi);
        Assert.NotNull(FirsatDto.Olustur(firsat, null, true).SonKontrolTarihi);
    }

    // --- Görev 3: profil kaydetme ve uygunluk, farklı örneklerle ---

    [Fact]
    public async Task ProfilKaydetme_YeniKayitSonraGuncelleme_AyniSatir()
    {
        var db = Db();
        var api = ProfilApi(db, Kimlik());

        var ilk = Assert.IsType<OkObjectResult>(await api.Guncelle(GecerliProfil()));
        Assert.True(((ProfilDto)ilk.Value!).ProfilVar);

        var ikinciIstek = GecerliProfil(2.75m);
        ikinciIstek.Sehir = "İzmir";
        await api.Guncelle(ikinciIstek);

        Assert.Single(db.KullaniciProfilleri);
        var getir = Assert.IsType<OkObjectResult>(await api.Getir());
        var dto = (ProfilDto)getir.Value!;
        Assert.Equal("İzmir", dto.Sehir);
        Assert.Equal(2.75m, dto.GenelNotOrtalamasi);
    }

    [Fact]
    public async Task ProfilYokken_GetirProfilYokDoner()
    {
        var api = ProfilApi(Db(), Kimlik());

        var sonuc = Assert.IsType<OkObjectResult>(await api.Getir());

        Assert.False(((ProfilDto)sonuc.Value!).ProfilVar);
    }

    [Fact]
    public void Uygunluk_TamUyumluProfil_UygunDoner()
    {
        var sonuc = UygunlukKurallari.Degerlendir(GecerliFirsat(), Profil());

        Assert.Equal("Uygun", sonuc.Durum);
    }

    [Theory]
    [InlineData("bolum", "Elektrik Mühendisliği", "2. Sınıf", 3.20, "B2")]
    [InlineData("sinif", "Bilgisayar Mühendisliği", "4. Sınıf", 3.20, "B2")]
    [InlineData("not", "Bilgisayar Mühendisliği", "2. Sınıf", 2.00, "B2")]
    [InlineData("dil", "Bilgisayar Mühendisliği", "2. Sınıf", 3.20, "A2")]
    public void Uygunluk_SartKarsilanmazsa_SartKarsilanmiyorDoner(
        string ad, string bolum, string sinif, double not, string dil)
    {
        var sonuc = UygunlukKurallari.Degerlendir(
            GecerliFirsat(), Profil(bolum, sinif, (decimal)not, dil));

        Assert.Equal("SartKarsilanmiyor", sonuc.Durum);
        Assert.False(string.IsNullOrWhiteSpace(sonuc.Neden), ad);
    }

    [Fact]
    public void Uygunluk_ProfilYoksaVeyaEksikse_BilgiEksikDoner()
    {
        Assert.Equal("BilgiEksik",
            UygunlukKurallari.Degerlendir(GecerliFirsat(), null).Durum);

        var kismi = UygunlukKurallari.Degerlendir(
            GecerliFirsat(), Profil(not: null, dil: null));
        Assert.Equal("BilgiEksik", kismi.Durum);
        Assert.Contains(kismi.ProfilUyarilari,
            u => u.Contains("not ortalaması bilgisi eksik"));
    }

    [Fact]
    public void Uygunluk_IlandaSartYoksa_BilgiEksikVeIlanUyarisiDoner()
    {
        var sartsiz = GecerliFirsat();
        sartsiz.GerekliBolum = null;
        sartsiz.GerekliSinif = null;
        sartsiz.MinNotOrtalamasi = null;
        sartsiz.GerekliDilSeviyesi = null;

        var sonuc = UygunlukKurallari.Degerlendir(sartsiz, Profil());

        Assert.Equal("BilgiEksik", sonuc.Durum);
        Assert.Equal(4, sonuc.IlanUyarilari.Count);
    }
}
