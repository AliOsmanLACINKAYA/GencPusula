using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Security.Claims;
using GencPusula.Web.Controllers.Api;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using GencPusula.Web.Services.Kaynaklar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

namespace GencPusula.Web.Tests;

public class ApiVeUygunlukTestleri
{
    private static ApplicationDbContext Db() => TestYardimcilari.BellekDb(kategoriEkle: true);

    private static ClaimsPrincipal Kimlik(string id = "user-1", string rol = Roller.Kullanici) =>
        TestYardimcilari.Kimlik(id, rol);

    private static FirsatlarController FirsatApi(ApplicationDbContext db, ClaimsPrincipal kimlik)
    {
        var api = new FirsatlarController(db);
        TestYardimcilari.ControllerKur(api, new DefaultHttpContext { User = kimlik });
        return api;
    }

    private static ProfilController ProfilApi(ApplicationDbContext db, ClaimsPrincipal kimlik)
    {
        var api = new ProfilController(db);
        TestYardimcilari.ControllerKur(api, new DefaultHttpContext { User = kimlik });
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

    private static FirsatIstegi GecerliIstek(string? tarih = null) => new()
    {
        FirsatTuru = "Staj",
        Baslik = "Yazılım Stajı",
        Aciklama = "Yazılım stajı ilanı",
        SonBasvuruTarihi = tarih ?? DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd"),
        Sehir = "İstanbul",
        KaynakBaglantisi = "https://ornek.com/ilan/1",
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


    [Fact]
    public async Task KaynakAkisi_UctanUca_Calisir()
    {
        var db = Db();
        var yonetici = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));
        var kullanici = FirsatApi(db, Kimlik());
        var servis = new KaynakImportServisi(db, new SahteHttpFactory());

        var (eklenen, tekrar) = await servis.KaydetAsync([GecerliFirsat()]);
        Assert.Equal((1, 0), (eklenen, tekrar));
        var id = db.Firsatlar.Single().Id;
        Assert.Equal(OnayDurumlari.OnayBekliyor, db.Firsatlar.Single().OnayDurumu);

        var (eklenen2, tekrar2) = await servis.KaydetAsync([GecerliFirsat()]);
        Assert.Equal((0, 1), (eklenen2, tekrar2));
        Assert.Single(db.Firsatlar);

        Assert.IsType<NotFoundObjectResult>(await kullanici.Detay(id));
        Assert.DoesNotContain(await ListeGetir(kullanici), f => f.Id == id);
        Assert.IsType<OkObjectResult>(await yonetici.Detay(id));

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


    [Fact]
    public async Task Ekle_GecerliIcerik_201Doner_VeKaydedilir()
    {
        var db = Db();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));

        var sonuc = Assert.IsAssignableFrom<ObjectResult>(await api.Ekle(GecerliIstek()));

        Assert.Equal(201, sonuc.StatusCode);
        Assert.Single(db.Firsatlar);
    }

    [Theory]
    [InlineData("dd.MM.yyyy")]
    [InlineData("yyyy-MM-dd")]
    public async Task Ekle_FarkliTarihBicimlerini_KabulEder(string bicim)
    {
        var db = Db();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));
        var hedef = DateTime.Today.AddDays(10);

        var sonuc = Assert.IsAssignableFrom<ObjectResult>(
            await api.Ekle(GecerliIstek(hedef.ToString(bicim))));

        Assert.Equal(201, sonuc.StatusCode);
        Assert.Equal(hedef, db.Firsatlar.Single().SonBasvuruTarihi.Date);
    }

    [Fact]
    public async Task Ekle_TurkceKategoriAdini_NormalizeEder()
    {
        var db = Db();
        db.Kategoriler.Add(new Kategori { Ad = "Yarisma" });
        await db.SaveChangesAsync();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));
        var istek = GecerliIstek();
        istek.FirsatTuru = "Yarışma";

        var sonuc = Assert.IsAssignableFrom<ObjectResult>(await api.Ekle(istek));

        Assert.Equal(201, sonuc.StatusCode);
        Assert.Equal("Yarisma", db.Firsatlar.Single().FirsatTuru);
    }

    [Fact]
    public async Task Ekle_GecersizKategori_400Doner_VeKaydetmez()
    {
        var db = Db();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));
        var istek = GecerliIstek();
        istek.FirsatTuru = "OlmayanKategori";

        var sonuc = Assert.IsAssignableFrom<ObjectResult>(await api.Ekle(istek));
        Assert.IsType<ValidationProblemDetails>(sonuc.Value);
        Assert.Empty(db.Firsatlar);
    }

    [Theory]
    [InlineData("31.12.2020")]
    [InlineData("gecersiz")]
    public async Task Ekle_GecersizTarih_400Doner_VeKaydetmez(string tarih)
    {
        var db = Db();
        var api = FirsatApi(db, Kimlik("admin-1", Roller.Yonetici));

        var sonuc = Assert.IsAssignableFrom<ObjectResult>(await api.Ekle(GecerliIstek(tarih)));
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
        var istek = GecerliIstek();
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
            ? await api.Guncelle(999, GecerliIstek())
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
    public async Task ProfilKaydetme_AdVeSoyadAyriKabulEdilir()
    {
        var db = Db();
        var api = ProfilApi(db, Kimlik());
        var istek = GecerliProfil();
        istek.Ad = "Ayşe";
        istek.Soyad = "Yılmaz";
        istek.AdSoyad = null;

        var sonuc = Assert.IsType<OkObjectResult>(await api.Guncelle(istek));
        var dto = Assert.IsType<ProfilDto>(sonuc.Value);

        Assert.Equal("Ayşe", dto.Ad);
        Assert.Equal("Yılmaz", dto.Soyad);
        Assert.Equal("Ayşe Yılmaz", dto.AdSoyad);
        Assert.Equal("Ayşe", db.KullaniciProfilleri.Single().Ad);
        Assert.Equal("Yılmaz", db.KullaniciProfilleri.Single().Soyad);
    }

    [Fact]
    public async Task ProfilFotografi_YuklenirVeDoner()
    {
        var db = Db();
        var api = ProfilApi(db, Kimlik());
        await api.Guncelle(GecerliProfil());
        var kok = new GeciciWebKoku();
        var bytes = new byte[] { 0xFF, 0xD8, 0xFF, 0xD9 };
        var dosya = new FormFile(new MemoryStream(bytes), 0, bytes.Length, "dosya", "foto.jpg");

        try
        {
            var sonuc = Assert.IsType<OkObjectResult>(await api.FotografiYukle(dosya, kok));
            var dto = Assert.IsType<ProfilDto>(sonuc.Value);
            Assert.NotNull(dto.ProfilFotografiYolu);
            Assert.StartsWith("/uploads/profiller/", dto.ProfilFotografiYolu);
            Assert.True(File.Exists(Path.Combine(kok.WebRootPath, dto.ProfilFotografiYolu!.TrimStart('/'))));
        }
        finally
        {
            if (Directory.Exists(kok.WebRootPath))
                Directory.Delete(kok.WebRootPath, true);
        }
    }

    private sealed class GeciciWebKoku : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } =
            Path.Combine(Path.GetTempPath(), $"gp-test-{Guid.NewGuid():N}");
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ApplicationName { get; set; } = "Test";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public string EnvironmentName { get; set; } = "Test";
    }

    [Fact]
    public async Task ProfilYokken_GetirProfilYokDoner()
    {
        var api = ProfilApi(Db(), Kimlik());

        var sonuc = Assert.IsType<OkObjectResult>(await api.Getir());

        Assert.False(((ProfilDto)sonuc.Value!).ProfilVar);
    }

    [Fact]
    public void ProfilSecenekleri_BolumVeSehirListeleriniDoner()
    {
        var api = ProfilApi(Db(), Kimlik());

        var sonuc = Assert.IsType<OkObjectResult>(api.Secenekler());
        var deger = sonuc.Value!;
        var bolumler = (List<string>)deger.GetType().GetProperty("bolumler")!.GetValue(deger)!;
        var sehirler = (List<string>)deger.GetType().GetProperty("sehirler")!.GetValue(deger)!;
        var siniflar = (List<string>)deger.GetType().GetProperty("siniflar")!.GetValue(deger)!;

        Assert.Contains("Bilgisayar Mühendisliği", bolumler);
        Assert.Contains("Ankara", sehirler);
        Assert.Contains("3. Sınıf", siniflar);
    }

    [Fact]
    public void Uygunluk_TamUyumluProfil_UygunDoner()
    {
        var sonuc = UygunlukKurallari.Degerlendir(GecerliFirsat(), Profil());

        Assert.Equal("Uygun", sonuc.Durum);
        Assert.Empty(sonuc.Karsilanmayanlar);
        Assert.Equal(4, sonuc.Karsilananlar.Count);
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
        Assert.Contains(ad, sonuc.Karsilanmayanlar);
        Assert.DoesNotContain(ad, sonuc.Karsilananlar);
    }

    [Fact]
    public void Uygunluk_SinifVeDilEsnekEslesir()
    {
        var firsat = GecerliFirsat();
        firsat.GerekliSinif = "Lisans";
        firsat.GerekliDilSeviyesi = "B2";

        var uygun = UygunlukKurallari.Degerlendir(
            firsat, Profil(sinif: "3. Sınıf", dil: "İngilizce B2"));
        Assert.Equal("Uygun", uygun.Durum);

        firsat.GerekliSinif = "Önlisans";
        var uygunDegil = UygunlukKurallari.Degerlendir(
            firsat, Profil(sinif: "4. Sınıf", dil: "B2"));
        Assert.Equal("SartKarsilanmiyor", uygunDegil.Durum);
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
    public void Uygunluk_IlandaSartYoksa_UygunVeIlanUyarisiDoner()
    {
        var sartsiz = GecerliFirsat();
        sartsiz.GerekliBolum = null;
        sartsiz.GerekliSinif = null;
        sartsiz.MinNotOrtalamasi = null;
        sartsiz.GerekliDilSeviyesi = null;

        var sonuc = UygunlukKurallari.Degerlendir(sartsiz, Profil());

        Assert.Equal("Uygun", sonuc.Durum);
        Assert.Equal(4, sonuc.IlanUyarilari.Count);
    }
}
