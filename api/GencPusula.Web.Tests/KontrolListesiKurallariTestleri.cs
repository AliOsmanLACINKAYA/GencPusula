using System;
using System.Linq;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Tests;

public class KontrolListesiKurallariTestleri
{
    private static ApplicationDbContext BellekDb() => TestYardimcilari.BellekDb();

    private static Firsat OrnekFirsat(string tur) => new()
    {
        Id = 7,
        FirsatTuru = tur,
        SonBasvuruTarihi = new DateTime(2026, 12, 20)
    };

    [Theory]
    [InlineData("Burs", "Öğrenci belgesi ve güncel transkripti hazırla")]
    [InlineData("Staj", "Özgeçmişini (CV) pozisyona göre güncelle")]
    [InlineData("Yarışma", "Yarışma şartnamesini ve değerlendirme kriterlerini oku")]
    [InlineData("ERASMUS", "Güncel transkript ve öğrenim anlaşması taslağını hazırla")]
    public void Ture_Gore_Maddeler_Olusur(string tur, string beklenenBaslik)
    {
        var maddeler = KontrolListesiKurallari.SabitMaddeleriOlustur(OrnekFirsat(tur));

        Assert.Contains(maddeler, m => m.Baslik == beklenenBaslik);
        Assert.All(maddeler, m => Assert.Equal(7, m.FirsatId));
        Assert.Equal(Enumerable.Range(1, maddeler.Count), maddeler.Select(m => m.SiraNo));
    }

    [Fact]
    public void Bilinmeyen_Turde_Genel_Maddeler_Olusur()
    {
        var maddeler = KontrolListesiKurallari.SabitMaddeleriOlustur(OrnekFirsat("Etkinlik"));

        Assert.Equal(4, maddeler.Count);
        Assert.Contains(maddeler, m => m.Baslik.Contains("başvuru belgelerini"));
    }

    [Fact]
    public void Not_Ve_Dil_Sarti_Varsa_Ek_Maddeler_Eklenir()
    {
        var firsat = OrnekFirsat("Burs");
        firsat.MinNotOrtalamasi = 2.75m;
        firsat.GerekliDilSeviyesi = "B1";

        var maddeler = KontrolListesiKurallari.SabitMaddeleriOlustur(firsat);

        Assert.Equal(7, maddeler.Count);
        Assert.Contains(maddeler, m => m.Baslik.StartsWith("Not ortalaması şartını"));
        Assert.Contains(maddeler, m => m.Baslik == "Yabancı dil belgesini (B1) hazırla");
    }

    [Fact]
    public async Task GetirVeyaOlusturAsync_Maddeleri_UretirVe_TekrarUretmez()
    {
        using var db = BellekDb();
        var firsat = OrnekFirsat("Etkinlik");
        db.Firsatlar.Add(firsat);
        await db.SaveChangesAsync();

        var ilk = await KontrolListesiKurallari.GetirVeyaOlusturAsync(db, firsat);
        var ikinci = await KontrolListesiKurallari.GetirVeyaOlusturAsync(db, firsat);

        Assert.NotEmpty(ilk);
        Assert.Equal(ilk.Select(m => m.Id), ikinci.Select(m => m.Id));
        Assert.Equal(ilk.Count, await db.KontrolListesiMaddeleri.CountAsync());
    }
}
