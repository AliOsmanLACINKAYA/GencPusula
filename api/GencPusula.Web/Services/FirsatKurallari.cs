using GencPusula.Web.Data;
using GencPusula.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Services;

public static class FirsatKurallari
{
    public const string GecerliKategoriMesaji = "Geçerli bir kategori seçin.";

    public static void BilgileriUygula(Firsat hedef, Firsat kaynak)
    {
        hedef.FirsatTuru = kaynak.FirsatTuru;
        hedef.Baslik = kaynak.Baslik;
        hedef.Aciklama = kaynak.Aciklama;
        hedef.SonBasvuruTarihi = DateTime.SpecifyKind(kaynak.SonBasvuruTarihi, DateTimeKind.Utc);
        hedef.Sehir = KonumBolgeleri.Normalle(kaynak.Sehir);
        hedef.KaynakBaglantisi = kaynak.KaynakBaglantisi;
        hedef.GerekliBolum = kaynak.GerekliBolum;
        hedef.GerekliSinif = kaynak.GerekliSinif;
        hedef.MinNotOrtalamasi = kaynak.MinNotOrtalamasi;
        hedef.GerekliDilSeviyesi = kaynak.GerekliDilSeviyesi;
        hedef.SonKontrolTarihi = DateTime.UtcNow;
    }

    public static async Task FormuDogrulaAsync(PageModel sayfa, Firsat firsat, ApplicationDbContext db)
    {
        var tarihAnahtari = $"{nameof(Firsat)}.{nameof(Firsat.SonBasvuruTarihi)}";
        var tarihBosMu = sayfa.Request.HasFormContentType
            && string.IsNullOrWhiteSpace(sayfa.Request.Form[tarihAnahtari]);

        if (tarihBosMu)
        {
            sayfa.ModelState.Remove(tarihAnahtari);
            sayfa.ModelState.AddModelError(tarihAnahtari, "Son başvuru tarihi zorunludur.");
        }
        else if (firsat.SonBasvuruTarihi != default
            && firsat.SonBasvuruTarihi.Date < DateTime.Today
            && !(sayfa.ModelState[tarihAnahtari]?.Errors.Any(e => e.ErrorMessage.Contains("geçmiş")) ?? false))
        {
            sayfa.ModelState.AddModelError(tarihAnahtari, "Son başvuru tarihi geçmiş olamaz.");
        }

        if (!await db.Kategoriler.AnyAsync(k => k.Ad == firsat.FirsatTuru))
            sayfa.ModelState.AddModelError($"{nameof(Firsat)}.{nameof(Firsat.FirsatTuru)}", GecerliKategoriMesaji);
    }
}
