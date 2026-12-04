using System.Collections.Generic;
using System.Linq;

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

        public static bool GecerliMi(string? durum)
        {
            return !string.IsNullOrWhiteSpace(durum) && Tumu.Contains(durum);
        }

        public static string RozetSinifiGetir(string? durum)
        {
            return durum switch
            {
                Basvurdum => "bg-success",
                Hazirlaniyorum => "bg-warning text-dark",
                _ => "bg-info text-dark"
            };
        }
    }
}