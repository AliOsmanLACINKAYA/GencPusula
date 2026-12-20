using System.ComponentModel.DataAnnotations;

namespace GencPusula.Web.Models;

public class KontrolListesiMaddesi
{
    public int Id { get; set; }

    public int FirsatId { get; set; }

    public Firsat? Firsat { get; set; }

    [Required]
    [MaxLength(200)]
    public string Baslik { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Aciklama { get; set; }

    public int SiraNo { get; set; }
}
