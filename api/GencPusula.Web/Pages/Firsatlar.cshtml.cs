using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Pages
{
    public class FirsatlarModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public FirsatlarModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<Firsat> FirsatListesi { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? AramaMetni { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SeciliKategori { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SeciliOnayDurumu { get; set; }

        public bool YoneticiMi { get; set; }

        public List<string> Kategoriler { get; set; } = new();

        public async Task OnGetAsync()
        {
            Kategoriler = await KategoriListesi.YukleAsync(_db);
            YoneticiMi = User.IsInRole(Roller.Yonetici);

            var sorgu = _db.Firsatlar.AsNoTracking().AsQueryable()
                .OnayDurumunaGore(YoneticiMi, SeciliOnayDurumu);

            if (!string.IsNullOrWhiteSpace(AramaMetni))
            {
                var aranan = ApplicationDbContext.AramaNormalle(AramaMetni);
                sorgu = sorgu.Where(f =>
                    ApplicationDbContext.Translate(f.Baslik, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan) ||
                    ApplicationDbContext.Translate(f.Aciklama, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan) ||
                    ApplicationDbContext.Translate(f.Sehir, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan));
            }

            if (!string.IsNullOrWhiteSpace(SeciliKategori))
            {
                sorgu = sorgu.Where(f => f.FirsatTuru == SeciliKategori);
            }

            FirsatListesi = await sorgu.OrderBy(f => f.SonBasvuruTarihi).ToListAsync();
        }
    }
}