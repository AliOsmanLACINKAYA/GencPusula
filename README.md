# Genç Pusula

Üniversite öğrencileri için burs, staj, yarışma ve etkinlik fırsatlarını tek merkezde toplayan web ve mobil portal. Öğrenciler profillerine göre ilan uygunluğunu görüntüler, ilgilendikleri fırsatları kaydeder, başvuru durumlarını ve hazırlık kontrol listelerini takip eder; yönetici rolündeki kullanıcılar ilanları ve onay kuyruğunu panelden veya API üzerinden yönetir.

<sup>Proje Anlatımları Google Drive Bağlantısı: https://drive.google.com/drive/folders/1SQFRD--oD7BQfMXgecNUBuDJUZLLhb4H?usp=sharing</sup>

## Depo Yapısı

```text
GencPusula/
├── api/
│   ├── GencPusula.slnx          .NET çözüm dosyası
│   ├── dotnet-tools.json        yerel araç manifestosu (dotnet-ef sürümünü sabitler)
│   ├── GencPusula.Web/          ASP.NET Core Razor Pages + Web API projesi
│   └── GencPusula.Web.Tests/    xUnit birim ve entegrasyon test projesi
├── mobile/genc_pusula/          Flutter mobil uygulaması
├── scripts/                     kurulum betikleri (setup.sh, setup.ps1, setup-db.sql)
├── docs/                        test sonuçları ve proje dokümantasyonu
├── .gitignore
├── README.md
└── LICENSE
```

`api/` klasörü .NET backend ve web arayüzünü, `mobile/` klasörü Flutter uygulamasını barındırır. Mobil uygulama verilere yalnızca Web API üzerinden erişir, veritabanına doğrudan bağlanmaz.

## Kullanılan Teknolojiler

| Katman | Teknoloji |
| :--- | :--- |
| Backend & Web | .NET 10 (LTS), ASP.NET Core, Razor Pages, Web API |
| Kimlik Doğrulama | ASP.NET Core Identity (Web çerezi) + JWT Bearer (API / Mobil) |
| Veritabanı | PostgreSQL 16 veya üzeri |
| Veri Erişimi | Entity Framework Core 10, Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3 |
| API Dokümantasyonu | Swagger / OpenAPI (Swashbuckle.AspNetCore 11.0.1, `/swagger`) |
| Test | xUnit, EF Core InMemory (`GencPusula.Web.Tests`) |
| Mobil | Flutter (Dart) |

## Proje Klasör Düzeni

### `api/GencPusula.Web/`

| Yol | Görev |
| :--- | :--- |
| `Pages/` | Öğrenci ve genel web sayfaları (`Index`, `Firsatlar`, `FirsatDetay`, `KayitliFirsatlar`, `KontrolListesi`, `Profil`, `ErisimReddedildi`, `Privacy`, `Error`). |
| `Pages/Yonetim/` | Yalnızca `Yonetici` rolüne açık yönetim ekranları (`Firsatlar`, `FirsatEkle`, `FirsatDuzenle`, `FirsatOnay`). |
| `Areas/Identity/` | ASP.NET Core Identity paylaşılan yerleşim yapılandırması. |
| `Controllers/Api/` | REST Web API denetleyicileri (`Auth`, `Firsatlar`, `Kategoriler`, `KayitliFirsatlar`, `Profil`, `Kaynaklar`). |
| `Data/` | `ApplicationDbContext`, `KategoriListesi`, `Migrations/` ve başlangıç verileri (`Seed/`). |
| `Models/` | Veritabanı varlıkları ve durum kuralları (`Firsat`, `Kategori`, `KullaniciProfili`, `BasvuruKaydi`, `KontrolListesiMaddesi`, `KullaniciKontrolMaddesi`, `OnayDurumlari`, `BasvuruDurumlari`, `GuncellikDurumu`, `Roller`). |
| `Services/` | İş kuralları (`UygunlukKurallari`, `KontrolListesiKurallari`, `ProfilKurallari`, `ProfilKayitServisi`, `KaynakImportServisi`) ve `Kaynaklar/` altında dış veri adaptörleri. |
| `wwwroot/` | Statik dosyalar (`css`, `js`, Bootstrap ve jQuery doğrulama kütüphaneleri). |
| `Program.cs` | Servis kayıtları, Identity/JWT yapılandırması, rol/seed başlangıcı ve ara katman sırası. |
| `appsettings.json` | Ortama bağlı olmayan ayarlar (gizli bilgiler `dotnet user-secrets` ile tutulur). |

### `mobile/genc_pusula/lib/`

| Yol | Görev |
| :--- | :--- |
| `core/` | Yapılandırma, yönlendirme (`router`), tema, durum yönetimi (`app_state`) ve ortak bileşenler (`widgets`). |
| `features/` | Özellik ekranları (`auth`, `home`, `detail`, `saved`, `profile`, `admin`). |
| `shared/models/` | API yanıtlarının Dart model karşılıkları. |

### `docs/`

Test raporları ve proje notları yer alır (ör. `docs/hafta-09-test-sonuclari.md`).

---

## Kurulum Adımları

**Ön koşullar:** .NET 10 SDK, PostgreSQL 16 veya üzeri. Linux/macOS ortamında `openssl` gereklidir; Windows'ta kurulum betiği JWT anahtarını kendisi üretir.

Ön kontrol:
```bash
dotnet --list-sdks   # 10.x görünmeli
pg_isready           # "accepting connections" dönmeli
```

### Hızlı Kurulum (Önerilen)

```bash
git clone https://github.com/AliOsmanLACINKAYA/GencPusula.git
cd GencPusula

# Linux / macOS:
chmod +x scripts/setup.sh
./scripts/setup.sh "DB_PAROLASI"

# Windows (PowerShell):
.\scripts\setup.ps1 -DbPassword "DB_PAROLASI"
```

Kurulum betiği sırasıyla yerel `dotnet-ef` aracını geri yükler, `gencpusula` veritabanını ve `gencpusula_app` kullanıcısını oluşturur, `ConnectionStrings:DefaultConnection` ile `Jwt:Key` değerlerini `user-secrets` deposuna yazar ve EF Core migration'larını uygular.

* Parolada `;`, `'` ve (PowerShell'de) `$` karakterleri kullanılmamalıdır.
* Windows'ta betik çalıştırma izni kapalıysa şu komutla çalıştırabilirsiniz:
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\scripts\setup.ps1 -DbPassword "DB_PAROLASI"
  ```
* `psql` komutu PATH içinde değilse `scripts/setup-db.sql` dosyasını pgAdmin üzerinden çalıştırabilirsiniz.

### Yönetici Hesabını Tanımlama (İsteğe Bağlı ama Önerilen)

Uygulama açılışında başlangıç yönetici hesabının otomatik oluşturulması için `api/GencPusula.Web` klasöründe şu iki gizli ayarı tanımlayın:

```bash
cd api/GencPusula.Web
dotnet user-secrets set "Seed:AdminEmail" "yonetici@gencpusula.com"
dotnet user-secrets set "Seed:AdminPassword" "Yonetici123!"
```

Bu ayarlar tanımlandığında uygulama ilk çalıştırıldığında yönetici kullanıcısı oluşturulur ve `Yonetici` rolüne atanır. Ayrıca başlangıçta `Burs`, `Staj`, `Etkinlik`, `Yarisma` kategorileri, tablo boşsa 16 örnek fırsat kaydı (`FirsatSeeder`) ve bu fırsatlara ait kontrol listesi maddeleri (`KontrolListesiSeeder`) otomatik olarak eklenir.

### Elle Kurulum (Adım Adım)

1. **Depoyu indirin ve EF Core aracını geri yükleyin:**
   ```bash
   git clone https://github.com/AliOsmanLACINKAYA/GencPusula.git
   cd GencPusula/api
   dotnet tool restore
   dotnet tool list
   ```
2. **Veritabanı ve uygulama kullanıcısını oluşturun:**
   ```sql
   CREATE DATABASE gencpusula;
   CREATE USER gencpusula_app WITH PASSWORD 'DB_PAROLASI';
   GRANT ALL PRIVILEGES ON DATABASE gencpusula TO gencpusula_app;
   -- gencpusula veritabanına bağlandıktan sonra:
   GRANT ALL ON SCHEMA public TO gencpusula_app;
   ```
   Aynı işlem `scripts/setup-db.sql` ile tek seferde yapılabilir:
   ```bash
   psql -U postgres -v db_password='DB_PAROLASI' -f scripts/setup-db.sql
   ```
3. **Gizli ayarları (`user-secrets`) tanımlayın (`api/GencPusula.Web` içinden):**
   ```bash
   cd api/GencPusula.Web
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=gencpusula;Username=gencpusula_app;Password=DB_PAROLASI"
   dotnet user-secrets set "Jwt:Key" "EN_AZ_32_KARAKTERLIK_GUCLU_RASTGELE_ANAHTAR"
   dotnet user-secrets set "Seed:AdminEmail" "yonetici@gencpusula.com"
   dotnet user-secrets set "Seed:AdminPassword" "Yonetici123!"
   dotnet user-secrets list
   ```
4. **Veritabanı şemasını kurun:**
   ```bash
   dotnet ef database update
   ```
5. **Uygulamayı çalıştırın:**
   ```bash
   dotnet run
   ```
   Varsayılan yerel adresler (`launchSettings.json`):
   * HTTPS: `https://localhost:7152`
   * HTTP: `http://localhost:5017`

### Testleri Çalıştırma

```bash
# Backend / Web otomatik testleri (xUnit)
cd api
dotnet test

# Mobil testler (Flutter)
cd mobile/genc_pusula
flutter test
```

### Kurulum Sorun Giderme

| Belirti | Sebep | Çözüm |
| :--- | :--- | :--- |
| `28P01 password authentication failed` | PostgreSQL kullanıcısı ile `user-secrets` parolası farklı | `ALTER USER gencpusula_app WITH PASSWORD 'YENI_PAROLA';` çalıştırıp `user-secrets` değerini güncelleyin |
| `permission denied for schema public` | `public` şeması yetkisi verilmemiş | `gencpusula` veritabanında `GRANT ALL ON SCHEMA public TO gencpusula_app;` çalıştırın |
| `dotnet-ef does not exist` | Yerel araç geri yüklenmemiş | `api/` klasöründe `dotnet tool restore` çalıştırın |
| `ConnectionStrings:DefaultConnection tanimli degil` | Gizli ayar yazılmamış | `api/GencPusula.Web` içinden `dotnet user-secrets set ...` komutlarını uygulayın |
| `Jwt:Key tanimli degil veya 32 karakterden kisa` | JWT anahtarı eksik veya kısa | En az 32 karakterlik bir `Jwt:Key` değeri tanımlayın |

---

## Swagger Kullanımı

Uygulama çalışırken OpenAPI / Swagger arayüzü şu adreslerde açılır:
* `https://localhost:7152/swagger`
* `http://localhost:5017/swagger`

### Swagger Üzerinden JWT ile Yetkilendirme

Korumalı uçları test etmek için şu adımları izleyin:

1. **`Auth`** bölümünde **`POST /api/auth/login`** (veya yeni hesap için **`POST /api/auth/register`**) satırını açıp **Try it out** butonuna tıklayın.
2. İstek gövdesine hesap bilgilerini yazıp **Execute** butonuna basın:
   ```json
   {
     "email": "yonetici@gencpusula.com",
     "parola": "Yonetici123!"
   }
   ```
3. Dönen JSON yanıtındaki **`token`** değerini (tırnak işaretleri olmadan) kopyalayın.
4. Swagger sayfasının sağ üstündeki **Authorize** butonuna tıklayın, açılan `Bearer` alanına yalnızca kopyaladığınız token metnini yapıştırıp **Authorize** ve **Close** butonlarına basın *(Swagger UI `Bearer ` önekini başlığa otomatik ekler)*.
5. Artık kilit simgesi kapalı görünür ve yetki gerektiren tüm `GET`, `POST`, `PUT`, `PATCH`, `DELETE` uçları doğrudan Swagger'dan denenebilir.

> **Not:** `PATCH /api/firsatlar/{id}/onay` ve `POST /api/kaynaklar/cek` uçları hem JWT `Bearer` token'ını hem de web arayüzünde açılmış yönetici oturum çerezini (`Identity.Application`) kabul eder.

---

## API Uç Noktaları

Tüm korumalı API uçları kimlik doğrulama yoksa `401 Unauthorized`, rol yetersizse `403 Forbidden` döner.

### Kimlik Doğrulama (`/api/auth`)

| Metot | Yol | Yetki | Açıklama |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Herkese açık | Yeni `Kullanici` hesabı oluşturur ve JWT token döner (`201`). |
| `POST` | `/api/auth/login` | Herkese açık | E-posta ve parola doğrular, 7 gün geçerli JWT token döner (`200`). |

### Fırsatlar (`/api/firsatlar`)

| Metot | Yol | Yetki | Açıklama |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/firsatlar` | `Bearer` | Fırsatları son başvuru tarihine göre listeler. Öğrenci yalnızca `Onaylı` kayıtları görür; yönetici `?onayDurumu=` ile filtreleyebilir. |
| `GET` | `/api/firsatlar/ara` | `Bearer` | Türkçe karakter duyarsız arama ve sayfalama (`kategori`, `sehir`, `arama`, `onayDurumu`, `sayfa`, `sayfaBoyutu`). |
| `GET` | `/api/firsatlar/{id}` | `Bearer` | Fırsat detayını ve kullanıcının profiline göre uygunluk sonucunu döner. |
| `POST` | `/api/firsatlar` | `Bearer` (`Yonetici`) | Yeni fırsat ilanı ekler (`201 Created`). |
| `PUT` | `/api/firsatlar/{id}` | `Bearer` (`Yonetici`) | Mevcut fırsatın bilgilerini ve şartlarını günceller, `SonKontrolTarihi` alanını yeniler (`200 OK` / `404`). |
| `DELETE` | `/api/firsatlar/{id}` | `Bearer` (`Yonetici`) | Belirtilen fırsatı siler (`204 No Content` / `404`). |
| `PATCH` | `/api/firsatlar/{id}/onay` | `Bearer` veya Web Oturumu (`Yonetici`) | Fırsatın onay durumunu (`Onaylı`, `Onay Bekliyor`, `Reddedildi`) günceller (`200 OK`). |

### Kategoriler, Profil, Kayıtlı Fırsatlar ve Kaynaklar

| Metot | Yol | Yetki | Açıklama |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/kategoriler` | `Bearer` | Sistemdeki fırsat kategorilerini listeler (`Burs`, `Staj`, `Etkinlik`, `Yarisma`). |
| `GET` | `/api/profil` | `Bearer` | Giriş yapan kullanıcının profil bilgilerini ve eksik alanlarını getirir. |
| `PUT` | `/api/profil` | `Bearer` | Giriş yapan kullanıcının profilini oluşturur veya günceller (`200 OK`). |
| `GET` | `/api/kayitli-firsatlar` | `Bearer` | Kullanıcının kaydettiği fırsatları listeler. |
| `POST` | `/api/kayitli-firsatlar` | `Bearer` | Fırsatı kullanıcının kayıtlı listesine ekler (`201 Created`; profil yoksa veya kayıt mevcutsa `409 Conflict`). |
| `PATCH` | `/api/kayitli-firsatlar/{id}` | `Bearer` | Kayıtlı fırsatın başvuru durumunu (`İlgileniyorum`, `Hazırlanıyorum`, `Başvurdum`) ve kişisel notunu (en fazla 1000 karakter) günceller (`200 OK`). |
| `DELETE` | `/api/kayitli-firsatlar/{id}` | `Bearer` | Kaydı kullanıcının kayıtlı listesinden çıkarır (`204 No Content`). |
| `POST` | `/api/kaynaklar/cek` | `Bearer` veya Web Oturumu (`Yonetici`) | Tüm dış kaynak adaptörlerini çalıştırır; yeni adayları `Onay Bekliyor` kuyruğuna ekler, mevcut URL'leri tekilleştirir. |

### Örnek `PUT` / `PATCH` / `DELETE` İstek Gövdeleri

**Fırsat Güncelleme — `PUT /api/firsatlar/{id}` (`Yonetici`)**
```json
{
  "firsatTuru": "Burs",
  "baslik": "Güncellenmiş Lisans Başarı Bursu",
  "aciklama": "Mühendislik öğrencileri için güncel burs duyurusu.",
  "sonBasvuruTarihi": "2027-06-30T00:00:00Z",
  "sehir": "Ankara",
  "kaynakBaglantisi": "https://tubitak.gov.tr/",
  "gerekliBolum": "Bilgisayar Mühendisliği, Yazılım Mühendisliği",
  "gerekliSinif": "2. Sınıf, 3. Sınıf, 4. Sınıf",
  "minNotOrtalamasi": 2.75,
  "gerekliDilSeviyesi": "B1"
}
```

**Onay Durumu Güncelleme — `PATCH /api/firsatlar/{id}/onay` (`Yonetici`)**
```json
{
  "onayDurumu": "Onaylı"
}
```

**Fırsat Silme — `DELETE /api/firsatlar/{id}` (`Yonetici`)**
* Gövde gerektirmez; başarı durumunda `204 No Content` döner.

**Profil Oluşturma / Güncelleme — `PUT /api/profil`**
```json
{
  "adSoyad": "Örnek Öğrenci",
  "bolum": "Bilgisayar Mühendisliği",
  "sinif": "3. Sınıf",
  "ilgiAlanlari": "Web Geliştirme, Yapay Zeka",
  "tercihEdilenTurler": "Burs, Staj",
  "sehir": "Ankara",
  "genelNotOrtalamasi": 3.25,
  "yabanciDilSeviyesi": "B2 - Orta Üstü"
}
```

**Kayıtlı Fırsat Durum ve Not Güncelleme — `PATCH /api/kayitli-firsatlar/{id}`**
```json
{
  "basvuruDurumu": "Hazırlanıyorum",
  "kisiselNotlar": "Transkript ve referans mektubu hazırlandı."
}
```

---

## Veri Kaynakları ve Atıf Notları

Proje, yönetici tarafından `POST /api/kaynaklar/cek` ucu tetiklendiğinde `KaynakImportServisi` üzerinden aşağıdaki **17 herkese açık veri kaynağından** ilan adayları çeker:

| Kategori | Kaynak | Adaptör | Veri Yöntemi | Kaynak Adresi |
| :--- | :--- | :--- | :--- | :--- |
| **Burs** | TÜBİTAK | `TubitakRssAdaptor` | RSS + detay koşul ayrıştırma | `https://tubitak.gov.tr/tr/rss.xml` |
| **Burs** | Türk Eğitim Vakfı (TEV) | `TevAdaptor` | HTML duyuru ayrıştırma | `https://www.tev.org.tr/duyurular` |
| **Staj** | Eleman.net | `JsonLdAdaptor.Eleman` | JSON-LD (`JobPosting`) | `https://www.eleman.net/is-ilanlari/stajyer` |
| **Staj** | Yenibiriş | `JsonLdAdaptor.Yenibiris` | JSON-LD (`JobPosting`) | `https://www.yenibiris.com/is-ilanlari/staj` |
| **Staj** | Youthall | `JsonLdAdaptor.Youthall` | Sitemap + JSON-LD (`JobPosting`) | `https://www.youthall.com/sitemap.tr-jobs.xml` |
| **Staj** | Trendyol & Peak Games (Lever) | `LeverAdaptor` | Herkese açık Lever JSON API | `https://api.lever.co/v0/postings/{sirket}?mode=json` |
| **Staj** | Dream Games (Greenhouse) | `GreenhouseAdaptor` | Herkese açık Greenhouse JSON API | `https://boards-api.greenhouse.io/v1/boards/{pano}/jobs?content=true` |
| **Yarışma** | TEKNOFEST | `TeknofestHtmlAdaptor` | HTML ayrıştırma | `https://www.teknofest.org/tr/yarismalar/` |
| **Yarışma** | Devpost | `DevpostAdaptor` | Herkese açık JSON API | `https://devpost.com/api/hackathons.json?status=open` |
| **Yarışma** | Devfolio | `DevfolioAdaptor` | `__NEXT_DATA__` JSON ayrıştırma | `https://devfolio.co/hackathons` |
| **Etkinlik** | Devlet Tiyatroları | `JsonLdAdaptor.DevletTiyatrolari` | Sitemap + JSON-LD (`TheaterEvent`) | `https://devtiyatro.gov.tr/plays-sitemap.xml` |
| **Etkinlik** | etkinlik.io | `JsonLdAdaptor.EtkinlikIo` | Sitemap + JSON-LD (`Event`) | `https://etkinlik.io/sitemap/etkinlikler` |
| **Etkinlik** | Kültür İstanbul (İBB) | `KulturIstanbulAdaptor` | WordPress REST API + JSON-LD (`Event`) | `https://kultur.istanbul/wp-json/wp/v2/event_listing` |
| **Etkinlik** | Bursa Büyükşehir Belediyesi | `BursaAdaptor` | HTML etkinlik duyuruları | `https://www.bursa.bel.tr/` |
| **Etkinlik** | Biletix | `BiletixAdaptor` | Etkinlik sitemap ayrıştırma | `https://www.biletix.com/wbtxapi/api/v1/siteMap/event` |
| **Etkinlik** | Hacettepe Üniversitesi | `EtkinlikUniAdaptor.Hacettepe` | HTML etkinlik duyuruları | `https://etkinlikler.hacettepe.edu.tr/` |
| **Etkinlik** | Marmara Üniversitesi | `EtkinlikUniAdaptor.Marmara` | HTML etkinlik duyuruları | `https://www.marmara.edu.tr/allevents` |

### Atıf, Doğruluk ve Kullanım İlkeleri

* **Atıf ve yönlendirme:** Çekilen her kayıt, orijinal kurum/platform bağlantısını (`KaynakBaglantisi`) korur ve kullanıcıyı başvuru için doğrudan resmi kaynağa yönlendirir. İçeriklerin tüm hakları ilgili kurum ve platformlara aittir.
* **Moderasyon kuyruğu:** Otomatik çekilen kayıtlar doğrudan öğrencilere gösterilmez; önce `Onay Bekliyor` durumunda kaydedilir ve yalnızca `Yonetici` onayından sonra yayına alınır.
* **Tekilleştirme ve hata toleransı:** Kayıtlar normalize edilmiş kaynak URL'sine göre tekilleştirilir. Bir kaynak erişilemez olduğunda diğer adaptörler etkilenmeden çalışmaya devam eder.
* **Tahmini son başvuru tarihleri:** Lever ve Greenhouse ilanlarında kaynakta son başvuru tarihi bulunmadığı durumlarda, yayım tarihine 45 gün eklenerek tahmini tarih hesaplanır ve bu durum ilan açıklamasında açıkça belirtilir.
* **Örnek başlangıç verileri:** İlk kurulumda veritabanı boşsa `FirsatSeeder` tarafından 16 örnek kayıt eklenir. Demo amaçlı sentetik kayıtlar `https://example.com/?ornek=...` yer tutucu adreslerini kullanır.

---

## Mobil Uygulama (Flutter)

```bash
cd mobile/genc_pusula
flutter pub get
flutter run
```

* API adresi Android emülatöründe `http://10.0.2.2:5017`, fiziksel cihazda ise bilgisayarın yerel ağ IP adresi (`http://<yerel-ip>:5017`) olarak ayarlanmalıdır (`localhost` mobil cihazın kendisini işaret eder).
* Mobil istemci korumalı isteklerde `Authorization: Bearer <token>` başlığını kullanır.

## Roller ve Gizli Bilgi Politikası

| Rol | Yetkiler |
| :--- | :--- |
| `Yonetici` | Fırsat ekleme, düzenleme, silme, onaylama/reddetme, dış kaynaklardan veri çekme, tüm onay durumlarını görüntüleme |
| `Kullanici` | Onaylı fırsatları listeleme/arama, profil oluşturma ve uygunluk görme, fırsat kaydetme, başvuru durumu/not ve kontrol listesi takibi |

Veritabanı bağlantı dizesi, parolalar, `Jwt:Key` ve `Seed:AdminPassword` değerleri hiçbir zaman depoya eklenmez; geliştirme ortamında `dotnet user-secrets`, üretim ortamında ortam değişkenleri kullanılır.