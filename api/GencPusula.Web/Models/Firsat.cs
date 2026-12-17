using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
// Doğrulama kurallarını bu dosayda kullanacağız.
namespace GencPusula.Web.Models
{
    public class Firsat : IValidatableObject
    {
        //Birincil anahtar ID olarak belirlendi
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Fırsat türü zorunludur.")]
        [StringLength(50, ErrorMessage = "Fırsat türü en fazla 50 karakter olabilir.")]
        [Display(Name = "Fırsat Türü")]
        public string FirsatTuru { get; set; } = string.Empty;

        [Required(ErrorMessage = "Başlık alanı zorunludur.")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama alanı zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = string.Empty;

        [Required(ErrorMessage = "Son başvuru tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Son Başvuru Tarihi")]
        public DateTime SonBasvuruTarihi { get; set; }

        [Required(ErrorMessage = "Şehir bilgisi zorunludur.")]
        [StringLength(100, ErrorMessage = "Şehir bilgisi en fazla 100 karakter olabilir.")]
        [Display(Name = "Şehir Bilgisi")]
        public string Sehir { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kaynak bağlantısı zorunludur.")]
        [Url(ErrorMessage = "Geçerli bir web adresi (http:// veya https://) giriniz.")]
        [StringLength(500, ErrorMessage = "Kaynak bağlantısı en fazla 500 karakter olabilir.")]
        [Display(Name = "Kaynak Bağlantısı")]
        public string KaynakBaglantisi { get; set; } = string.Empty;
        public DateTime? SonKontrolTarihi { get; set; }

        [Display(Name = "Onay Durumu")]
        [StringLength(20, ErrorMessage = "Onay durumu en fazla 20 karakter olabilir.")]
        public string OnayDurumu { get; set; } = OnayDurumlari.Onayli;

        [Display(Name = "Bölüm Şartı")]
        [StringLength(250, ErrorMessage = "Bölüm şartı en fazla 250 karakter olabilir.")]
        public string? GerekliBolum { get; set; }

        [Display(Name = "Sınıf / Öğrenim Düzeyi Şartı")]
        [StringLength(100, ErrorMessage = "Sınıf şartı en fazla 100 karakter olabilir.")]
        public string? GerekliSinif { get; set; }

        [Display(Name = "Minimum Not Ortalaması (AGNO)")]
        [Range(0.00, 4.00, ErrorMessage = "Minimum not ortalaması 0.00 ile 4.00 arasında olmalıdır.")]
        public decimal? MinNotOrtalamasi { get; set; }

        [Display(Name = "Yabancı Dil Şartı")]
        [StringLength(50, ErrorMessage = "Yabancı dil şartı en fazla 50 karakter olabilir.")]
        public string? GerekliDilSeviyesi { get; set; }


        public Kategori? Kategori { get; set; }
        public ICollection<BasvuruKaydi>? Basvurular { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (SonBasvuruTarihi.Date < DateTime.Today)
            {
                yield return new ValidationResult(
                    "Son başvuru tarihi geçmiş olamaz.",
                    new[] { nameof(SonBasvuruTarihi) });
            }
        }
    }
}