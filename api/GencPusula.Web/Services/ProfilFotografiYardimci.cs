using Microsoft.AspNetCore.Http;

namespace GencPusula.Web.Services;

public static class ProfilFotografiYardimci
{
    private static readonly string[] IzinliUzantilar = { ".jpg", ".jpeg", ".png", ".webp" };
    public const long AzamiBoyut = 2 * 1024 * 1024;

    public static string? Uzantisi(string? dosyaAdi) =>
        string.IsNullOrWhiteSpace(dosyaAdi) ? null : Path.GetExtension(dosyaAdi).ToLowerInvariant();

    public static string? Dogrula(IFormFile? dosya)
    {
        if (dosya is null || dosya.Length == 0)
            return "Profil fotoğrafı seçilmelidir.";

        var uzanti = Uzantisi(dosya.FileName);
        if (uzanti is null || !IzinliUzantilar.Contains(uzanti))
            return "Profil fotoğrafı JPG, PNG veya WebP formatında olmalıdır.";

        if (dosya.Length > AzamiBoyut)
            return "Profil fotoğrafı en fazla 2 MB olabilir.";

        if (!IcerikUygunMu(dosya, uzanti))
            return "Profil fotoğrafı JPG, PNG veya WebP formatında olmalıdır.";

        return null;
    }

    private static bool IcerikUygunMu(IFormFile dosya, string uzanti)
    {
        Span<byte> bas = stackalloc byte[12];
        using var akis = dosya.OpenReadStream();
        var okunan = akis.Read(bas);
        return uzanti switch
        {
            ".jpg" or ".jpeg" => okunan >= 3 && bas[0] == 0xFF && bas[1] == 0xD8 && bas[2] == 0xFF,
            ".png" => okunan >= 4 && bas[0] == 0x89 && bas[1] == 0x50 && bas[2] == 0x4E && bas[3] == 0x47,
            ".webp" => okunan >= 12
                && bas[0] == (byte)'R' && bas[1] == (byte)'I' && bas[2] == (byte)'F' && bas[3] == (byte)'F'
                && bas[8] == (byte)'W' && bas[9] == (byte)'E' && bas[10] == (byte)'B' && bas[11] == (byte)'P',
            _ => false
        };
    }

    public static async Task<string> KaydetAsync(IFormFile dosya, string webRootPath)
    {
        var klasor = Path.Combine(webRootPath, "uploads", "profiller");
        Directory.CreateDirectory(klasor);
        var uzanti = Uzantisi(dosya.FileName) ?? ".jpg";
        var dosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
        await using var akis = File.Create(Path.Combine(klasor, dosyaAdi));
        await dosya.CopyToAsync(akis);
        return $"/uploads/profiller/{dosyaAdi}";
    }

    public static void Sil(string? yol, string webRootPath)
    {
        if (string.IsNullOrWhiteSpace(yol)) return;
        var tamYol = Path.Combine(webRootPath, "uploads", "profiller", Path.GetFileName(yol));
        if (File.Exists(tamYol)) File.Delete(tamYol);
    }
}
