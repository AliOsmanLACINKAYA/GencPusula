using GencPusula.Web.Models;

namespace GencPusula.Web.Services;

public sealed record UygunlukSonucu(
    string Durum,
    string Neden,
    List<string> ProfilUyarilari,
    List<string> IlanUyarilari)
{
    public List<string> Karsilananlar { get; init; } = new();
    public List<string> Karsilanmayanlar { get; init; } = new();
}

public static class UygunlukKurallari
{
    public static UygunlukSonucu Degerlendir(Firsat firsat, KullaniciProfili? profil)
    {
        var bolum = profil?.Bolum?.Trim() ?? "";
        var sinif = profil?.Sinif?.Trim() ?? "";
        var not = profil?.GenelNotOrtalamasi;
        var dil = profil?.YabanciDilSeviyesi;

        var hatalar = new List<string>();
        var karsilananlar = new List<string>();
        var karsilanmayanlar = new List<string>();
        var eksikAlanlar = new List<string>();
        var profilUyarilari = new List<string>();
        var ilanUyarilari = new List<string>();

        UygunlukSonucu Sonuc(string durum, string neden) => new(durum, neden, profilUyarilari, ilanUyarilari)
        {
            Karsilananlar = karsilananlar,
            Karsilanmayanlar = karsilanmayanlar
        };

        void Eksik(string ad)
        {
            eksikAlanlar.Add(ad);
            profilUyarilari.Add($"Profilinde {ad} bilgisi eksik.");
        }

        if (string.IsNullOrWhiteSpace(firsat.GerekliBolum))
            ilanUyarilari.Add("İlanda bölüm şartı belirtilmemiş.");
        else if (bolum.Length == 0)
            Eksik("bölüm");
        else if (!Parcala(firsat.GerekliBolum).Any(b => Sadele(bolum).Contains(Sadele(b))))
        {
            hatalar.Add($"İlan {firsat.GerekliBolum} bölümlerine açık; profilin: {bolum}.");
            karsilanmayanlar.Add("bolum");
        }
        else
            karsilananlar.Add("bolum");

        if (string.IsNullOrWhiteSpace(firsat.GerekliSinif))
            ilanUyarilari.Add("İlanda sınıf şartı belirtilmemiş.");
        else if (sinif.Length == 0)
            Eksik("sınıf");
        else if (!Parcala(firsat.GerekliSinif).Any(s => SinifUygunMu(s, sinif)))
        {
            hatalar.Add($"İlan {firsat.GerekliSinif} sınıflarına açık; profilin: {sinif}.");
            karsilanmayanlar.Add("sinif");
        }
        else
            karsilananlar.Add("sinif");

        if (!firsat.MinNotOrtalamasi.HasValue)
            ilanUyarilari.Add("İlanda not ortalaması şartı belirtilmemiş.");
        else if (not is not decimal ortalama)
            Eksik("not ortalaması");
        else if (ortalama < firsat.MinNotOrtalamasi.Value)
        {
            hatalar.Add($"İlan en az {firsat.MinNotOrtalamasi:0.00} not ortalaması istiyor; profilin: {ortalama:0.00}.");
            karsilanmayanlar.Add("not");
        }
        else
            karsilananlar.Add("not");

        var gerekliDil = DilSeviyesi(firsat.GerekliDilSeviyesi);
        var profilDil = DilSeviyesi(dil);
        if (gerekliDil == 0)
            ilanUyarilari.Add("İlanda yabancı dil şartı belirtilmemiş.");
        else if (profilDil == 0)
            Eksik("yabancı dil");
        else if (profilDil < gerekliDil)
        {
            hatalar.Add($"İlan en az {firsat.GerekliDilSeviyesi} dil seviyesi istiyor; profilin: {dil}.");
            karsilanmayanlar.Add("dil");
        }
        else
            karsilananlar.Add("dil");

        if (hatalar.Count > 0)
            return Sonuc("SartKarsilanmiyor", string.Join(" ", hatalar));

        if (eksikAlanlar.Count > 0)
            return Sonuc("BilgiEksik",
                profil is null
                    ? "Karşılaştırma için profilini doldurman gerekiyor."
                    : $"Karşılaştırma için profilinde şu bilgiler eksik: {string.Join(", ", eksikAlanlar)}.");

        return karsilananlar.Count > 0
            ? Sonuc("Uygun", "Profilin ilandaki tüm şartları karşılıyor.")
            : Sonuc("BilgiEksik", "İlanın uygunluk şartları belirtilmemiş; kesin sonuç için ilanı kontrol et.");
    }

    private static string[] Parcala(string? metin) =>
        (metin ?? "").Split([',', ';', '/'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    internal static string Sadele(string? metin) => (metin ?? "")
        .Replace("İ", "i").Replace("I", "i").ToLowerInvariant()
        .Replace("ı", "i").Replace("ş", "s").Replace("ğ", "g")
        .Replace("ü", "u").Replace("ö", "o").Replace("ç", "c").Trim();

    private static string SinifAnahtar(string? metin) =>
        Sadele(metin)
            .Replace(" ", "")
            .Replace(".sinif", "")
            .Replace("sinif", "")
            .TrimEnd('.');

    private static bool SinifUygunMu(string ilanSinifi, string profilSinifi)
    {
        var ilan = SinifAnahtar(ilanSinifi);
        var profil = SinifAnahtar(profilSinifi);
        if (ilan == profil) return true;

        var profilSinifNo = int.TryParse(profil, out var no) ? no : 0;
        return ilan switch
        {
            "lisans" => profil == "hazirlik" || profilSinifNo is >= 1 and <= 6,
            "onlisans" => profilSinifNo is >= 1 and <= 2,
            _ => false
        };
    }

    private static int DilSeviyesi(string? metin)
    {
        var s = Sadele(metin);
        for (var i = 0; i < s.Length - 1; i++)
        {
            if (s[i] is < 'a' or > 'c' || s[i + 1] is < '1' or > '2') continue;
            if (i > 0 && char.IsLetterOrDigit(s[i - 1])) continue;
            if (i + 2 < s.Length && char.IsDigit(s[i + 2])) continue;
            return (s[i] - 'a' + 1) * 2 + (s[i + 1] - '1');
        }
        return 0;
    }
}
