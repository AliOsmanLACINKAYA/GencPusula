using GencPusula.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Data;

public static class KategoriListesi
{
    public static async Task<List<string>> YukleAsync(ApplicationDbContext db)
    {
        var adlar = await db.Kategoriler
            .AsNoTracking()
            .OrderBy(k => k.Ad)
            .Select(k => k.Ad)
            .ToListAsync();

        return adlar
            .GroupBy(KategoriGorselleri.Anahtar)
            .Select(grup => grup.FirstOrDefault(ad => ad == KategoriGorselleri.DbDegeri(ad)) ?? grup.First())
            .ToList();
    }
}
