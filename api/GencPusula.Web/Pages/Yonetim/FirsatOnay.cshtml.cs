using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Pages.Yonetim
{
    [Authorize(Roles = Roller.Yonetici)]
    public class FirsatOnayModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public FirsatOnayModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<Firsat> OnayBekleyenler { get; set; } = new();
        public int OnayBekleyenSayisi { get; set; }
        public int OnayliSayisi { get; set; }
        public int ReddedilenSayisi { get; set; }

        public async Task OnGetAsync()
        {
            var sayilar = await _db.Firsatlar
                .AsNoTracking()
                .GroupBy(f => f.OnayDurumu)
                .Select(g => new { Durum = g.Key, Sayi = g.Count() })
                .ToListAsync();

            int SayiGetir(string durum) =>
                sayilar.FirstOrDefault(x => x.Durum == durum)?.Sayi ?? 0;

            OnayBekleyenSayisi = SayiGetir(OnayDurumlari.OnayBekliyor);
            OnayliSayisi = SayiGetir(OnayDurumlari.Onayli);
            ReddedilenSayisi = SayiGetir(OnayDurumlari.Reddedildi);

            OnayBekleyenler = await _db.Firsatlar
                .AsNoTracking()
                .Where(f => f.OnayDurumu == OnayDurumlari.OnayBekliyor)
                .OrderBy(f => f.SonBasvuruTarihi)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostOnayAsync(int id, string durum)
        {
            if (OnayDurumlari.GecerliMi(durum))
            {
                var firsat = await _db.Firsatlar.FindAsync(id);
                if (firsat != null)
                {
                    firsat.OnayDurumu = durum;
                    await _db.SaveChangesAsync();

                    if (TempData != null)
                    {
                        TempData["BasariMesaji"] = $"\"{firsat.Baslik}\" ilanının onay durumu \"{durum}\" olarak güncellendi.";
                    }
                }
            }

            return RedirectToPage();
        }
    }
}