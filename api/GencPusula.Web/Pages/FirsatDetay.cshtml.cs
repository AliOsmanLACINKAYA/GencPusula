using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Pages
{
    public class FirsatDetayModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public FirsatDetayModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public Firsat? SeciliFirsat { get; set; }
        public UygunlukSonucu? UygunlukSonucu { get; set; }
        public List<KontrolListesiMaddesi> KontrolMaddeleri { get; set; } = new();
        public HashSet<int> TamamlananMaddeIdleri { get; set; } = new();
        public bool ProfilKayitliMi { get; set; }
        public bool KayitliMi { get; set; }
        public string? MevcutBasvuruDurumu { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            SeciliFirsat = await _db.Firsatlar
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);

            var yoneticiMi = User.IsInRole(Roller.Yonetici);

            if (SeciliFirsat == null || (!yoneticiMi && SeciliFirsat.OnayDurumu != OnayDurumlari.Onayli))
            {
                return RedirectToPage("/Firsatlar");
            }

            KontrolMaddeleri = await _db.KontrolListesiMaddeleri
                .AsNoTracking()
                .Where(k => k.FirsatId == id)
                .OrderBy(k => k.SiraNo)
                .ToListAsync();

            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            KullaniciProfili? profil = null;

            if (!string.IsNullOrEmpty(kullaniciId))
            {
                profil = await _db.KullaniciProfilleri
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId);

                if (profil != null)
                {
                    var mevcutKayit = await _db.BasvuruKayitlari
                        .AsNoTracking()
                        .FirstOrDefaultAsync(b => b.KullaniciProfiliId == profil.Id && b.FirsatId == id);

                    KayitliMi = mevcutKayit != null;
                    MevcutBasvuruDurumu = mevcutKayit?.BasvuruDurumu;
                }

                if (KontrolMaddeleri.Count > 0)
                {
                    var maddeIdleri = KontrolMaddeleri.Select(m => m.Id).ToList();
                    var tamamlananlar = await _db.KullaniciKontrolMaddeleri
                        .AsNoTracking()
                        .Where(k => k.KullaniciId == kullaniciId && k.TamamlandiMi && maddeIdleri.Contains(k.KontrolListesiMaddesiId))
                        .Select(k => k.KontrolListesiMaddesiId)
                        .ToListAsync();

                    TamamlananMaddeIdleri = tamamlananlar.ToHashSet();
                }
            }

            ProfilKayitliMi = profil != null;
            UygunlukSonucu = UygunlukKurallari.Degerlendir(SeciliFirsat, profil);

            return Page();
        }

        public async Task<IActionResult> OnPostKayitDegistirAsync(int id)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(kullaniciId))
            {
                return Challenge();
            }

            var yoneticiMi = User.IsInRole(Roller.Yonetici);
            var firsat = await _db.Firsatlar
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);

            if (firsat == null || (!yoneticiMi && firsat.OnayDurumu != OnayDurumlari.Onayli))
            {
                return RedirectToPage("/Firsatlar");
            }

            var profilId = await _db.KullaniciProfilleri
                .Where(p => p.KullaniciId == kullaniciId)
                .Select(p => (int?)p.Id)
                .FirstOrDefaultAsync();

            if (profilId == null)
            {
                TempData["UyariMesaji"] = "Fırsat kaydedebilmek için önce profil bilgilerinizi oluşturmalısınız.";
                return RedirectToPage(new { id });
            }

            var mevcutKayit = await _db.BasvuruKayitlari
                .FirstOrDefaultAsync(b => b.KullaniciProfiliId == profilId.Value && b.FirsatId == id);

            if (mevcutKayit != null)
            {
                _db.BasvuruKayitlari.Remove(mevcutKayit);
                await _db.SaveChangesAsync();
                TempData["BilgiMesaji"] = "Fırsat kayıtlı listenizden çıkarıldı.";
            }
            else
            {
                var yeniKayit = new BasvuruKaydi
                {
                    KullaniciProfiliId = profilId.Value,
                    FirsatId = id,
                    BasvuruDurumu = BasvuruDurumlari.Ilgileniyorum
                };

                _db.BasvuruKayitlari.Add(yeniKayit);
                await _db.SaveChangesAsync();
                TempData["BasariMesaji"] = "Fırsat kayıtlı listenize eklendi.";
            }

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostDurumGuncelleAsync(int id, string basvuruDurumu)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(kullaniciId))
            {
                return Challenge();
            }

            if (!BasvuruDurumlari.GecerliMi(basvuruDurumu))
            {
                TempData["UyariMesaji"] = "Geçersiz bir başvuru durumu seçildi.";
                return RedirectToPage(new { id });
            }

            var profilId = await _db.KullaniciProfilleri
                .Where(p => p.KullaniciId == kullaniciId)
                .Select(p => (int?)p.Id)
                .FirstOrDefaultAsync();

            if (profilId == null)
            {
                TempData["UyariMesaji"] = "Önce profil bilgilerinizi oluşturmalısınız.";
                return RedirectToPage(new { id });
            }

            var kayit = await _db.BasvuruKayitlari
                .FirstOrDefaultAsync(b => b.KullaniciProfiliId == profilId.Value && b.FirsatId == id);

            if (kayit == null)
            {
                TempData["UyariMesaji"] = "Durum güncelleyebilmek için önce fırsatı kaydetmelisiniz.";
                return RedirectToPage(new { id });
            }

            kayit.BasvuruDurumu = basvuruDurumu;
            await _db.SaveChangesAsync();
            TempData["BasariMesaji"] = $"Başvuru durumu \"{basvuruDurumu}\" olarak güncellendi.";

            return RedirectToPage(new { id });
        }
    }
}