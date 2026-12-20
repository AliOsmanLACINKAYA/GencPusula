using GencPusula.Web.Data;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services;

public static class FirsatSorguUzantilari
{
    public static IQueryable<Firsat> AramaIceren(this IQueryable<Firsat> sorgu, string arama)
    {
        var aranan = ApplicationDbContext.AramaNormalle(arama);
        return sorgu.Where(f =>
            ApplicationDbContext.Translate(f.Baslik, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan) ||
            ApplicationDbContext.Translate(f.Aciklama, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan) ||
            ApplicationDbContext.Translate(f.Sehir, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan));
    }

    public static IQueryable<Firsat> KategoriIceren(this IQueryable<Firsat> sorgu, string kategori)
    {
        var aranan = ApplicationDbContext.AramaNormalle(kategori);
        return sorgu.Where(f =>
            ApplicationDbContext.Translate(f.FirsatTuru, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan));
    }

    public static IQueryable<Firsat> SehirIceren(this IQueryable<Firsat> sorgu, string sehir)
    {
        var bolge = KonumBolgeleri.Normalle(sehir);
        var aranan = ApplicationDbContext.AramaNormalle(bolge);
        return sorgu.Where(f =>
            f.Sehir == bolge ||
            ApplicationDbContext.Translate(f.Sehir, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan));
    }

    public static IQueryable<BasvuruKaydi> AramaIceren(this IQueryable<BasvuruKaydi> sorgu, string arama)
    {
        var aranan = ApplicationDbContext.AramaNormalle(arama);
        return sorgu.Where(b =>
            ApplicationDbContext.Translate(b.Firsat!.Baslik, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan) ||
            ApplicationDbContext.Translate(b.Firsat.Sehir, ApplicationDbContext.TurkceKarakterler, ApplicationDbContext.AsciiKarsiliklar).ToLower().Contains(aranan));
    }

    public static IQueryable<Firsat> AktifOnceSirala(this IQueryable<Firsat> sorgu)
    {
        var bugun = DateTime.UtcNow.Date;
        return sorgu
            .OrderByDescending(f => f.SonBasvuruTarihi >= bugun)
            .ThenBy(f => f.SonBasvuruTarihi);
    }
}
