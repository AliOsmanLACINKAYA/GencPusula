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
            string? bolum = "Bilgisayar Mühendisliği, Yazılım Mühendisliği, BÖTE",
            string? sinif = "3. Sınıf, 4. Sınıf",
            decimal? not = 2.50m,
            string? dil = "B2") => new()
            {
                FirsatTuru = tur,
                Baslik = baslik,
                Aciklama = aciklama,
                SonBasvuruTarihi = DateTime.UtcNow.Date.AddDays(gun),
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
                Kayit("Burs", "Anadolu Teknoloji Bursu", "Mühendislik ve teknoloji alanında öğrenim gören öğrencilere yönelik örnek burs programı.", 15, "Ankara", "https://example.com/?ornek=anadolu-teknoloji-bursu",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, Elektrik-Elektronik Mühendisliği", sinif: "2. Sınıf, 3. Sınıf, 4. Sınıf", not: 2.75m, dil: "B1"),
                Kayit("Staj", "Ege Yazılım Staj Programı", "Yazılım geliştirme alanında kendini geliştirmek isteyen öğrenciler için örnek staj programı.", 25, "İzmir", "https://example.com/?ornek=ege-yazilim-staji",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği", sinif: "2. Sınıf, 3. Sınıf", not: 2.75m, dil: "B1"),
                Kayit("Yarisma", "Ulusal Mobil Uygulama Yarışması", "Üniversite öğrencilerinin mobil uygulama projeleriyle katılabileceği örnek yarışma.", 35, "İstanbul", "https://example.com/?ornek=mobil-uygulama-yarismasi",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, BÖTE", sinif: "1. Sınıf, 2. Sınıf, 3. Sınıf, 4. Sınıf", not: null, dil: "B1"),
                Kayit("Etkinlik", "Kariyer Günleri", "Sektör temsilcileriyle tanışma ve kariyer planlama etkinliği.", 45, "Bursa", "https://example.com/?ornek=kariyer-gunleri",
                    bolum: null, sinif: "1. Sınıf, 2. Sınıf, 3. Sınıf, 4. Sınıf", not: null, dil: null),
                Kayit("Burs", "Kuzey Kampüs Başarı Bursu", "Akademik başarıyı desteklemek için hazırlanmış örnek burs programı.", 55, "Trabzon", "https://example.com/?ornek=kuzey-kampus-bursu",
                    bolum: null, sinif: "2. Sınıf, 3. Sınıf, 4. Sınıf", not: 3.00m, dil: null),
                Kayit("Staj", "Dijital Pazarlama Stajı", "Sosyal medya ve dijital pazarlama alanında örnek staj ilanı.", 65, "İstanbul", "https://example.com/?ornek=dijital-pazarlama-staji",
                    bolum: "İşletme, İletişim, Halkla İlişkiler, BÖTE", sinif: "3. Sınıf, 4. Sınıf", not: 2.50m, dil: "B1"),
                Kayit("Burs", "TÜBİTAK Lisans Bursu", "Lisans öğrencilerinin akademik ve araştırma çalışmalarını destekleyen örnek burs programı.", 20, "Ankara", "https://tubitak.gov.tr/",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, Elektrik-Elektronik Mühendisliği, Matematik", sinif: "1. Sınıf, 2. Sınıf, 3. Sınıf, 4. Sınıf", not: 3.00m, dil: "B2"),
                Kayit("Burs", "Teknoloji Vakfı Başarı Bursu", "Teknoloji alanında öğrenim gören başarılı öğrencilere yönelik örnek burs.", 40, "İstanbul", "https://example.com/?ornek=teknoloji-vakfi-bursu",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, BÖTE", sinif: "2. Sınıf, 3. Sınıf, 4. Sınıf", not: 2.75m, dil: "B1"),
                Kayit("Staj", "Savunma Sanayii Staj Programı", "Mühendislik öğrencileri için savunma sanayii alanında örnek staj programı.", 30, "Ankara", "https://example.com/?ornek=savunma-sanayii-staji",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, Elektrik-Elektronik Mühendisliği, Makine Mühendisliği", sinif: "3. Sınıf, 4. Sınıf", not: 2.80m, dil: "B2"),
                Kayit("Staj", "Veri Bilimi Uzun Dönem Stajı", "Veri analizi ve makine öğrenmesi alanında uzun dönemli örnek staj ilanı.", 50, "İstanbul", "https://example.com/?ornek=veri-bilimi-staji",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, İstatistik, Endüstri Mühendisliği", sinif: "3. Sınıf, 4. Sınıf", not: 2.75m, dil: "B2"),
                Kayit("Yarisma", "Akıllı Şehirler Hackathonu", "Şehir problemlerine teknolojiyle çözüm geliştiren öğrenciler için örnek hackathon.", 18, "Eskişehir", "https://example.com/?ornek=akilli-sehirler-hackathonu",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, BÖTE, Şehir ve Bölge Planlama", sinif: "2. Sınıf, 3. Sınıf, 4. Sınıf", not: null, dil: "B1"),
                Kayit("Yarisma", "Üniversiteler Arası Girişimcilik Yarışması", "Öğrenci ekiplerinin girişimcilik fikirlerini sunduğu örnek yarışma.", 60, "İzmir", "https://example.com/?ornek=girisimcilik-yarismasi",
                    bolum: null, sinif: "1. Sınıf, 2. Sınıf, 3. Sınıf, 4. Sınıf", not: null, dil: null),
                Kayit("Etkinlik", "Kariyer Zirvesi", "Sektör liderleriyle tanışma ve kariyer planlama odaklı örnek etkinlik.", 12, "Bursa", "https://example.com/?ornek=kariyer-zirvesi",
                    bolum: null, sinif: "2. Sınıf, 3. Sınıf, 4. Sınıf", not: null, dil: null),
                Kayit("Etkinlik", "Yapay Zeka Zirvesi", "Yapay zeka alanındaki güncel gelişmelerin ele alındığı örnek öğrenci etkinliği.", 35, "Ankara", "https://example.com/?ornek=yapay-zeka-zirvesi",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, BÖTE", sinif: "1. Sınıf, 2. Sınıf, 3. Sınıf, 4. Sınıf", not: null, dil: "B1"),
                Kayit("Burs", "Dijital Dönüşüm Bursu", "Dijital becerilerini geliştirmek isteyen öğrencilere yönelik örnek burs programı.", 70, "Konya", "https://example.com/?ornek=dijital-donusum-bursu",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, BÖTE, Yönetim Bilişim Sistemleri", sinif: "2. Sınıf, 3. Sınıf, 4. Sınıf", not: 2.50m, dil: "B1"),
                Kayit("Staj", "Uzaktan Staj Fırsatı", "Şehir bağımsız olarak uzaktan çalışılabilecek örnek staj ilanı.", 25, "Online", "https://example.com/?ornek=uzaktan-staj-firsati",
                    bolum: "Bilgisayar Mühendisliği, Yazılım Mühendisliği, BÖTE", sinif: "2. Sınıf, 3. Sınıf, 4. Sınıf", not: 2.50m, dil: "B2"),
            };

            await db.Firsatlar.AddRangeAsync(firsatlar);
            await db.SaveChangesAsync();
        }
    }
}