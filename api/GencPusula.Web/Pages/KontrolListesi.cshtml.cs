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
        public int ToplamAdim => KontrolMaddeleri.Count;
        public int TamamlananAdim => IlerlemeDurumlari.Values.Count(k => k.TamamlandiMi);
        public int IlerlemeYuzdesi => ToplamAdim == 0
            ? 0
            : (int)Math.Round((double)TamamlananAdim * 100 / ToplamAdim);

        public async Task<IActionResult> OnGetAsync(int firsatId)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            SeciliFirsat = await _db.Firsatlar
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == firsatId);

            if (SeciliFirsat == null
                || (!User.IsInRole(Roller.Yonetici) && SeciliFirsat.OnayDurumu != OnayDurumlari.Onayli))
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
                try
                {
                    _db.KontrolListesiMaddeleri.AddRange(yeniMaddeler);
                    await _db.SaveChangesAsync();
                    KontrolMaddeleri = yeniMaddeler;
                }
                catch (DbUpdateException)
                {
                    // Eşzamanlı istek maddeleri çoktan oluşturmuş; üretilenleri bırakıp yeniden oku.
                    _db.ChangeTracker.Clear();
                    KontrolMaddeleri = await _db.KontrolListesiMaddeleri
                        .AsNoTracking()
                        .Where(k => k.FirsatId == firsatId)
                        .OrderBy(k => k.SiraNo)
                        .ToListAsync();
                }
            }

            var ilerlemeler = await _db.KullaniciKontrolMaddeleri
                .AsNoTracking()
                .Where(k => k.KullaniciId == kullaniciId
                    && k.KontrolListesiMaddesi!.FirsatId == firsatId)
                .ToListAsync();

            IlerlemeDurumlari = ilerlemeler.ToDictionary(k => k.KontrolListesiMaddesiId);

            return Page();
        }

        public async Task<IActionResult> OnPostAdimDegistirAsync(int firsatId, int maddeId)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var yoneticiMi = User.IsInRole(Roller.Yonetici);
            var maddeVarMi = await _db.KontrolListesiMaddeleri
                .AsNoTracking()
                .AnyAsync(k => k.Id == maddeId && k.FirsatId == firsatId
                    && (yoneticiMi || k.Firsat!.OnayDurumu == OnayDurumlari.Onayli));

            if (!maddeVarMi)
            {
                return RedirectToPage(new { firsatId });
            }

            var kayit = await _db.KullaniciKontrolMaddeleri
                .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId && k.KontrolListesiMaddesiId == maddeId);

            if (kayit == null)
            {
                kayit = new KullaniciKontrolMaddesi
                {
                    KullaniciId = kullaniciId,
                    KontrolListesiMaddesiId = maddeId
                };
                _db.KullaniciKontrolMaddeleri.Add(kayit);
            }

            kayit.TamamlandiMi = !kayit.TamamlandiMi;
            kayit.TamamlanmaTarihi = kayit.TamamlandiMi ? DateTime.UtcNow : null;
            await _db.SaveChangesAsync();

            if (kayit.TamamlandiMi)
                TempData["BasariMesaji"] = "Adım tamamlandı olarak işaretlendi.";
            else
                TempData["BilgiMesaji"] = "Adım işareti kaldırıldı.";

            return RedirectToPage(new { firsatId });
        }

        public async Task<IActionResult> OnPostTumunuSifirlaAsync(int firsatId)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var yoneticiMi = User.IsInRole(Roller.Yonetici);
            var kullaniciKayitlari = await _db.KullaniciKontrolMaddeleri
                .Where(k => k.KullaniciId == kullaniciId
                    && k.KontrolListesiMaddesi!.FirsatId == firsatId
                    && (yoneticiMi || k.KontrolListesiMaddesi.Firsat!.OnayDurumu == OnayDurumlari.Onayli))
                .ToListAsync();

            if (kullaniciKayitlari.Count > 0)
            {
                _db.KullaniciKontrolMaddeleri.RemoveRange(kullaniciKayitlari);
                await _db.SaveChangesAsync();
                TempData["BilgiMesaji"] = "Bu fırsat için tüm kontrol listesi işaretleri temizlendi.";
            }

            return RedirectToPage(new { firsatId });
        }
    }
}