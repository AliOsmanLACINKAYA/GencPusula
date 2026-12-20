using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GencPusula.Web.Pages.Yonetim
{
    [Authorize(Roles = Roller.Yonetici)]
    public class FirsatEkleModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public FirsatEkleModel(ApplicationDbContext db) => _db = db;

        [BindProperty]
        public Firsat Firsat { get; set; } = new();

        public List<string> Kategoriler { get; private set; } = new();

        public async Task OnGetAsync() =>
            Kategoriler = await KategoriListesi.YukleAsync(_db);

        public async Task<IActionResult> OnPostAsync()
        {
            await FirsatKurallari.FormuDogrulaAsync(this, Firsat, _db);

            if (!ModelState.IsValid)
            {
                Kategoriler = await KategoriListesi.YukleAsync(_db);
                return Page();
            }

            var firsat = new Firsat { OnayDurumu = OnayDurumlari.Onayli };
            FirsatKurallari.BilgileriUygula(firsat, Firsat);

            _db.Firsatlar.Add(firsat);
            await _db.SaveChangesAsync();

            TempData["BasariMesaji"] = "Yeni fırsat ilanı başarıyla eklendi.";
            return RedirectToPage("/Yonetim/Firsatlar");
        }
    }
}
