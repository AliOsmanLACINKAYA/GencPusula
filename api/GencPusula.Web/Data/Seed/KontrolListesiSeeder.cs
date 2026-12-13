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
        public static async Task CalistirAsync(ApplicationDbContext db)
        {
            var eksikFirsatlar = await db.Firsatlar
                .AsNoTracking()
                .Where(f => !db.KontrolListesiMaddeleri.Any(k => k.FirsatId == f.Id))
                .ToListAsync();

            var maddeler = eksikFirsatlar
                .SelectMany(KontrolListesiKurallari.SabitMaddeleriOlustur)
                .ToList();

            if (maddeler.Count > 0)
            {
                db.KontrolListesiMaddeleri.AddRange(maddeler);
                await db.SaveChangesAsync();
            }
        }
    }
}
