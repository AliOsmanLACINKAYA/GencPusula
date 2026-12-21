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
        hedef.Baslik = (kaynak.Baslik ?? string.Empty).Trim();
        hedef.Aciklama = (kaynak.Aciklama ?? string.Empty).Trim();
        hedef.SonBasvuruTarihi = DateTime.SpecifyKind(kaynak.SonBasvuruTarihi.Date, DateTimeKind.Utc);
        hedef.Sehir = KonumBolgeleri.Normalle(kaynak.Sehir);
        hedef.KaynakBaglantisi = (kaynak.KaynakBaglantisi ?? string.Empty).Trim();
        hedef.GerekliBolum = DegerVeyaNull(kaynak.GerekliBolum);
        hedef.GerekliSinif = DegerVeyaNull(kaynak.GerekliSinif);
        hedef.MinNotOrtalamasi = kaynak.MinNotOrtalamasi;
        hedef.GerekliDilSeviyesi = DegerVeyaNull(kaynak.GerekliDilSeviyesi);
        hedef.SonKontrolTarihi = DateTime.UtcNow;
    }

    private static string? DegerVeyaNull(string? deger) =>
        string.IsNullOrWhiteSpace(deger) ? null : deger.Trim();

    public static async Task<string?> KategoriEsleAsync(ApplicationDbContext db, string? firsatTuru)
    {
        var aranan = KonumBolgeleri.Sadele(firsatTuru);
        if (aranan.Length == 0) return null;

        var kategoriler = await db.Kategoriler
            .AsNoTracking()
            .Select(k => k.Ad)
            .ToListAsync();

        return kategoriler.FirstOrDefault(k => KonumBolgeleri.Sadele(k) == aranan);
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

        var kategori = await KategoriEsleAsync(db, firsat.FirsatTuru);
        if (kategori is null)
            sayfa.ModelState.AddModelError($"{nameof(Firsat)}.{nameof(Firsat.FirsatTuru)}", GecerliKategoriMesaji);
        else
            firsat.FirsatTuru = kategori;
    }
}
