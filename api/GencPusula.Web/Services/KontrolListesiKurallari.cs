using System.Collections.Generic;
using GencPusula.Web.Data;
using GencPusula.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace GencPusula.Web.Services
{
    public static class KontrolListesiKurallari
    {
        public static async Task<List<KontrolListesiMaddesi>> GetirVeyaOlusturAsync(ApplicationDbContext db, Firsat firsat)
        {
            var maddeler = await db.KontrolListesiMaddeleri
                .AsNoTracking()
                .Where(k => k.FirsatId == firsat.Id)
                .OrderBy(k => k.SiraNo)
                .ToListAsync();

            if (maddeler.Count > 0) return maddeler;

            var yeniMaddeler = SabitMaddeleriOlustur(firsat);
            try
            {
                db.KontrolListesiMaddeleri.AddRange(yeniMaddeler);
                await db.SaveChangesAsync();
                return yeniMaddeler;
            }
            catch (DbUpdateException)
            {
                db.ChangeTracker.Clear();
                return await db.KontrolListesiMaddeleri
                    .AsNoTracking()
                    .Where(k => k.FirsatId == firsat.Id)
                    .OrderBy(k => k.SiraNo)
                    .ToListAsync();
            }
        }

        public static List<KontrolListesiMaddesi> SabitMaddeleriOlustur(Firsat firsat)
        {
            var maddeler = new List<(string Baslik, string Aciklama)>();
            void Ekle(string baslik, string aciklama) => maddeler.Add((baslik, aciklama));

            var tur = UygunlukKurallari.Sadele(firsat.FirsatTuru);

            Ekle("İlan şartlarını ve son başvuru tarihini incele", $"Resmi duyurudaki tüm kriterleri ve {firsat.SonBasvuruTarihi:dd.MM.yyyy} son başvuru tarihini kontrol et.");

            if (tur.Contains("burs"))
            {
                Ekle("Öğrenci belgesi ve güncel transkripti hazırla", "e-Devlet veya öğrenci bilgi sisteminden barkodlu güncel belgelerini PDF olarak indir.");
                Ekle("Aile gelir veya ihtiyaç durum belgelerini derle", "Burs kurumunun talep ettiği gelir, ikametgah ve vukuatlı nüfus kayıt belgelerini eksiksiz topla.");
                Ekle("Niyet mektubu veya başvuru sorularını yaz", "Akademik hedeflerini ve bursa neden ihtiyaç duyduğunu açık, net bir dille hazırla.");
            }
            else if (tur.Contains("staj"))
            {
                Ekle("Özgeçmişini (CV) pozisyona göre güncelle", "Projelerini, teknik becerilerini ve güncel iletişim bilgilerini tek sayfalık temiz bir CV haline getir.");
                Ekle("Portfolyo veya GitHub bağlantılarını kontrol et", "Öne çıkarmak istediğin projelerin README açıklamalarını ve erişim izinlerini gözden geçir.");
                Ekle("Staj tarihlerini ve okul sigorta sürecini doğrula", "Zorunlu veya gönüllü staj belgeleri için bölüm sekreterliğinin takvimini kontrol et.");
            }
            else if (tur.Contains("yarisma") || tur.Contains("proje") || tur.Contains("hackathon"))
            {
                Ekle("Yarışma şartnamesini ve değerlendirme kriterlerini oku", "Teslim formatı, takım üyesi sayısı ve telif kurallarını not al.");
                Ekle("Proje fikri ve görev dağılımını netleştir", "Takım arkadaşlarınla teslim edilecek sunum, prototip veya rapor adımlarını planla.");
                Ekle("Başvuru dokümanı ve sunum taslağını tamamla", "İstenen dosya boyutu ve formatına uygun şekilde başvuru dosyanı son haline getir.");
            }
            else if (tur.Contains("erasmus") || tur.Contains("degisim"))
            {
                Ekle("Güncel transkript ve öğrenim anlaşması taslağını hazırla", "Bölüm koordinatörünle ders eşleştirmelerini önceden görüş.");
                Ekle("Pasaport ve vize takvimini kontrol et", "Gidilecek ülkenin vize evrakları ve geçerlilik süresi şartlarını incele.");
            }
            else
            {
                Ekle("Gerekli başvuru belgelerini ve bilgileri topla", "İlanda belirtilen özgeçmiş, öğrenci belgesi veya ek dokümanları tek klasörde hazırla.");
                Ekle("Katılım takvimini kendi programınla karşılaştır", "Etkinlik veya program tarihlerinin sınav ve ders takviminle çakışmadığından emin ol.");
            }

            if (firsat.MinNotOrtalamasi.HasValue)
                Ekle($"Not ortalaması şartını ({firsat.MinNotOrtalamasi.Value:0.00}) transkriptle doğrula", "Güncel genel not ortalamanın ilanda istenen minimum sınırı karşıladığını resmi belgeyle kontrol et.");

            if (!string.IsNullOrWhiteSpace(firsat.GerekliDilSeviyesi))
                Ekle($"Yabancı dil belgesini ({firsat.GerekliDilSeviyesi}) hazırla", "İlanda belirtilen dil seviyesini kanıtlayan geçerli sınav sonuç belgesini veya sertifikayı ekle.");

            Ekle("Resmi başvuru formunu doldur ve onay kaydını sakla", "Başvuruyu son güne bırakmadan tamamla ve başvuru onay ekranının/e-postasının kaydını sakla.");

            return maddeler.Select((m, i) => new KontrolListesiMaddesi
            {
                FirsatId = firsat.Id,
                Baslik = m.Baslik,
                Aciklama = m.Aciklama,
                SiraNo = i + 1
            }).ToList();
        }
    }
}
