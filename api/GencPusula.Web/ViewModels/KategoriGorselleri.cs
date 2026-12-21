using GencPusula.Web.Models;

namespace GencPusula.Web.ViewModels;

public static class KategoriGorselleri
{
    public static string Anahtar(string? tur) => KonumBolgeleri.Sadele(tur);

    public static string GorunenAd(string? tur) => Anahtar(tur) switch
    {
        "burs" => "Burs",
        "staj" => "Staj",
        "etkinlik" => "Etkinlik",
        "yarisma" => "Yarışma",
        _ => (tur ?? string.Empty).Trim()
    };

    public static string DbDegeri(string? tur) => Anahtar(tur) switch
    {
        "burs" => "Burs",
        "staj" => "Staj",
        "etkinlik" => "Etkinlik",
        "yarisma" => "Yarisma",
        _ => (tur ?? string.Empty).Trim()
    };

    public static string RenkSinifi(string? tur) => Anahtar(tur) switch
    {
        "burs" => "kategori-burs",
        "staj" => "kategori-staj",
        "etkinlik" => "kategori-etkinlik",
        "yarisma" => "kategori-yarisma",
        _ => "kategori-diger"
    };

    public static string IkonYolu(string? tur) => Anahtar(tur) switch
    {
        "burs" => "<path d=\"M12 3 2 8l10 5 10-5-10-5Z\"/><path d=\"M6 10.5V16c0 1.7 2.7 3 6 3s6-1.3 6-3v-5.5\"/>",
        "staj" => "<rect x=\"3\" y=\"7\" width=\"18\" height=\"13\" rx=\"2\"/><path d=\"M9 7V5a2 2 0 0 1 2-2h2a2 2 0 0 1 2 2v2\"/><path d=\"M3 12h18\"/>",
        "etkinlik" => "<rect x=\"3\" y=\"5\" width=\"18\" height=\"16\" rx=\"2\"/><path d=\"M8 3v4M16 3v4M3 10h18\"/>",
        "yarisma" => "<path d=\"M8 4h8v4a4 4 0 0 1-8 0V4Z\"/><path d=\"M8 6H5a2 2 0 0 0 0 4h1M16 6h3a2 2 0 0 1 0 4h-1\"/><path d=\"M12 12v4M9 16h6M8 20h8\"/>",
        _ => "<rect x=\"4\" y=\"4\" width=\"6\" height=\"6\" rx=\"1.5\"/><rect x=\"14\" y=\"4\" width=\"6\" height=\"6\" rx=\"1.5\"/><rect x=\"4\" y=\"14\" width=\"6\" height=\"6\" rx=\"1.5\"/><rect x=\"14\" y=\"14\" width=\"6\" height=\"6\" rx=\"1.5\"/>"
    };
}
