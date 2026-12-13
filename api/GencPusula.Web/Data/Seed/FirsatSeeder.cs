using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GencPusula.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Data.Seed
{
    public static class FirsatSeeder
    {
        private static Firsat Kayit(
            string tur, string baslik, string aciklama, int gun, string sehir, string url,
            string bolum = "Bilgisayar Mühendisliği, Yazılım Mühendisliği, BÖTE", string sinif = "3. Sınıf, 4. Sınıf",
            decimal not = 2.50m, string dil = "B2") => new()
        {
            FirsatTuru = tur,
            Baslik = baslik,
            Aciklama = aciklama,
            SonBasvuruTarihi = DateTime.UtcNow.AddDays(gun),
            Sehir = sehir,
            KaynakBaglantisi = url,
            SonKontrolTarihi = DateTime.UtcNow.Date,
            GerekliBolum = bolum,
            GerekliSinif = sinif,
            MinNotOrtalamasi = not,
            GerekliDilSeviyesi = dil
        };

        public static async Task CalistirAsync(ApplicationDbContext db)
        {
            if (await db.Firsatlar.AnyAsync())
            {
                return;
            }

            var firsatlar = new List<Firsat>
            {
                Kayit("Burs", "Anadolu Teknoloji Bursu", "Mühendislik ve teknoloji alanında öğrenim gören öğrencilere yönelik örnek burs programı.", 15, "Ankara", "https://example.com/burs/anadolu-teknoloji", bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, Elektrik-Elektronik Mühendisliği", sinif: "2. Sınıf, 3. Sınıf, 4. Sınıf", not: 2.75m, dil: "B1"),
                Kayit("Staj", "Ege Yazılım Staj Programı", "Yazılım geliştirme alanında kendini geliştirmek isteyen öğrenciler için örnek staj programı.", 25, "İzmir", "https://example.com/staj/ege-yazilim", bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği", sinif: "2. Sınıf, 3. Sınıf", not: 2.75m, dil: "B1"),
                Kayit("Yarisma", "Ulusal Mobil Uygulama Yarışması", "Üniversite öğrencilerinin mobil uygulama projeleriyle katılabileceği örnek yarışma.", 35, "İstanbul", "https://example.com/yarisma/mobil-uygulama"),
                Kayit("Etkinlik", "Kariyer Günleri 2026", "Sektör temsilcileriyle tanışma ve kariyer planlama etkinliği.", 45, "Bursa", "https://example.com/etkinlik/kariyer-gunleri"),
                Kayit("Burs", "Kuzey Kampüs Başarı Bursu", "Akademik başarıyı desteklemek için hazırlanmış örnek burs programı.", 55, "Trabzon", "https://example.com/burs/kuzey-kampus"),
                Kayit("Staj", "Dijital Pazarlama Stajı", "Sosyal medya ve dijital pazarlama alanında örnek staj ilanı.", 65, "İstanbul", "https://example.com/staj/dijital-pazarlama"),
                Kayit("Burs", "TÜBİTAK Lisans Bursu", "Lisans öğrencilerinin akademik ve araştırma çalışmalarını destekleyen örnek burs programı.", 20, "Ankara", "https://example.com/burs/tubitak-lisans"),
                Kayit("Burs", "Teknoloji Vakfı Başarı Bursu", "Teknoloji alanında öğrenim gören başarılı öğrencilere yönelik örnek burs.", 40, "İstanbul", "https://example.com/burs/teknoloji-vakfi"),
                Kayit("Staj", "Savunma Sanayii Staj Programı", "Mühendislik öğrencileri için savunma sanayii alanında örnek staj programı.", 30, "Ankara", "https://example.com/staj/savunma-sanayii"),
                Kayit("Staj", "Veri Bilimi Uzun Dönem Stajı", "Veri analizi ve makine öğrenmesi alanında uzun dönemli örnek staj ilanı.", 50, "İstanbul", "https://example.com/staj/veri-bilimi"),
                Kayit("Yarisma", "Akıllı Şehirler Hackathonu", "Şehir problemlerine teknolojiyle çözüm geliştiren öğrenciler için örnek hackathon.", 18, "Eskişehir", "https://example.com/yarisma/akilli-sehirler"),
                Kayit("Yarisma", "Üniversiteler Arası Girişimcilik Yarışması", "Öğrenci ekiplerinin girişimcilik fikirlerini sunduğu örnek yarışma.", 60, "İzmir", "https://example.com/yarisma/girisimcilik"),
                Kayit("Etkinlik", "Kariyer Zirvesi 2026", "Sektör liderleriyle tanışma ve kariyer planlama odaklı örnek etkinlik.", 12, "Bursa", "https://example.com/etkinlik/kariyer-zirvesi"),
                Kayit("Etkinlik", "Yapay Zeka Zirvesi", "Yapay zeka alanındaki güncel gelişmelerin ele alındığı örnek öğrenci etkinliği.", 35, "Ankara", "https://example.com/etkinlik/yapay-zeka"),
                Kayit("Burs", "Dijital Dönüşüm Bursu", "Dijital becerilerini geliştirmek isteyen öğrencilere yönelik örnek burs programı.", 70, "Konya", "https://example.com/burs/dijital-donusum"),
                Kayit("Staj", "Uzaktan Staj Fırsatı", "Şehir bağımsız olarak uzaktan çalışılabilecek örnek staj ilanı.", 25, "Online", "https://example.com/staj/uzaktan-staj"),
            };

            await db.Firsatlar.AddRangeAsync(firsatlar);
            await db.SaveChangesAsync();
        }
    }
}
