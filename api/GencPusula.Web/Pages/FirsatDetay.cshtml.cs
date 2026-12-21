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
        public List<string> Kategoriler { get; set; } = new();
        public List<KontrolListesiMaddesi> KontrolMaddeleri { get; set; } = new();
        public HashSet<int> TamamlananMaddeIdleri { get; set; } = new();
        public Dictionary<int, KullaniciKontrolMaddesi> IlerlemeDurumlari { get; set; } = new();
        public int TamamlananAdim => TamamlananMaddeIdleri.Count;
        public bool KayitliMi { get; set; }
        public string? MevcutBasvuruDurumu { get; set; }
        public string? KisiselNot { get; set; }
        public UygunlukSonucu? UygunlukSonucu { get; set; }

        [BindProperty]
        public Firsat Firsat { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public bool Duzenle { get; set; }

        private async Task<Firsat?> GorunurFirsatGetirAsync(int id)
        {
            var firsat = await _db.Firsatlar.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
            if (firsat is null) return null;

            return User.YoneticiMi() || firsat.OnayDurumu == OnayDurumlari.Onayli ? firsat : null;
        }

        private Task<BasvuruKaydi?> KayitGetirAsync(int profilId, int firsatId) =>
            _db.BasvuruKayitlari
                .FirstOrDefaultAsync(b => b.KullaniciProfiliId == profilId && b.FirsatId == firsatId);

        public async Task<IActionResult> OnGetAsync(int id)
        {
            SeciliFirsat = await GorunurFirsatGetirAsync(id);
            var yoneticiMi = User.YoneticiMi();

            if (SeciliFirsat == null)
                return RedirectToPage("/Firsatlar");

            Duzenle = yoneticiMi && Duzenle;
            if (yoneticiMi)
            {
                Firsat = SeciliFirsat;
                if (Duzenle)
                    Kategoriler = await KategoriListesi.YukleAsync(_db);
            }

            KontrolMaddeleri = await KontrolListesiKurallari.GetirVeyaOlusturAsync(_db, SeciliFirsat);

            var kullaniciId = User.KullaniciId();
            KullaniciProfili? profil = null;
            if (kullaniciId.Length > 0)
            {
                profil = await _db.KullaniciProfilleri
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId);
            }

            UygunlukSonucu = UygunlukKurallari.Degerlendir(SeciliFirsat, profil);

            if (profil != null)
            {
                var mevcutKayit = await _db.BasvuruKayitlari
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.KullaniciProfiliId == profil.Id && b.FirsatId == id);

                KayitliMi = mevcutKayit != null;
                MevcutBasvuruDurumu = mevcutKayit?.BasvuruDurumu;
                KisiselNot = mevcutKayit?.KisiselNotlar;
            }

            if (kullaniciId.Length > 0 && KontrolMaddeleri.Count > 0)
            {
                var ilerlemeler = await _db.KullaniciKontrolMaddeleri
                    .AsNoTracking()
                    .Where(k => k.KullaniciId == kullaniciId && k.KontrolListesiMaddesi!.FirsatId == id)
                    .ToListAsync();

                IlerlemeDurumlari = ilerlemeler.ToDictionary(k => k.KontrolListesiMaddesiId);
                TamamlananMaddeIdleri = ilerlemeler
                    .Where(k => k.TamamlandiMi)
                    .Select(k => k.KontrolListesiMaddesiId)
                    .ToHashSet();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostKaydetAsync(int id)
        {
            if (!User.YoneticiMi()) return Forbid();

            await FirsatKurallari.FormuDogrulaAsync(this, Firsat, _db);

            if (!ModelState.IsValid)
            {
                SeciliFirsat = await _db.Firsatlar.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
                if (SeciliFirsat == null)
                    return RedirectToPage("/Firsatlar");

                Kategoriler = await KategoriListesi.YukleAsync(_db);
                Duzenle = true;
                return Page();
            }

            var firsat = await _db.Firsatlar.FirstOrDefaultAsync(f => f.Id == id);
            if (firsat == null)
                return RedirectToPage("/Firsatlar");

            FirsatKurallari.BilgileriUygula(firsat, Firsat);
            await _db.SaveChangesAsync();

            TempData["BasariMesaji"] = "Fırsat ilanı başarıyla güncellendi.";
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostKayitDegistirAsync(int id)
        {
            var kullaniciId = User.KullaniciId();
            if (kullaniciId.Length == 0) return Challenge();

            switch (await BasvuruIslemleri.KayitDurumunuDegistirAsync(_db, kullaniciId, id, User.YoneticiMi()))
            {
                case KayitDegistirmeSonucu.FirsatBulunamadi:
                    return RedirectToPage("/Firsatlar");
                case KayitDegistirmeSonucu.ProfilYok:
                    TempData["UyariMesaji"] = "Fırsat kaydedebilmek için önce profil bilgilerinizi oluşturmalısınız.";
                    break;
                case KayitDegistirmeSonucu.Eklendi:
                    TempData["BasariMesaji"] = "Fırsat kayıtlı listenize eklendi.";
                    break;
                case KayitDegistirmeSonucu.Cikarildi:
                    TempData["BilgiMesaji"] = "Fırsat kayıtlı listenizden çıkarıldı.";
                    break;
            }

            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostDurumGuncelleAsync(int id, string basvuruDurumu)
        {
            var kullaniciId = User.KullaniciId();
            if (kullaniciId.Length == 0) return Challenge();

            if (!BasvuruDurumlari.GecerliMi(basvuruDurumu))
            {
                TempData["UyariMesaji"] = "Geçersiz bir başvuru durumu seçildi.";
                return RedirectToPage(new { id });
            }

            if (await GorunurFirsatGetirAsync(id) == null)
                return RedirectToPage("/Firsatlar");

            var profilId = await _db.ProfilIdGetirAsync(kullaniciId);
            if (profilId == null)
            {
                TempData["UyariMesaji"] = "Önce profil bilgilerinizi oluşturmalısınız.";
                return RedirectToPage(new { id });
            }

            var kayit = await KayitGetirAsync(profilId.Value, id);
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

        public async Task<IActionResult> OnPostNotGuncelleAsync(int id, string? kisiselNotlar)
        {
            var kullaniciId = User.KullaniciId();
            if (kullaniciId.Length == 0) return Challenge();

            var temizNot = string.IsNullOrWhiteSpace(kisiselNotlar) ? null : kisiselNotlar.Trim();
            if (temizNot != null && temizNot.Length > 1000)
            {
                TempData["UyariMesaji"] = "Kişisel not en fazla 1000 karakter olabilir.";
                return RedirectToPage(new { id });
            }

            if (await GorunurFirsatGetirAsync(id) == null)
                return RedirectToPage("/Firsatlar");

            var profilId = await _db.ProfilIdGetirAsync(kullaniciId);
            if (profilId == null)
            {
                TempData["UyariMesaji"] = "Önce profil bilgilerinizi oluşturmalısınız.";
                return RedirectToPage(new { id });
            }

            var kayit = await KayitGetirAsync(profilId.Value, id);
            if (kayit == null)
            {
                if (temizNot == null) return RedirectToPage(new { id });
                _db.BasvuruKayitlari.Add(new BasvuruKaydi
                {
                    KullaniciProfiliId = profilId.Value,
                    FirsatId = id,
                    BasvuruDurumu = BasvuruDurumlari.Ilgileniyorum,
                    KisiselNotlar = temizNot
                });
            }
            else
            {
                kayit.KisiselNotlar = temizNot;
            }

            await _db.SaveChangesAsync();
            TempData["BasariMesaji"] = "Kişisel not kaydedildi.";
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostAdimDegistirAsync(int id, int maddeId)
        {
            var kullaniciId = User.KullaniciId();
            if (kullaniciId.Length == 0) return Challenge();

            var yoneticiMi = User.YoneticiMi();
            var maddeVarMi = await _db.KontrolListesiMaddeleri
                .AsNoTracking()
                .AnyAsync(k => k.Id == maddeId && k.FirsatId == id
                    && (yoneticiMi || k.Firsat!.OnayDurumu == OnayDurumlari.Onayli));

            if (!maddeVarMi)
                return RedirectToPage(null, null, new { id }, "kontrol-listesi");

            var kayit = await _db.KullaniciKontrolMaddeleri
                .FirstOrDefaultAsync(k => k.KullaniciId == kullaniciId && k.KontrolListesiMaddesiId == maddeId);

            if (kayit == null)
            {
                kayit = new KullaniciKontrolMaddesi
                {
                    KullaniciId = kullaniciId,
                    KontrolListesiMaddesiId = maddeId
                };
                _db.KullaniciKontrolMaddeleri.Add(kayit);
            }

            kayit.TamamlandiMi = !kayit.TamamlandiMi;
            kayit.TamamlanmaTarihi = kayit.TamamlandiMi ? DateTime.UtcNow : null;
            await _db.SaveChangesAsync();

            TempData[kayit.TamamlandiMi ? "BasariMesaji" : "BilgiMesaji"] = kayit.TamamlandiMi
                ? "Adım tamamlandı olarak işaretlendi."
                : "Adım işareti kaldırıldı.";

            return RedirectToPage(null, null, new { id }, $"madde-{maddeId}");
        }

        public async Task<IActionResult> OnPostTumunuSifirlaAsync(int id)
        {
            var kullaniciId = User.KullaniciId();
            if (kullaniciId.Length == 0) return Challenge();

            var yoneticiMi = User.YoneticiMi();
            var kullaniciKayitlari = await _db.KullaniciKontrolMaddeleri
                .Where(k => k.KullaniciId == kullaniciId
                    && k.KontrolListesiMaddesi!.FirsatId == id
                    && (yoneticiMi || k.KontrolListesiMaddesi.Firsat!.OnayDurumu == OnayDurumlari.Onayli))
                .ToListAsync();

            if (kullaniciKayitlari.Count > 0)
            {
                _db.KullaniciKontrolMaddeleri.RemoveRange(kullaniciKayitlari);
                await _db.SaveChangesAsync();
                TempData["BilgiMesaji"] = "Bu fırsat için tüm kontrol listesi işaretleri temizlendi.";
            }

            return RedirectToPage(null, null, new { id }, "kontrol-listesi");
        }
    }
}
