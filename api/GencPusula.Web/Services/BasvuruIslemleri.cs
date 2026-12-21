using GencPusula.Web.Data;
using GencPusula.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Services;

public enum KayitDegistirmeSonucu
{
    FirsatBulunamadi,
    ProfilYok,
    Eklendi,
    Cikarildi
}

public static class BasvuruIslemleri
{
    public static async Task<KayitDegistirmeSonucu> KayitDurumunuDegistirAsync(
        ApplicationDbContext db, string kullaniciId, int firsatId, bool yoneticiMi)
    {
        var firsat = await db.Firsatlar.AsNoTracking().FirstOrDefaultAsync(f => f.Id == firsatId);
        if (firsat is null || (!yoneticiMi && firsat.OnayDurumu != OnayDurumlari.Onayli))
            return KayitDegistirmeSonucu.FirsatBulunamadi;

        var profilId = await db.ProfilIdGetirAsync(kullaniciId);
        if (profilId is null)
            return KayitDegistirmeSonucu.ProfilYok;

        var mevcutKayit = await db.BasvuruKayitlari
            .FirstOrDefaultAsync(b => b.KullaniciProfiliId == profilId.Value && b.FirsatId == firsatId);

        if (mevcutKayit is not null)
        {
            db.BasvuruKayitlari.Remove(mevcutKayit);
            await db.SaveChangesAsync();
            return KayitDegistirmeSonucu.Cikarildi;
        }

        db.BasvuruKayitlari.Add(new BasvuruKaydi
        {
            KullaniciProfiliId = profilId.Value,
            FirsatId = firsatId,
            BasvuruDurumu = BasvuruDurumlari.Ilgileniyorum
        });
        await db.SaveChangesAsync();
        return KayitDegistirmeSonucu.Eklendi;
    }
}
