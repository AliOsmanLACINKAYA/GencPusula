using System.Collections.Generic;

namespace GencPusula.Web.Models
{
    public static class BasvuruDurumlari
    {
        public const string Ilgileniyorum = "İlgileniyorum";
        public const string Hazirlaniyorum = "Hazırlanıyorum";
        public const string Basvurdum = "Başvurdum";

        public static readonly IReadOnlyList<string> Tumu = new[]
        {
            Ilgileniyorum,
            Hazirlaniyorum,
            Basvurdum
        };

        public static bool GecerliMi(string? durum) =>
            !string.IsNullOrWhiteSpace(durum) && Tumu.Contains(durum);
    }
}
