using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Pages
{
    [Authorize]
    public class KontrolListesiModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public KontrolListesiModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public Firsat? SeciliFirsat { get; set; }
        public List<KontrolListesiMaddesi> KontrolMaddeleri { get; set; } = new();
        public Dictionary<int, KullaniciKontrolMaddesi> IlerlemeDurumlari { get; set; } = new();
        public int ToplamAdim { get; set; }
        public int TamamlananAdim { get; set; }
        public int IlerlemeYuzdesi { get; set; }

        public async Task<IActionResult> OnGetAsync(int firsatId)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(kullaniciId))
            {
                return Challenge();
            }

            SeciliFirsat = await _db.Firsatlar
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == firsatId);

            if (SeciliFirsat == null)
            {
                return RedirectToPage("/Firsatlar");
            }

            KontrolMaddeleri = await _db.KontrolListesiMaddeleri
                .AsNoTracking()
                .Where(k => k.FirsatId == firsatId)
                .OrderBy(k => k.SiraNo)
                .ToListAsync();

            if (KontrolMaddeleri.Count == 0)
            {
                var yeniMaddeler = KontrolListesiKurallari.SabitMaddeleriOlustur(SeciliFirsat);
                _db.KontrolListesiMaddeleri.AddRange(yeniMaddeler);
                await _db.SaveChangesAsync();

                KontrolMaddeleri = await _db.KontrolListesiMaddeleri
                    .AsNoTracking()
                    .Where(k => k.FirsatId == firsatId)
                    .OrderBy(k => k.SiraNo)
                    .ToListAsync();
            }

            var maddeIdleri = KontrolMaddeleri.Select(m => m.Id).ToList();

            if (maddeIdleri.Count > 0)
            {
                var ilerlemeler = await _db.KullaniciKontrolMaddeleri
                    .AsNoTracking()
                    .Where(k => k.KullaniciId == kullaniciId && maddeIdleri.Contains(k.KontrolListesiMaddesiId))
                    .ToListAsync();

                IlerlemeDurumlari = ilerlemeler.ToDictionary(k => k.KontrolListesiMaddesiId);
            }

            ToplamAdim = KontrolMaddeleri.Count;
            TamamlananAdim = KontrolMaddeleri.Count(m =>
                IlerlemeDurumlari.TryGetValue(m.Id, out var durum) && durum.TamamlandiMi);
            IlerlemeYuzdesi = ToplamAdim == 0
                ? 0
                : (int)Math.Round((double)TamamlananAdim * 100 / ToplamAdim);

            return Page();
        }

        public async Task<IActionResult> OnPostAdimDegistirAsync(int firsatId, int maddeId)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(kullaniciId))
            {
                return Challenge();
            }

            var maddeVarMi = await _db.KontrolListesiMaddeleri
                .AsNoTracking()
                .AnyAsync(k => k.Id == maddeId && k.FirsatId == firsatId);

            if (!maddeVarMi)
            {
                return RedirectToPage(new { firsatId });
            }

            var mevcutKayit = await _db.KullaniciKontrolMaddeleri
                .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId && k.KontrolListesiMaddesiId == maddeId);

            if (mevcutKayit == null)
            {
                var yeniKayit = new KullaniciKontrolMaddesi
                {
                    KullaniciId = kullaniciId,
                    KontrolListesiMaddesiId = maddeId,
                    TamamlandiMi = true,
                    TamamlanmaTarihi = DateTime.UtcNow
                };

                _db.KullaniciKontrolMaddeleri.Add(yeniKayit);
                await _db.SaveChangesAsync();
                TempData["BasariMesaji"] = "Adım tamamlandı olarak işaretlendi.";
            }
            else
            {
                mevcutKayit.TamamlandiMi = !mevcutKayit.TamamlandiMi;
                mevcutKayit.TamamlanmaTarihi = mevcutKayit.TamamlandiMi ? DateTime.UtcNow : null;
                await _db.SaveChangesAsync();
                TempData["BilgiMesaji"] = mevcutKayit.TamamlandiMi
                    ? "Adım tamamlandı olarak işaretlendi."
                    : "Adım işareti kaldırıldı.";
            }

            return RedirectToPage(new { firsatId });
        }

        public async Task<IActionResult> OnPostTumunuSifirlaAsync(int firsatId)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(kullaniciId))
            {
                return Challenge();
            }

            var maddeIdleri = await _db.KontrolListesiMaddeleri
                .AsNoTracking()
                .Where(k => k.FirsatId == firsatId)
                .Select(k => k.Id)
                .ToListAsync();

            if (maddeIdleri.Count > 0)
            {
                var kullaniciKayitlari = await _db.KullaniciKontrolMaddeleri
                    .Where(k => k.KullaniciId == kullaniciId && maddeIdleri.Contains(k.KontrolListesiMaddesiId))
                    .ToListAsync();

                if (kullaniciKayitlari.Count > 0)
                {
                    _db.KullaniciKontrolMaddeleri.RemoveRange(kullaniciKayitlari);
                    await _db.SaveChangesAsync();
                    TempData["BilgiMesaji"] = "Bu fırsat için tüm kontrol listesi işaretleri temizlendi.";
                }
            }

            return RedirectToPage(new { firsatId });
        }
    }
}