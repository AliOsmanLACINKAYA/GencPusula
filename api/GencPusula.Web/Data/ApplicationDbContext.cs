using GencPusula.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace GencPusula.Web.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public const string TurkceKarakterler = "IıİşŞğĞüÜöÖçÇ";
    public const string AsciiKarsiliklar = "iiissgguuoocc";

    [DbFunction("translate", "pg_catalog")]
    public static string Translate(string metin, string kaynak, string hedef)
    {
        if (string.IsNullOrEmpty(metin)) return string.Empty;

        var sonuc = new StringBuilder(metin.Length);
        foreach (var karakter in metin)
        {
            var indeks = kaynak.IndexOf(karakter);
            if (indeks < 0)
            {
                sonuc.Append(karakter);
            }
            else if (indeks < hedef.Length)
            {
                sonuc.Append(hedef[indeks]);
            }
        }

        return sonuc.ToString();
    }

    public static string AramaNormalle(string metin) =>
        Translate(metin.Trim(), TurkceKarakterler, AsciiKarsiliklar).ToLowerInvariant();

    public DbSet<Firsat> Firsatlar { get; set; }
    public DbSet<Kategori> Kategoriler { get; set; }
    public DbSet<KullaniciProfili> KullaniciProfilleri { get; set; }
    public DbSet<BasvuruKaydi> BasvuruKayitlari { get; set; }
    public DbSet<KontrolListesiMaddesi> KontrolListesiMaddeleri { get; set; }
    public DbSet<KullaniciKontrolMaddesi> KullaniciKontrolMaddeleri { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Firsat>()
            .HasOne(f => f.Kategori)
            .WithMany(k => k.Firsatlar)
            .HasForeignKey(f => f.FirsatTuru)
            .HasPrincipalKey(k => k.Ad)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Firsat>()
            .Property(f => f.OnayDurumu)
            .HasDefaultValue(OnayDurumlari.Onayli);

        builder.Entity<KullaniciProfili>()
            .HasIndex(p => p.KullaniciId)
            .IsUnique();

        builder.Entity<KullaniciProfili>()
            .Property(p => p.IlgiAlanlari)
            .IsRequired();

        builder.Entity<KullaniciProfili>()
            .Property(p => p.TercihEdilenTurler)
            .IsRequired();

        builder.Entity<KullaniciProfili>()
            .Property(p => p.Sehir)
            .IsRequired();

        builder.Entity<BasvuruKaydi>()
            .HasIndex(b => new { b.KullaniciProfiliId, b.FirsatId })
            .IsUnique();
        builder.Entity<KontrolListesiMaddesi>()
            .HasIndex(k => new { k.FirsatId, k.SiraNo })
            .IsUnique();
        builder.Entity<KullaniciKontrolMaddesi>()
            .HasIndex(k => new { k.KullaniciId, k.KontrolListesiMaddesiId })
            .IsUnique();
    }
}
