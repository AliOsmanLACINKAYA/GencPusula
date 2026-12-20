import 'package:flutter/material.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:genc_pusula/core/app_state.dart';
import 'package:genc_pusula/features/admin/admin_screen.dart';

import 'test_helpers.dart';

void main() {
  setUp(() => FlutterSecureStorage.setMockInitialValues({}));
  tearDown(() => appState = AppState());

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
    appState = testAppState(api);
    tester.view.physicalSize = const Size(320, 568);
    tester.view.devicePixelRatio = 1;
    addTearDown(tester.view.resetPhysicalSize);
    addTearDown(tester.view.resetDevicePixelRatio);

    await tester.pumpWidget(const MaterialApp(home: AdminScreen()));
    await tester.pumpAndSettle();

    expect(find.text('Fırsatlar yüklenemedi'), findsOneWidget);

    await tester.tap(find.text('Tekrar dene'));
    await tester.pumpAndSettle();

    expect(find.text('Fırsatlar (1)'), findsOneWidget);
    expect(tester.takeException(), isNull);
  });
}
