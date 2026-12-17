# Hafta 9 — Test Sonuçları ve Hata Giderme Raporu

**Tarih:** 17.12.2026  
**Dal (Branch):** `hafta-09-test-ve-son-kontrol`  
**Kapsam:** Kayıtlı fırsatlar, başvuru durumları, kontrol listesi, form doğrulamaları, hatalı girişler, boş sonuçlar, sayfa yönlendirmeleri ve öncelikli hata düzeltmeleri.

---

## 1. Otomatik Test Özeti (`dotnet test`)

| Aşama | Toplam | Başarılı | Başarısız | Atlandı |
| :--- | :---: | :---: | :---: | :---: |
| Başlangıç (Hafta 9 öncesi) | 85 | 85 | 0 | 0 |
| Düzeltme ve ek senaryolar sonrası | 97 | 97 | 0 | 0 |

**Eklenen Test Sınıfları / Metodları (+12 test):**
* `YonetimYetkiTests` (+5 test): Tüm `/Yonetim` sayfalarının `Yonetici` rolü zorunluluğu ve `/ErisimReddedildi` sayfasının HTTP `403` yanıtı.
* `FirsatValidationTests` (+2 test): Diğer alanlar eksik/hatalıyken de geçmiş `SonBasvuruTarihi` için sunucu tarafı doğrulama hatası üretilmesi (`FirsatEkle` ve `FirsatDuzenle`).
* `Hafta9SenaryoTests` (+5 test): `B4` (geçersiz başvuru durumu reddi — `KayitliFirsatlar` ve `FirsatDetay`), `F6` (1000 karakter sınırı aşan kişisel not reddi), `E5` (boş onay kuyruğu), `E6` (kaydı olmayan onay durumu filtresi).

---

## 2. Manuel Test Senaryoları Özeti (34 Senaryo)

| Kategori | Kodlar | İlk Çalıştırma | Son Durum |
| :--- | :--- | :--- | :--- |
| Kayıtlı Fırsatlar | K1–K6 | 6 Geçti | 6 / 6 Geçti |
| Başvuru Durumları | B1–B4 | 3 Geçti, 1 Yapılamadı (`B4`) | 4 / 4 Geçti (`B4` otomatik testle doğrulandı) |
| Kontrol Listesi | L1–L6 | 5 Geçti, 1 Not (`L3`) | 6 / 6 Geçti (`L3` onay kutusu tasarımı korundu) |
| Form Doğrulamaları | F1–F7 | 1 Geçti (`F3`), 5 Bulgu (`F1, F2, F4, F5, F7`), 1 Yapılamadı (`F6`) | 6 / 7 Geçti (`F1, F2, F4, F5` düzeltildi, `F6` otomatik testle doğrulandı; `F7` için tasarım kararı alındı) |
| Boş Sonuçlar | E1–E6 | 4 Geçti, 2 Yapılamadı (`E5, E6`) | 6 / 6 Geçti (`E5, E6` otomatik testle doğrulandı) |
| Yönlendirme ve Yetki | Y1–Y5 | 4 Geçti (`Y5` notlu), 1 Kaldı (`Y2`) | 5 / 5 Geçti (`Y2` düzeltildi) |

---

## 3. Giderilen Öncelikli Hatalar ve Alınan Kararlar

| Kod | Tespit Edilen Sorun | Uygulanan Çözüm / Karar | Durum |
| :--- | :--- | :--- | :--- |
| **Y2** | Yetkisiz `/Yonetim/...` erişiminde varsayılan İngilizce `AccessDenied` sayfasına `?ReturnUrl=%2FYonetim%2F...` ile yönlendirme yapılıyordu. | Türkçe `/ErisimReddedildi` (HTTP `403`) sayfası eklendi; `Program.cs` içinde `ConfigureApplicationCookie` ile temiz yönlendirme ve `/api` için doğrudan `403` yanıtı yapılandırıldı; `_Layout.cshtml` rol kontrolü sıkılaştırıldı. | Giderildi |
| **F1** | `/Yonetim/FirsatEkle` formu boş gönderildiğinde `SonBasvuruTarihi` varsayılan 14 gün sonrasıyla dolu geldiği için uyarı çıkmıyordu. | `FirsatEkleModel` varsayılan tarihi kaldırıldı; tarih boş gönderildiğinde istemci ve sunucu tarafında `"Son başvuru tarihi zorunludur."` uyarısı eklendi. | Giderildi |
| **F2** | Geçmiş `SonBasvuruTarihi` uyarısı diğer alanlar boşken görünmüyordu (`IValidatableObject` diğer kurallardan sonra çalışıyordu). | `FirsatEkle` ve `FirsatDuzenle` formlarına istemci `min` + `data-msg-min` kontrolü ve sunucu tarafı doğrudan geçmiş tarih kontrolü eklendi. | Giderildi |
| **F4, F5** | `FirsatEkle`, `FirsatDuzenle` ve `Profil` formlarında AGNO ve doğrulama uyarıları İngilizce çıkıyordu. | `_ValidationScriptsPartial.cshtml` içine Türkçe jQuery Validation mesajları, `Program.cs` içine Türkçe `ModelBindingMessageProvider` mesajları eklendi; AGNO alanlarındaki çakışan `min`/`max` nitelikleri temizlendi. | Giderildi |
| **L3** | `/KontrolListesi/{firsatId}` satırlarında işaretleme yalnızca onay kutusu (`checkbox`) ile yapılıyordu, ayrıca bir buton bulunmuyordu. | Onay kutusu işaretlendiğinde değişiklik anında kaydedildiği için ek bir butonun arayüzde gereksiz olacağına karar verilerek mevcut sade tasarım korundu. | Tasarım Kararı / Geçti |
| **B4, F6, E5, E6** | F12 manipülasyonu veya canlı veritabanındaki kayıtları silme riski nedeniyle manuel olarak denenemedi. | `Hafta9SenaryoTests.cs` içinde bellek içi veritabanı kullanılarak tüm senaryolar otomatik testle doğrulandı. | Doğrulandı |
| **F7** | ASP.NET Core Identity varsayılan `Login` ve `Register` sayfaları İngilizce görünüyordu. | Proje kapsamı ve zaman planı doğrultusunda Identity'nin yerleşik varsayılan sayfalarının korunmasına karar verildi. | Kapsam Dışı / Not Edildi |
| **Y5** | Gönderim öncesi form doldurulurken `F5` yapıldığında alanlar sıfırlanıyor; gönderim sonrası `F5`'te mükerrer gönderim oluşmuyor. | Tarayıcının standart davranışıdır; Post-Redirect-Get (PRG) deseni doğru çalışmaktadır. | Geçti |