using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Pages
{
    public class FirsatlarModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public FirsatlarModel(ApplicationDbContext db) => _db = db;

        public List<Firsat> FirsatListesi { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? AramaMetni { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SeciliKategori { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SeciliSehir { get; set; }

        public bool YoneticiMi { get; set; }
        public List<string> Kategoriler { get; set; } = new();
        public List<string> Sehirler { get; set; } = new();
        public HashSet<int> KayitliFirsatIdleri { get; set; } = new();

        public async Task OnGetAsync()
        {
            Kategoriler = await KategoriListesi.YukleAsync(_db);
            YoneticiMi = User.YoneticiMi();

            var sorgu = _db.Firsatlar.AsNoTracking().AsQueryable()
                .OnayDurumunaGore(YoneticiMi, null);

            var sehirler = await sorgu
                .Where(f => f.Sehir != "")
                .Select(f => f.Sehir)
                .Distinct()
                .ToListAsync();

            Sehirler = sehirler
                .Select(KonumBolgeleri.Normalle)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            if (!string.IsNullOrWhiteSpace(AramaMetni))
                sorgu = sorgu.AramaIceren(AramaMetni);

            if (!string.IsNullOrWhiteSpace(SeciliKategori))
                sorgu = sorgu.Where(f => f.FirsatTuru == SeciliKategori);

            if (!string.IsNullOrWhiteSpace(SeciliSehir))
            {
                SeciliSehir = KonumBolgeleri.Normalle(SeciliSehir);
                sorgu = sorgu.SehirIceren(SeciliSehir);
            }

            FirsatListesi = await sorgu.AktifOnceSirala().ToListAsync();

            var kullaniciId = User.KullaniciId();
            if (kullaniciId.Length == 0 || FirsatListesi.Count == 0) return;

            var profilId = await _db.ProfilIdGetirAsync(kullaniciId);
            if (profilId == null) return;

            var idler = FirsatListesi.Select(f => f.Id).ToList();
            KayitliFirsatIdleri = (await _db.BasvuruKayitlari
                .AsNoTracking()
                .Where(b => b.KullaniciProfiliId == profilId.Value && idler.Contains(b.FirsatId))
                .Select(b => b.FirsatId)
                .ToListAsync()).ToHashSet();
        }

        public async Task<IActionResult> OnPostKayitDegistirAsync(int id)
        {
            var kullaniciId = User.KullaniciId();
            if (kullaniciId.Length == 0) return Challenge();

            switch (await BasvuruIslemleri.KayitDurumunuDegistirAsync(_db, kullaniciId, id, User.YoneticiMi()))
            {
                case KayitDegistirmeSonucu.FirsatBulunamadi:
                    return FiltreliYonlendir();
                case KayitDegistirmeSonucu.ProfilYok:
                    TempData["UyariMesaji"] = "Fırsat kaydedebilmek için önce profil bilgilerinizi oluşturmalısınız.";
                    return FiltreliYonlendir();
                case KayitDegistirmeSonucu.Eklendi:
                    TempData["BasariMesaji"] = "Fırsat kayıtlı listenize eklendi.";
                    break;
                case KayitDegistirmeSonucu.Cikarildi:
                    TempData["BilgiMesaji"] = "Fırsat kayıtlı listenizden çıkarıldı.";
                    break;
            }

            return FiltreliYonlendir();
        }

        private IActionResult FiltreliYonlendir() =>
            RedirectToPage(new { AramaMetni, SeciliKategori, SeciliSehir });
    }
}
