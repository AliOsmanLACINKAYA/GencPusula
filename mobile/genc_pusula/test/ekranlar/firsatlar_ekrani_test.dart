import 'package:flutter/material.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:genc_pusula/cekirdek/durum/uygulama_durumu.dart';
import 'package:genc_pusula/ozellikler/firsatlar/firsatlar_ekrani.dart';

import '../yardimcilar/test_yardimcilari.dart';

void main() {
  setUp(() => FlutterSecureStorage.setMockInitialValues({}));
  tearDown(() => uygulamaDurumu = UygulamaDurumu());

  testWidgets('firsat listesi kartlari ve sayiyi gosterir', (tester) async {
    final api = SahteApi((options) async {
      if (options.path == '/api/firsatlar/ara') {
        return jsonYanit(
          sayfaYaniti([
            firsatJson(id: 1, baslik: 'Burs', sehir: 'Ankara'),
            firsatJson(id: 2, baslik: 'Staj', sehir: 'İstanbul'),
          ]),
          200,
        );
      }
      return jsonYanit([], 200);
    });
    uygulamaDurumu = testUygulamaDurumu(api);

    await tester.pumpWidget(const MaterialApp(home: FirsatlarEkrani()));
    await tester.pumpAndSettle();

    expect(find.text('Burs'), findsOneWidget);
    expect(find.text('Staj'), findsOneWidget);
    expect(find.text('2 fırsat'), findsOneWidget);
    expect(find.text('15.12.2026'), findsNWidgets(2));
  });

  testWidgets('profil adi varsa adiyla selamlar', (tester) async {
    final api = SahteApi((options) async {
      if (options.path == '/api/firsatlar/ara') {
        return jsonYanit(sayfaYaniti([]), 200);
      }
      if (options.path == '/api/kayitli-firsatlar') {
        return jsonYanit([], 200);
      }
      if (options.path == '/api/profil') {
        return jsonYanit({
          'profilVar': true,
          'ad': 'Ayşe',
          'soyad': 'Yılmaz',
        }, 200);
      }
      return jsonYanit({}, 404);
    });
    uygulamaDurumu = testUygulamaDurumu(api);

    await tester.pumpWidget(const MaterialApp(home: FirsatlarEkrani()));
    await tester.pumpAndSettle();

    expect(find.text('Merhaba, Ayşe Yılmaz 👋'), findsOneWidget);
  });

  testWidgets('profil adi yoksa e-postayla selamlar', (tester) async {
    final api = SahteApi((options) async {
      if (options.path == '/api/firsatlar/ara') {
        return jsonYanit(sayfaYaniti([]), 200);
      }
      if (options.path == '/api/kayitli-firsatlar') {
        return jsonYanit([], 200);
      }
      if (options.path == '/api/profil') {
        return jsonYanit({'profilVar': true, 'ad': '', 'soyad': ''}, 200);
      }
      return jsonYanit({}, 404);
    });
    final durum = testUygulamaDurumu(api);
    durum.email = 'ayse@uni.edu.tr';
    uygulamaDurumu = durum;

    await tester.pumpWidget(const MaterialApp(home: FirsatlarEkrani()));
    await tester.pumpAndSettle();

    expect(find.text('Merhaba, ayse@uni.edu.tr 👋'), findsOneWidget);
  });

  testWidgets('bos sonucta bos durum gosterilir', (tester) async {
    final api = SahteApi((options) async {
      if (options.path == '/api/firsatlar/ara') {
        return jsonYanit(sayfaYaniti([]), 200);
      }
      return jsonYanit([], 200);
    });
    uygulamaDurumu = testUygulamaDurumu(api);

    await tester.pumpWidget(const MaterialApp(home: FirsatlarEkrani()));
    await tester.pumpAndSettle();

    expect(find.text('Sonuç bulunamadı'), findsOneWidget);
    expect(find.text('Temizle'), findsOneWidget);
    expect(find.text('0 fırsat'), findsOneWidget);
  });

  testWidgets('hata durumunda tekrar dene calisir', (tester) async {
    var deneme = 0;
    final api = SahteApi((options) async {
      if (options.path == '/api/firsatlar/ara') {
        deneme++;
        if (deneme == 1) {
          return jsonYanit({'mesaj': 'Sunucu hatası.'}, 500);
        }
        return jsonYanit(sayfaYaniti([firsatJson(baslik: 'Staj')]), 200);
      }
      return jsonYanit([], 200);
    });
    uygulamaDurumu = testUygulamaDurumu(api);

    await tester.pumpWidget(const MaterialApp(home: FirsatlarEkrani()));
    await tester.pumpAndSettle();

    expect(find.text('Fırsatlar yüklenemedi'), findsOneWidget);
    expect(find.text('Sunucu hatası.'), findsOneWidget);

    await tester.tap(find.text('Tekrar dene'));
    await tester.pumpAndSettle();

    expect(find.text('Staj'), findsOneWidget);
    expect(find.text('Fırsatlar yüklenemedi'), findsNothing);
  });
}
