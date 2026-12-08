using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Data.Seed
{
    public static class KontrolListesiSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext db)
        {
            var mevcutFirsatIdleri = await db.KontrolListesiMaddeleri
                .AsNoTracking()
                .Select(k => k.FirsatId)
                .Distinct()
                .ToListAsync();

            var eksikFirsatlar = await db.Firsatlar
                .AsNoTracking()
                .Where(f => !mevcutFirsatIdleri.Contains(f.Id))
                .ToListAsync();

            if (eksikFirsatlar.Count == 0)
            {
                return;
            }

            var eklenecekMaddeler = new List<KontrolListesiMaddesi>();
            foreach (var firsat in eksikFirsatlar)
            {
                eklenecekMaddeler.AddRange(KontrolListesiKurallari.SabitMaddeleriOlustur(firsat));
            }

            db.KontrolListesiMaddeleri.AddRange(eklenecekMaddeler);
            await db.SaveChangesAsync();
        }
    }
}