using GencPusula.Web.Models;

namespace GencPusula.Web.Services;

public static class ProfilKurallari
{
    public static List<string> EksikAlanlar(KullaniciProfili? profil)
    {
        var eksikler = new List<string>();
        void Ekle(string? deger, string ad)
        {
            if (string.IsNullOrWhiteSpace(deger)) eksikler.Add(ad);
        }

        Ekle(profil?.Ad, "Ad");
        Ekle(profil?.Soyad, "Soyad");
        Ekle(profil?.Bolum, "Bölüm");
        Ekle(profil?.Sinif, "Sınıf");

        return eksikler;
    }

    public static bool Tamamlandi(KullaniciProfili? profil) =>
        EksikAlanlar(profil).Count == 0;
}
