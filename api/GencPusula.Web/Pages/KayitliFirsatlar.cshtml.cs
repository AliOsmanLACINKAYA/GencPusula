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
    public class KayitliFirsatlarModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public KayitliFirsatlarModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<BasvuruKaydi> KayitliListesi { get; set; } = new();
        public Dictionary<int, UygunlukSonucu> UygunlukSonuclari { get; set; } = new();
        public bool YoneticiMi { get; set; }
        public bool ProfilVarMi { get; set; }

        public int ToplamKayitSayisi { get; set; }
        public int IlgileniyorumSayisi { get; set; }
        public int HazirlaniyorumSayisi { get; set; }
        public int BasvurdumSayisi { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Arama { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? DurumFiltresi { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Siralama { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(kullaniciId))
            {
                return Challenge();
            }

            YoneticiMi = User.IsInRole(Roller.Yonetici);

            var profil = await _db.KullaniciProfilleri
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId);

            ProfilVarMi = profil != null;

            if (profil == null)
            {
                return Page();
            }

            var tumDurumlar = await _db.BasvuruKayitlari
                .AsNoTracking()
                .Where(b => b.KullaniciProfiliId == profil.Id && b.Firsat != null)
                .Select(b => b.BasvuruDurumu)
                .ToListAsync();

            ToplamKayitSayisi = tumDurumlar.Count;
            IlgileniyorumSayisi = tumDurumlar.Count(d => d == BasvuruDurumlari.Ilgileniyorum);
            HazirlaniyorumSayisi = tumDurumlar.Count(d => d == BasvuruDurumlari.Hazirlaniyorum);
            BasvurdumSayisi = tumDurumlar.Count(d => d == BasvuruDurumlari.Basvurdum);

            IQueryable<BasvuruKaydi> sorgu = _db.BasvuruKayitlari
                .AsNoTracking()
                .Include(b => b.Firsat)
                .Where(b => b.KullaniciProfiliId == profil.Id && b.Firsat != null);

            if (BasvuruDurumlari.GecerliMi(DurumFiltresi))
            {
                sorgu = sorgu.Where(b => b.BasvuruDurumu == DurumFiltresi);
            }

            if (!string.IsNullOrWhiteSpace(Arama))
            {
                var aranan = ApplicationDbContext.AramaNormalle(Arama);
                sorgu = sorgu.Where(b =>
                    ApplicationDbContext.Translate(b.Firsat!.Baslik, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan) ||
                    ApplicationDbContext.Translate(b.Firsat!.Sehir, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan));
            }

            if (Siralama == "sonBasvuru")
            {
                sorgu = sorgu.OrderBy(b => b.Firsat!.SonBasvuruTarihi);
            }
            else
            {
                sorgu = sorgu.OrderByDescending(b => b.KayitTarihi);
            }

            KayitliListesi = await sorgu.ToListAsync();

            if (!YoneticiMi && KayitliListesi.Count > 0)
            {
                foreach (var kayit in KayitliListesi)
                {
                    if (kayit.Firsat != null)
                    {
                        UygunlukSonuclari[kayit.FirsatId] = UygunlukKurallari.Degerlendir(kayit.Firsat, profil);
                    }
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDurumGuncelleAsync(int firsatId, string basvuruDurumu, string? kisiselNotlar)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(kullaniciId))
            {
                return Challenge();
            }

            if (!BasvuruDurumlari.GecerliMi(basvuruDurumu))
            {
                TempData["UyariMesaji"] = "Geçersiz bir başvuru durumu seçildi.";
                return RedirectToPage();
            }

            var temizNot = string.IsNullOrWhiteSpace(kisiselNotlar) ? null : kisiselNotlar.Trim();
            if (temizNot != null && temizNot.Length > 1000)
            {
                TempData["UyariMesaji"] = "Kişisel not en fazla 1000 karakter olabilir.";
                return RedirectToPage();
            }

            var profilId = await _db.KullaniciProfilleri
                .Where(p => p.KullaniciId == kullaniciId)
                .Select(p => (int?)p.Id)
                .FirstOrDefaultAsync();

            if (profilId != null)
            {
                var kayit = await _db.BasvuruKayitlari
                    .FirstOrDefaultAsync(b => b.KullaniciProfiliId == profilId.Value && b.FirsatId == firsatId);

                if (kayit != null)
                {
                    kayit.BasvuruDurumu = basvuruDurumu;
                    kayit.KisiselNotlar = temizNot;
                    await _db.SaveChangesAsync();
                    TempData["BasariMesaji"] = $"Başvuru bilgileri \"{basvuruDurumu}\" olarak güncellendi.";
                }
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostKaldirAsync(int firsatId)
        {
            var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(kullaniciId))
            {
                return Challenge();
            }

            var profilId = await _db.KullaniciProfilleri
                .Where(p => p.KullaniciId == kullaniciId)
                .Select(p => (int?)p.Id)
                .FirstOrDefaultAsync();

            if (profilId != null)
            {
                var kayit = await _db.BasvuruKayitlari
                    .FirstOrDefaultAsync(b => b.KullaniciProfiliId == profilId.Value && b.FirsatId == firsatId);

                if (kayit != null)
                {
                    _db.BasvuruKayitlari.Remove(kayit);
                    await _db.SaveChangesAsync();
                    TempData["BasariMesaji"] = "Fırsat kayıtlı listenizden çıkarıldı.";
                }
            }

            return RedirectToPage();
        }
    }
}