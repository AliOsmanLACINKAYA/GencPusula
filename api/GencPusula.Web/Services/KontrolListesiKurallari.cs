using System.Collections.Generic;
using System.Globalization;
using GencPusula.Web.Models;

namespace GencPusula.Web.Services
{
    public static class KontrolListesiKurallari
    {
        public static List<KontrolListesiMaddesi> SabitMaddeleriOlustur(Firsat firsat)
        {
            var maddeler = new List<(string Baslik, string Aciklama)>();
            var tur = NormalizeEt(firsat.FirsatTuru);

            maddeler.Add((
                "İlan şartlarını ve son başvuru tarihini incele",
                $"Resmi duyurudaki tüm kriterleri ve {firsat.SonBasvuruTarihi:dd.MM.yyyy} son başvuru tarihini kontrol et."
            ));

            if (tur.Contains("burs"))
            {
                maddeler.Add((
                    "Öğrenci belgesi ve güncel transkripti hazırla",
                    "e-Devlet veya öğrenci bilgi sisteminden barkodlu güncel belgelerini PDF olarak indir."
                ));
                maddeler.Add((
                    "Aile gelir veya ihtiyaç durum belgelerini derle",
                    "Burs kurumunun talep ettiği gelir, ikametgah ve vukuatlı nüfus kayıt belgelerini eksiksiz topla."
                ));
                maddeler.Add((
                    "Niyet mektubu veya başvuru sorularını yaz",
                    "Akademik hedeflerini ve bursa neden ihtiyaç duyduğunu açık, net bir dille hazırla."
                ));
            }
            else if (tur.Contains("staj"))
            {
                maddeler.Add((
                    "Özgeçmişini (CV) pozisyona göre güncelle",
                    "Projelerini, teknik becerilerini ve güncel iletişim bilgilerini tek sayfalık temiz bir CV haline getir."
                ));
                maddeler.Add((
                    "Portfolyo veya GitHub bağlantılarını kontrol et",
                    "Öne çıkarmak istediğin projelerin README açıklamalarını ve erişim izinlerini gözden geçir."
                ));
                maddeler.Add((
                    "Staj tarihlerini ve okul sigorta sürecini doğrula",
                    "Zorunlu veya gönüllü staj belgeleri için bölüm sekreterliğinin takvimini kontrol et."
                ));
            }
            else if (tur.Contains("yarisma") || tur.Contains("proje") || tur.Contains("hackathon"))
            {
                maddeler.Add((
                    "Yarışma şartnamesini ve değerlendirme kriterlerini oku",
                    "Teslim formatı, takım üyesi sayısı ve telif kurallarını not al."
                ));
                maddeler.Add((
                    "Proje fikri ve görev dağılımını netleştir",
                    "Takım arkadaşlarınla teslim edilecek sunum, prototip veya rapor adımlarını planla."
                ));
                maddeler.Add((
                    "Başvuru dokümanı ve sunum taslağını tamamla",
                    "İstenen dosya boyutu ve formatına uygun şekilde başvuru dosyanı son haline getir."
                ));
            }
            else if (tur.Contains("erasmus") || tur.Contains("degisim"))
            {
                maddeler.Add((
                    "Güncel transkript ve öğrenim anlaşması taslağını hazırla",
                    "Bölüm koordinatörünle ders eşleştirmelerini önceden görüş."
                ));
                maddeler.Add((
                    "Pasaport ve vize takvimini kontrol et",
                    "Gidilecek ülkenin vize evrakları ve geçerlilik süresi şartlarını incele."
                ));
            }
            else
            {
                maddeler.Add((
                    "Gerekli başvuru belgelerini ve bilgileri topla",
                    "İlanda belirtilen özgeçmiş, öğrenci belgesi veya ek dokümanları tek klasörde hazırla."
                ));
                maddeler.Add((
                    "Katılım takvimini kendi programınla karşılaştır",
                    "Etkinlik veya program tarihlerinin sınav ve ders takviminle çakışmadığından emin ol."
                ));
            }

            if (firsat.MinNotOrtalamasi.HasValue)
            {
                maddeler.Add((
                    $"Not ortalaması şartını ({firsat.MinNotOrtalamasi.Value:0.00}) transkriptle doğrula",
                    "Güncel genel not ortalamanın ilanda istenen minimum sınırı karşıladığını resmi belgeyle kontrol et."
                ));
            }

            if (!string.IsNullOrWhiteSpace(firsat.GerekliDilSeviyesi))
            {
                maddeler.Add((
                    $"Yabancı dil belgesini ({firsat.GerekliDilSeviyesi}) hazırla",
                    "İlanda belirtilen dil seviyesini kanıtlayan geçerli sınav sonuç belgesini veya sertifikayı ekle."
                ));
            }

            maddeler.Add((
                "Resmi başvuru formunu doldur ve onay kaydını sakla",
                "Başvuruyu son güne bırakmadan tamamla ve başvuru onay ekranının/e-postasının kaydını sakla."
            ));

            var sonuc = new List<KontrolListesiMaddesi>();
            var sira = 1;

            foreach (var madde in maddeler)
            {
                sonuc.Add(new KontrolListesiMaddesi
                {
                    FirsatId = firsat.Id,
                    Baslik = madde.Baslik,
                    Aciklama = madde.Aciklama,
                    SiraNo = sira
                });
                sira++;
            }

            return sonuc;
        }

        private static string NormalizeEt(string? metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return string.Empty;
            }

            var kucuk = metin.Trim().ToLower(new CultureInfo("tr-TR"));
            return kucuk
                .Replace('ı', 'i')
                .Replace('ğ', 'g')
                .Replace('ü', 'u')
                .Replace('ş', 's')
                .Replace('ö', 'o')
                .Replace('ç', 'c');
        }
    }
}