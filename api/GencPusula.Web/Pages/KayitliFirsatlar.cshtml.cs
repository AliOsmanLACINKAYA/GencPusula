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

        public KayitliFirsatlarModel(ApplicationDbContext db) => _db = db;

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
            var kullaniciId = User.KullaniciId();
            if (kullaniciId.Length == 0) return Challenge();

            YoneticiMi = User.YoneticiMi();

            var profil = await _db.KullaniciProfilleri
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId);

            ProfilVarMi = profil != null;
            if (profil == null) return Page();

            var temelSorgu = _db.BasvuruKayitlari
                .AsNoTracking()
                .Where(b => b.KullaniciProfiliId == profil.Id && b.Firsat != null
                    && (YoneticiMi || b.Firsat.OnayDurumu == OnayDurumlari.Onayli));

            var sayilar = await temelSorgu
                .GroupBy(b => b.BasvuruDurumu)
                .Select(g => new { Durum = g.Key, Sayi = g.Count() })
                .ToDictionaryAsync(x => x.Durum, x => x.Sayi);

            ToplamKayitSayisi = sayilar.Values.Sum();
            IlgileniyorumSayisi = sayilar.GetValueOrDefault(BasvuruDurumlari.Ilgileniyorum);
            HazirlaniyorumSayisi = sayilar.GetValueOrDefault(BasvuruDurumlari.Hazirlaniyorum);
            BasvurdumSayisi = sayilar.GetValueOrDefault(BasvuruDurumlari.Basvurdum);

            IQueryable<BasvuruKaydi> sorgu = temelSorgu.Include(b => b.Firsat);

            if (BasvuruDurumlari.GecerliMi(DurumFiltresi))
                sorgu = sorgu.Where(b => b.BasvuruDurumu == DurumFiltresi);

            if (!string.IsNullOrWhiteSpace(Arama))
                sorgu = sorgu.AramaIceren(Arama);

            sorgu = Siralama == "sonBasvuru"
                ? sorgu.OrderBy(b => b.Firsat!.SonBasvuruTarihi)
                : sorgu.OrderByDescending(b => b.KayitTarihi);

            KayitliListesi = await sorgu.ToListAsync();

            if (!YoneticiMi)
            {
                foreach (var kayit in KayitliListesi.Where(k => k.Firsat != null))
                    UygunlukSonuclari[kayit.FirsatId] = UygunlukKurallari.Degerlendir(kayit.Firsat!, profil);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDurumGuncelleAsync(int firsatId, string basvuruDurumu, string? kisiselNotlar)
        {
            var kullaniciId = User.KullaniciId();
            if (kullaniciId.Length == 0) return Challenge();

            if (!BasvuruDurumlari.GecerliMi(basvuruDurumu))
            {
                TempData["UyariMesaji"] = "Geçersiz bir başvuru durumu seçildi.";
                return RedirectToPage();
            }

            var notGonderildi = kisiselNotlar != null;
            var temizNot = string.IsNullOrWhiteSpace(kisiselNotlar) ? null : kisiselNotlar.Trim();
            if (temizNot != null && temizNot.Length > 1000)
            {
                TempData["UyariMesaji"] = "Kişisel not en fazla 1000 karakter olabilir.";
                return RedirectToPage();
            }

            var profilId = await _db.ProfilIdGetirAsync(kullaniciId);
            if (profilId == null) return RedirectToPage();

            var kayit = await _db.BasvuruKayitlari
                .Include(b => b.Firsat)
                .FirstOrDefaultAsync(b => b.KullaniciProfiliId == profilId.Value && b.FirsatId == firsatId);

            if (kayit == null || (!User.YoneticiMi() && kayit.Firsat?.OnayDurumu != OnayDurumlari.Onayli))
                return RedirectToPage();

            kayit.BasvuruDurumu = basvuruDurumu;
            if (notGonderildi) kayit.KisiselNotlar = temizNot;
            await _db.SaveChangesAsync();
            TempData["BasariMesaji"] = $"Başvuru bilgileri \"{basvuruDurumu}\" olarak güncellendi.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostKaldirAsync(int firsatId)
        {
            var kullaniciId = User.KullaniciId();
            if (kullaniciId.Length == 0) return Challenge();

            var profilId = await _db.ProfilIdGetirAsync(kullaniciId);
            if (profilId == null) return RedirectToPage();

            var kayit = await _db.BasvuruKayitlari
                .FirstOrDefaultAsync(b => b.KullaniciProfiliId == profilId.Value && b.FirsatId == firsatId);

            if (kayit != null)
            {
                _db.BasvuruKayitlari.Remove(kayit);
                await _db.SaveChangesAsync();
                TempData["BasariMesaji"] = "Fırsat kayıtlı listenizden çıkarıldı.";
            }

            return RedirectToPage();
        }
    }
}
