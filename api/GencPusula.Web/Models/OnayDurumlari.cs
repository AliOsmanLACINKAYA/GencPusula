using System.Collections.Generic;
using System.Linq;

namespace GencPusula.Web.Models
{
    public static class OnayDurumlari
    {
        public const string OnayBekliyor = "Onay Bekliyor";
        public const string Onayli = "Onaylı";
        public const string Reddedildi = "Reddedildi";

        public static readonly IReadOnlyList<string> Tumu = new[]
        {
            OnayBekliyor,
            Onayli,
            Reddedildi
        };

        public static bool GecerliMi(string? durum)
        {
            return !string.IsNullOrWhiteSpace(durum) && Tumu.Contains(durum);
        }

        public static string RozetSinifiGetir(string? durum)
        {
            return durum switch
            {
                Onayli => "bg-success",
                Reddedildi => "bg-danger",
                _ => "bg-warning text-dark"
            };
        }
    }
}