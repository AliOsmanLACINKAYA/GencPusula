# Genç Pusula

Üniversite öğrencileri için burs, staj, yarışma ve etkinlik fırsatlarını tek yerde toplayan web ve mobil portal. Öğrenciler profillerine göre uygunluk görür, fırsat kaydeder, başvuru durumu ve kontrol listesi takip eder; yöneticiler ilanları ve onay kuyruğunu yönetir.

<sup>Proje anlatımları: https://drive.google.com/drive/folders/1SQFRD--oD7BQfMXgecNUBuDJUZLLhb4H?usp=sharing</sup>

## Teknolojiler

| Katman | Teknoloji |
| :--- | :--- |
| Backend & Web | .NET 10, ASP.NET Core, Razor Pages, Web API |
| Kimlik Doğrulama | ASP.NET Core Identity (web çerezi) + JWT Bearer (API/mobil) |
| Veritabanı | PostgreSQL 16+ |
| Veri Erişimi | Entity Framework Core 10, Npgsql 10.0.4 |
| API Dokümantasyonu | Swagger / OpenAPI (`/swagger`) |
| Test | xUnit, EF Core InMemory |
| Mobil | Flutter 3.47.5 (Dart 3.13.4) |

## Depo Yapısı

```text
GencPusula/
├── api/
│   ├── GencPusula.Web/          ASP.NET Core Razor Pages + Web API
│   └── GencPusula.Web.Tests/    xUnit testleri
├── mobile/genc_pusula/          Flutter uygulaması
├── scripts/                     setup.sh, setup.ps1, setup-db.sql
└── docs/                        test raporları
```

`api/GencPusula.Web/` içinde `Pages/` (web), `Pages/Yonetim/` (yönetici ekranları), `Controllers/Api/` (REST API), `Data/` (`ApplicationDbContext`, migration'lar, kategori seed'i), `Models/`, `Services/` ve `wwwroot/` bulunur. Mobil uygulama verilere yalnızca API üzerinden erişir.

## Kurulum

**Ön koşullar:** .NET 10 SDK, PostgreSQL 16+; Linux/macOS'ta `openssl`; mobil için Flutter.

### Hızlı Kurulum

```bash
git clone https://github.com/AliOsmanLACINKAYA/GencPusula.git
cd GencPusula

# Linux / macOS
chmod +x scripts/setup.sh
./scripts/setup.sh "DB_PAROLASI"

# Windows (PowerShell)
.\scripts\setup.ps1 -DbPassword "DB_PAROLASI"
```

Betik; `dotnet-ef` aracını geri yükler, `gencpusula` veritabanı ve `gencpusula_app` kullanıcısını oluşturur, bağlantı dizesi ve `Jwt:Key` değerlerini `user-secrets`'a yazar, migration'ları uygular. Parolada `;`, `'` ve PowerShell'de `$` kullanmayın.

Windows'ta betik çalışmazsa:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\setup.ps1 -DbPassword "DB_PAROLASI"
```

### Yönetici Hesabı (İsteğe Bağlı)

```bash
cd api/GencPusula.Web
dotnet user-secrets set "Seed:AdminEmail" "yonetici@gencpusula.com"
dotnet user-secrets set "Seed:AdminPassword" "Yonetici123!"
```

İlk çalıştırmada yönetici hesabı oluşturulur ve `Yonetici` rolüne atanır. Açılışta ayrıca `Burs`, `Staj`, `Etkinlik`, `Yarisma` kategorileri eklenir; fırsatlar dış kaynaklardan `POST /api/kaynaklar/cek` ile çekilir.

### Elle Kurulum

```bash
cd api
dotnet tool restore
psql -U postgres -v db_password='DB_PAROLASI' -f ../scripts/setup-db.sql

cd GencPusula.Web
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=gencpusula;Username=gencpusula_app;Password=DB_PAROLASI"
dotnet user-secrets set "Jwt:Key" "EN_AZ_32_KARAKTERLIK_RASTGELE_ANAHTAR"
dotnet ef database update
```

`psql` yoksa `scripts/setup-db.sql` dosyasını pgAdmin ile çalıştırabilirsiniz.

### Çalıştırma ve Testler

```bash
cd api/GencPusula.Web
dotnet run
```

Varsayılan adresler: `https://localhost:7152`, `http://localhost:5017`; Swagger: `/swagger`. Ana adres `/Firsatlar` sayfasına yönlendirilir.

```bash
# Backend testleri
cd api
dotnet test
```

## Mobil Uygulama

Flutter 3.47.5 (Dart 3.13.4) · `mobile/genc_pusula`

```bash
cd mobile/genc_pusula
flutter pub get
flutter run
flutter test
```

API adresi emülatörde `http://10.0.2.2:5017` varsayılandır. Fiziksel cihazda: `flutter run --dart-define=API_BASE_URL=http://<BILGISAYAR_IP>:5017` (API: `dotnet run --urls "http://0.0.0.0:5017"`).

## Kullanım Kılavuzu

1. **Giriş / Kayıt:** E-posta ve parolayla giriş yapın; hesabınız yoksa **Kayıt ol** ile oluşturun.
2. **Fırsatlar:** Kategori, bölge ve arama ile filtreleyin; karta dokunarak detayı ve kaynak bağlantısını açın.
3. **Profil:** Bölüm, sınıf, not ortalaması ve tercihlerinizi girin; uygunluk sonuçları profilinize göre hesaplanır.
4. **Kaydetme:** Fırsat kartındaki kaydet ikonuyla kaydedin; **Kaydedilenler** sekmesinde başvuru durumunu ve uygunluk rozetini, fırsat detayında kontrol listesini takip edin.
5. **Yönetim (Yonetici):** Fırsat ekleyin, düzenleyin, silin ve onay durumunu güncelleyin.

## Ekran Görüntüleri

<table>
<tr>
<td align="center"><img src="docs/ekran-goruntuleri/01-firsatlar.png" width="260"><br>Fırsatlar</td>
<td align="center"><img src="docs/ekran-goruntuleri/02-firsat-detay.png" width="260"><br>Fırsat Detayı</td>
<td align="center"><img src="docs/ekran-goruntuleri/03-kaydedilenler.png" width="260"><br>Kaydedilenler</td>
</tr>
<tr>
<td align="center"><img src="docs/ekran-goruntuleri/04-profil.png" width="260"><br>Profil</td>
<td align="center"><img src="docs/ekran-goruntuleri/05-yonetim.png" width="260"><br>Yönetim</td>
<td align="center"><img src="docs/ekran-goruntuleri/06-firsat-formu.png" width="260"><br>Fırsat Ekleme / Düzenleme</td>
</tr>
</table>

## Swagger Kullanımı

`/swagger` adresini açın:

1. `Auth` altında `POST /api/auth/login` (veya `/register`) endpoint'ini çalıştırıp dönen `token` değerini kopyalayın.
2. Sağ üstteki **Authorize** butonuna token'ı yapıştırıp onaylayın.
3. Korumalı `GET`, `POST`, `PUT`, `PATCH`, `DELETE` uçlarını doğrudan deneyin.

`PATCH /api/firsatlar/{id}/onay` ve `POST /api/kaynaklar/cek` hem JWT Bearer hem web yönetici oturumu çerezini kabul eder. Yetkisiz isteklerde `401`, rol yetersizse `403` döner.

## API Uç Noktaları

| Metot | Yol | Yetki | Açıklama |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Herkese açık | Yeni `Kullanici` hesabı ve JWT token (`201`). |
| `POST` | `/api/auth/login` | Herkese açık | Giriş ve 7 günlük JWT token (`200`). |
| `GET` | `/api/firsatlar` | Bearer | Fırsatları listeler; kullanıcı yalnızca onaylıları, yönetici `?onayDurumu=` ile tümünü görür. |
| `GET` | `/api/firsatlar/ara` | Bearer | Arama/sayfalama (`kategori`, `sehir`, `arama`, `onayDurumu`, `sayfa`, `sayfaBoyutu`). |
| `GET` | `/api/firsatlar/{id}` | Bearer | Detay ve profile göre uygunluk sonucu. |
| `POST` | `/api/firsatlar` | Bearer (`Yonetici`) | Yeni fırsat ekler (`201`). |
| `PUT` | `/api/firsatlar/{id}` | Bearer (`Yonetici`) | Fırsatı günceller, son kontrol tarihini yeniler. |
| `DELETE` | `/api/firsatlar/{id}` | Bearer (`Yonetici`) | Fırsatı siler (`204`). |
| `PATCH` | `/api/firsatlar/{id}/onay` | Bearer veya web (`Yonetici`) | Onay durumunu günceller. |
| `GET` | `/api/firsatlar/sehirler` | Bearer | Fırsatlardaki bölgeleri listeler. |
| `GET` / `PATCH` / `DELETE` | `/api/firsatlar/{id}/kontrol-listesi` | Bearer | Kontrol listesini getirir, madde işaretler (`.../{maddeId}`), sıfırlar. |
| `GET` | `/api/kategoriler` | Bearer | Kategorileri listeler. |
| `GET` / `PUT` | `/api/profil` | Bearer | Profili getirir / oluşturur-günceller. |
| `GET` | `/api/profil/secenekler` | Bearer | Bölüm, şehir ve sınıf listelerini döner. |
| `POST` | `/api/profil/fotografi` | Bearer | Profil fotoğrafı yükler. |
| `GET` / `POST` | `/api/kayitli-firsatlar` | Bearer | Kayıtlı fırsatları listeler / yeni kayıt ekler. |
| `PATCH` / `DELETE` | `/api/kayitli-firsatlar/{id}` | Bearer | Durum-not günceller / kaydı siler. |
| `POST` | `/api/kaynaklar/cek` | Bearer veya web (`Yonetici`) | Dış kaynaklardan adayları çekip onay kuyruğuna ekler. |

## Veri Kaynakları

`POST /api/kaynaklar/cek` çağrısında 17 herkese açık kaynak taranır:

- **Burs:** TÜBİTAK (RSS), TEV (HTML)
- **Staj:** Eleman.net, Yenibiriş, Youthall (JSON-LD), Trendyol ve Peak Games (Lever API), Dream Games (Greenhouse API)
- **Yarışma:** TEKNOFEST (HTML), Devpost (JSON API), Devfolio (JSON)
- **Etkinlik:** Devlet Tiyatroları, etkinlik.io, Kültür İstanbul, Bursa Büyükşehir Belediyesi, Biletix, Hacettepe Üniversitesi, Marmara Üniversitesi

Çekilen kayıtlar önce `Onay Bekliyor` durumunda eklenir, kaynak URL'sine göre tekilleştirilir ve yalnızca yönetici onayından sonra kullanıcılara görünür. Her kayıt orijinal kaynak bağlantısını korur; bir kaynak hata verse bile diğerleri çalışmaya devam eder.

## Roller ve Gizli Bilgiler

| Rol | Yetkiler |
| :--- | :--- |
| `Yonetici` | Fırsat ekleme, düzenleme, silme, onaylama/reddetme, kaynaklardan veri çekme, tüm onay durumlarını görme |
| `Kullanici` | Onaylı fırsatları listeleme/arama, profil, uygunluk, fırsat kaydetme, başvuru durumu/not ve kontrol listesi |

Bağlantı dizesi, parolalar, `Jwt:Key` ve `Seed:AdminPassword` depoya eklenmez; geliştirmede `dotnet user-secrets`, üretimde ortam değişkenleri kullanılır.
