import 'package:flutter/material.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:genc_pusula/core/app_state.dart';
import 'package:genc_pusula/features/home/home_screen.dart';

import 'test_helpers.dart';

void main() {
  setUp(() => FlutterSecureStorage.setMockInitialValues({}));
  tearDown(() => appState = AppState());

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
    appState = testAppState(api);

    await tester.pumpWidget(const MaterialApp(home: HomeScreen()));
    await tester.pumpAndSettle();

    expect(find.text('Burs'), findsOneWidget);
    expect(find.text('Staj'), findsOneWidget);
    expect(find.text('2 fırsat'), findsOneWidget);
    expect(find.text('15.12.2026'), findsNWidgets(2));
  });

  testWidgets('bos sonucta bos durum gosterilir', (tester) async {
    final api = SahteApi((options) async {
      if (options.path == '/api/firsatlar/ara') {
        return jsonYanit(sayfaYaniti([]), 200);
      }
      return jsonYanit([], 200);
    });
    appState = testAppState(api);

    await tester.pumpWidget(const MaterialApp(home: HomeScreen()));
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
    appState = testAppState(api);

    await tester.pumpWidget(const MaterialApp(home: HomeScreen()));
    await tester.pumpAndSettle();

    expect(find.text('Fırsatlar yüklenemedi'), findsOneWidget);
    expect(find.text('Sunucu hatası.'), findsOneWidget);

    await tester.tap(find.text('Tekrar dene'));
    await tester.pumpAndSettle();

    expect(find.text('Staj'), findsOneWidget);
    expect(find.text('Fırsatlar yüklenemedi'), findsNothing);
  });
}
