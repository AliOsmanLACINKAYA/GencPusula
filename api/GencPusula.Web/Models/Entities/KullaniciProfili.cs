using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace GencPusula.Web.Models
{
    public class KullaniciProfili
    {
        public int Id { get; set; }

        [Required]
        public string KullaniciId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ad zorunludur.")]
        [Display(Name = "Ad")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [Display(Name = "Soyad")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        public string Soyad { get; set; } = string.Empty;

        [NotMapped]
        public string AdSoyad
        {
            get => string.Join(' ', new[] { Ad, Soyad }.Where(s => !string.IsNullOrWhiteSpace(s)));
            set
            {
                var temiz = (value ?? string.Empty).Trim();
                var bosluk = temiz.IndexOf(' ');
                if (bosluk < 0)
                {
                    Ad = temiz;
                    Soyad = string.Empty;
                }
                else
                {
                    Ad = temiz[..bosluk];
                    Soyad = temiz[(bosluk + 1)..].Trim();
                }
            }
        }

        [Required(ErrorMessage = "Bölüm zorunludur.")]
        [Display(Name = "Bölüm")]
        [StringLength(150, ErrorMessage = "Bölüm en fazla 150 karakter olabilir.")]
        public string Bolum { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sınıf zorunludur.")]
        [Display(Name = "Sınıf / Öğrenim Düzeyi")]
        [StringLength(50, ErrorMessage = "Sınıf en fazla 50 karakter olabilir.")]
        public string Sinif { get; set; } = string.Empty;

        [Display(Name = "İlgi Alanları")]
        [StringLength(500, ErrorMessage = "İlgi alanları en fazla 500 karakter olabilir.")]
        public string? IlgiAlanlari { get; set; }

        [Display(Name = "Fırsat Türleri")]
        [StringLength(200, ErrorMessage = "Tercih edilen türler en fazla 200 karakter olabilir.")]
        public string? TercihEdilenTurler { get; set; }

        [Display(Name = "Şehir")]
        [StringLength(100, ErrorMessage = "Şehir en fazla 100 karakter olabilir.")]
        public string? Sehir { get; set; }

        [Display(Name = "Genel Not Ortalaması")]
        [Range(0.00, 4.00, ErrorMessage = "Genel not ortalaması 0 ile 4 arasında olmalıdır.")]
        public decimal? GenelNotOrtalamasi { get; set; }

        [Display(Name = "Yabancı Dil")]
        [StringLength(50, ErrorMessage = "Yabancı dil seviyesi en fazla 50 karakter olabilir.")]
        public string? YabanciDilSeviyesi { get; set; }

        [Display(Name = "Profil Fotoğrafı")]
        [MaxLength(300)]
        public string? ProfilFotografiYolu { get; set; }

        [Display(Name = "Son Güncellenme Tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}
