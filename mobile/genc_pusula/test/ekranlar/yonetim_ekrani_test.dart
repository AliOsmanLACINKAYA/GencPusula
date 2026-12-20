import 'package:flutter/material.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:genc_pusula/cekirdek/durum/uygulama_durumu.dart';
import 'package:genc_pusula/ozellikler/yonetim/yonetim_ekrani.dart';

import '../yardimcilar/test_yardimcilari.dart';

void main() {
  setUp(() => FlutterSecureStorage.setMockInitialValues({}));
  tearDown(() => uygulamaDurumu = UygulamaDurumu());

  testWidgets('yonetim ekrani yukleme hatasinda tekrar dene gosterir', (
    tester,
  ) async {
    var deneme = 0;
    final api = SahteApi((options) async {
      if (options.path == '/api/firsatlar') {
        deneme++;
        if (deneme == 1) return jsonYanit({'mesaj': 'Sunucu hatası.'}, 500);
        return jsonYanit([firsatJson(baslik: 'Burs')], 200);
      }
      if (options.path == '/api/kategoriler') {
        return jsonYanit(['Burs'], 200);
      }
      return jsonYanit({}, 404);
    });
    uygulamaDurumu = testUygulamaDurumu(api);
    tester.view.physicalSize = const Size(320, 568);
    tester.view.devicePixelRatio = 1;
    addTearDown(tester.view.resetPhysicalSize);
    addTearDown(tester.view.resetDevicePixelRatio);

    await tester.pumpWidget(const MaterialApp(home: YonetimEkrani()));
    await tester.pumpAndSettle();

    expect(find.text('Fırsatlar yüklenemedi'), findsOneWidget);

    await tester.tap(find.text('Tekrar dene'));
    await tester.pumpAndSettle();

    expect(find.text('Fırsatlar (1)'), findsOneWidget);
    expect(tester.takeException(), isNull);
  });
}
