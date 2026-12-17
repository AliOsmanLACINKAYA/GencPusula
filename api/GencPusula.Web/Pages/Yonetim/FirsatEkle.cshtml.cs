using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GencPusula.Web.Pages.Yonetim
{
    [Authorize(Roles = Roller.Yonetici)]
    public class FirsatEkleModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public FirsatEkleModel(ApplicationDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public Firsat Firsat { get; set; } = new();

        public List<string> Kategoriler { get; private set; } = new();

        public async Task OnGetAsync()
        {
            Kategoriler = await KategoriListesi.YukleAsync(_db);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var tarihAnahtari = $"{nameof(Firsat)}.{nameof(Firsat.SonBasvuruTarihi)}";
            var tarihBosMu = Request.HasFormContentType
                && string.IsNullOrWhiteSpace(Request.Form[tarihAnahtari]);

            if (tarihBosMu)
            {
                ModelState.Remove(tarihAnahtari);
                ModelState.AddModelError(tarihAnahtari, "Son başvuru tarihi zorunludur.");
            }
            else if (Firsat.SonBasvuruTarihi != default
                && Firsat.SonBasvuruTarihi.Date < DateTime.Today
                && !(ModelState[tarihAnahtari]?.Errors.Any(e => e.ErrorMessage.Contains("geçmiş")) ?? false))
            {
                ModelState.AddModelError(tarihAnahtari, "Son başvuru tarihi geçmiş olamaz.");
            }

            if (!ModelState.IsValid)
            {
                Kategoriler = await KategoriListesi.YukleAsync(_db);
                return Page();
            }

            Firsat.SonBasvuruTarihi = DateTime.SpecifyKind(Firsat.SonBasvuruTarihi, DateTimeKind.Utc);
            Firsat.SonKontrolTarihi = DateTime.UtcNow;

            _db.Firsatlar.Add(Firsat);
            await _db.SaveChangesAsync();

            TempData["BasariMesaji"] = "Yeni fırsat ilanı başarıyla eklendi.";
            return RedirectToPage("/Yonetim/Firsatlar");
        }
    }
}