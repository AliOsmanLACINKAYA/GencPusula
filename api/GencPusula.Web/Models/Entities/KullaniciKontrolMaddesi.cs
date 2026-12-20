using System;
using System.ComponentModel.DataAnnotations;

namespace GencPusula.Web.Models;

public class KullaniciKontrolMaddesi
{
    public int Id { get; set; }

    [Required]
    [MaxLength(450)]
    public string KullaniciId { get; set; } = string.Empty;

    public int KontrolListesiMaddesiId { get; set; }

    public KontrolListesiMaddesi? KontrolListesiMaddesi { get; set; }

    public bool TamamlandiMi { get; set; }

    public DateTime? TamamlanmaTarihi { get; set; }
}
