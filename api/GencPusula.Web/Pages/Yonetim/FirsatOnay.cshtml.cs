using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using Microsoft.AspNetCore.Authorization;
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
            var tumDurumlar = await _db.Firsatlar
                .AsNoTracking()
                .Select(f => f.OnayDurumu)
                .ToListAsync();

            OnayBekleyenSayisi = tumDurumlar.Count(d => d == OnayDurumlari.OnayBekliyor);
            OnayliSayisi = tumDurumlar.Count(d => d == OnayDurumlari.Onayli);
            ReddedilenSayisi = tumDurumlar.Count(d => d == OnayDurumlari.Reddedildi);

            OnayBekleyenler = await _db.Firsatlar
                .AsNoTracking()
                .Where(f => f.OnayDurumu == OnayDurumlari.OnayBekliyor)
                .OrderBy(f => f.SonBasvuruTarihi)
                .ToListAsync();
        }
    }
}