using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Pages.Yonetim
{
    [Authorize(Roles = Roller.Yonetici)]
    public class FirsatlarModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public FirsatlarModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<Firsat> Firsatlar { get; set; } = new();

        public int ToplamSayi { get; set; }
        public int OnayBekleyenSayisi { get; set; }
        public int OnayliSayisi { get; set; }
        public int ReddedilenSayisi { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SeciliOnayDurumu { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? AramaMetni { get; set; }

        public async Task OnGetAsync()
        {
            var sayilar = await _db.Firsatlar
                .AsNoTracking()
                .GroupBy(f => f.OnayDurumu)
                .Select(g => new { Durum = g.Key, Sayi = g.Count() })
                .ToDictionaryAsync(x => x.Durum, x => x.Sayi);

            ToplamSayi = sayilar.Values.Sum();
            OnayBekleyenSayisi = sayilar.GetValueOrDefault(OnayDurumlari.OnayBekliyor);
            OnayliSayisi = sayilar.GetValueOrDefault(OnayDurumlari.Onayli);
            ReddedilenSayisi = sayilar.GetValueOrDefault(OnayDurumlari.Reddedildi);

            var sorgu = _db.Firsatlar.AsNoTracking().AsQueryable()
                .OnayDurumunaGore(true, SeciliOnayDurumu);

            if (!string.IsNullOrWhiteSpace(AramaMetni))
                sorgu = sorgu.AramaIceren(AramaMetni);

            Firsatlar = await sorgu
                .AktifOnceSirala()
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostOnayAsync(int id, string durum, string? aramaMetni, string? seciliOnayDurumu)
        {
            if (OnayDurumlari.GecerliMi(durum))
            {
                var firsat = await _db.Firsatlar.FindAsync(id);
                if (firsat != null)
                {
                    firsat.OnayDurumu = durum;
                    await _db.SaveChangesAsync();
                    TempData["BasariMesaji"] = $"\"{firsat.Baslik}\" ilanının onay durumu \"{durum}\" olarak güncellendi.";
                }
            }

            return RedirectToPage("/Yonetim/Firsatlar", new
            {
                AramaMetni = aramaMetni,
                SeciliOnayDurumu = seciliOnayDurumu
            });
        }

        public async Task<IActionResult> OnPostSilAsync(int id)
        {
            var firsat = await _db.Firsatlar.FindAsync(id);
            if (firsat != null)
            {
                _db.Firsatlar.Remove(firsat);
                await _db.SaveChangesAsync();
                TempData["BasariMesaji"] = "Fırsat ilanı başarıyla silindi.";
            }

            return RedirectToPage();
        }
    }
}
