using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Data.Seed;
using GencPusula.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Tests;

public class SeedVeriKontrolTests
{
    private static ApplicationDbContext BellekDb()
    {
        var secenekler = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(secenekler);
    }

    [Fact]
    public async Task FirsatSeeder_TumKayitlarGecerliKategoriUrlVeTarihTasir()
    {
        using var db = BellekDb();
        await KategoriSeeder.CalistirAsync(db);
        await FirsatSeeder.CalistirAsync(db);

        var kategoriler = await db.Kategoriler.Select(k => k.Ad).ToHashSetAsync();
        var firsatlar = await db.Firsatlar.ToListAsync();

        Assert.Equal(16, firsatlar.Count);

        var urller = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var firsat in firsatlar)
        {
            Assert.Contains(firsat.FirsatTuru, kategoriler);
            Assert.True(firsat.SonBasvuruTarihi.Date >= DateTime.UtcNow.Date, $"Geçmiş tarihli kayıt: {firsat.Baslik}");
            Assert.NotNull(firsat.SonKontrolTarihi);

            Assert.True(
                Uri.TryCreate(firsat.KaynakBaglantisi, UriKind.Absolute, out var uri)
                && uri.Scheme == Uri.UriSchemeHttps,
                $"Geçersiz HTTPS bağlantı: {firsat.Baslik} -> {firsat.KaynakBaglantisi}");

            Assert.True(urller.Add(firsat.KaynakBaglantisi), $"Mükerrer URL: {firsat.KaynakBaglantisi}");

            var dogrulamaSonuclari = new List<ValidationResult>();
            var gecerliMi = Validator.TryValidateObject(
                firsat, new ValidationContext(firsat), dogrulamaSonuclari, validateAllProperties: true);
            Assert.True(gecerliMi, $"{firsat.Baslik} doğrulama hatası: {string.Join(", ", dogrulamaSonuclari.Select(s => s.ErrorMessage))}");
        }
    }

    [Fact]
    public async Task FirsatSeeder_IkinciCalistirmada_MukerrerKayitOlusturmaz()
    {
        using var db = BellekDb();
        await KategoriSeeder.CalistirAsync(db);
        await FirsatSeeder.CalistirAsync(db);
        await FirsatSeeder.CalistirAsync(db);

        Assert.Equal(16, await db.Firsatlar.CountAsync());
    }

    [Fact]
    public async Task KontrolListesiSeeder_TumOrnekFirsatlarIcinMaddeUretir()
    {
        using var db = BellekDb();
        await KategoriSeeder.CalistirAsync(db);
        await FirsatSeeder.CalistirAsync(db);
        await KontrolListesiSeeder.CalistirAsync(db);

        var firsatIdleri = await db.Firsatlar.Select(f => f.Id).ToListAsync();
        foreach (var id in firsatIdleri)
        {
            Assert.True(
                await db.KontrolListesiMaddeleri.AnyAsync(k => k.FirsatId == id),
                $"Kontrol listesi eksik fırsat ID: {id}");
        }
    }
}