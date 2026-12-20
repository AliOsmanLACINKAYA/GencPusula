using GencPusula.Web.Data;
using GencPusula.Web.Models;
using GencPusula.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Pages
{
    [Authorize]
    public class ProfilModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProfilModel(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public KullaniciProfili Profil { get; set; } = new();

        [BindProperty]
        public IFormFile? ProfilFotografi { get; set; }

        [BindProperty]
        public List<string> SeciliTurler { get; set; } = new();

        public List<string> TurSecenekleri { get; set; } = new();
        public List<string> SehirSecenekleri { get; set; } = new(SecenekListeleri.Sehirler);
        public List<string> SinifSecenekleri { get; set; } = new(SecenekListeleri.Siniflar);
        public List<string> BolumSecenekleri { get; set; } = new(SecenekListeleri.Bolumler);
        public List<string> DilSecenekleri { get; set; } = new(SecenekListeleri.DilSeviyeleri);

        [BindProperty(SupportsGet = true)]
        public bool Duzenle { get; set; }

        public bool KayitliProfilVarMi { get; set; }
        public List<string> EksikAlanlar => ProfilKurallari.EksikAlanlar(Profil);

        private static List<string> TurleriAyir(string? metin) =>
            (metin ?? string.Empty)
                .Split([',', ';', '/'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

        public async Task OnGetAsync()
        {
            var kullaniciId = User.KullaniciId();
            TurSecenekleri = await KategoriListesi.YukleAsync(_context);
            var mevcutProfil = await _context.KullaniciProfilleri
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId);

            if (mevcutProfil != null)
            {
                Profil = mevcutProfil;
                KayitliProfilVarMi = true;
                SeciliTurler = TurleriAyir(mevcutProfil.TercihEdilenTurler);
            }
            else
            {
                Profil = new KullaniciProfili { KullaniciId = kullaniciId };
                Duzenle = true;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var kullaniciId = User.KullaniciId();
            var mevcutProfil = await _context.KullaniciProfilleri
                .FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId);

            Profil.KullaniciId = kullaniciId;
            ModelState.Remove("Profil.KullaniciId");

            SeciliTurler = (SeciliTurler ?? new())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            Profil.TercihEdilenTurler = string.Join(", ", SeciliTurler);

            var fotoVarMi = ProfilFotografi is { Length: > 0 };
            if (fotoVarMi)
            {
                var fotoHatasi = ProfilFotografiYardimci.Dogrula(ProfilFotografi);
                if (fotoHatasi != null)
                    ModelState.AddModelError(nameof(ProfilFotografi), fotoHatasi);
            }

            if (!ModelState.IsValid)
            {
                TurSecenekleri = await KategoriListesi.YukleAsync(_context);
                KayitliProfilVarMi = mevcutProfil != null;
                Duzenle = true;
                if (mevcutProfil != null)
                {
                    Profil.ProfilFotografiYolu = mevcutProfil.ProfilFotografiYolu;
                    Profil.GuncellenmeTarihi = mevcutProfil.GuncellenmeTarihi;
                }
                return Page();
            }

            Profil.IlgiAlanlari ??= string.Empty;
            Profil.TercihEdilenTurler ??= string.Empty;
            Profil.Sehir ??= string.Empty;

            var eskiFotoYolu = mevcutProfil?.ProfilFotografiYolu;
            var yeniFotoYolu = eskiFotoYolu;

            if (fotoVarMi)
                yeniFotoYolu = await ProfilFotografiYardimci.KaydetAsync(ProfilFotografi!, _env.WebRootPath);

            if (mevcutProfil == null)
            {
                Profil.Id = 0;
                Profil.ProfilFotografiYolu = yeniFotoYolu;
                Profil.GuncellenmeTarihi = DateTime.UtcNow;
                _context.KullaniciProfilleri.Add(Profil);
                TempData["BasariMesaji"] = "Profiliniz başarıyla oluşturuldu.";
            }
            else
            {
                mevcutProfil.Ad = Profil.Ad;
                mevcutProfil.Soyad = Profil.Soyad;
                mevcutProfil.Bolum = Profil.Bolum;
                mevcutProfil.Sinif = Profil.Sinif;
                mevcutProfil.IlgiAlanlari = Profil.IlgiAlanlari;
                mevcutProfil.TercihEdilenTurler = Profil.TercihEdilenTurler;
                mevcutProfil.Sehir = Profil.Sehir;
                mevcutProfil.GenelNotOrtalamasi = Profil.GenelNotOrtalamasi;
                mevcutProfil.YabanciDilSeviyesi = Profil.YabanciDilSeviyesi;
                mevcutProfil.ProfilFotografiYolu = yeniFotoYolu;
                mevcutProfil.GuncellenmeTarihi = DateTime.UtcNow;
                TempData["BasariMesaji"] = "Profil bilgileriniz başarıyla güncellendi.";
            }

            await _context.SaveChangesAsync();

            if (eskiFotoYolu != yeniFotoYolu)
                ProfilFotografiYardimci.Sil(eskiFotoYolu, _env.WebRootPath);

            return RedirectToPage("/Profil");
        }
    }
}
