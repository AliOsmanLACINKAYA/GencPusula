import 'package:flutter/material.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:genc_pusula/core/app_state.dart';
import 'package:genc_pusula/core/router/router.dart';
import 'package:genc_pusula/features/auth/login_screen.dart';
import 'package:genc_pusula/features/home/home_screen.dart';

import 'test_helpers.dart';

void main() {
  setUp(() => FlutterSecureStorage.setMockInitialValues({}));
  tearDown(() => appState = AppState());

  SahteApi sahteApi() => SahteApi((options) async {
    if (options.path == '/api/firsatlar/ara') {
      return jsonYanit(
        sayfaYaniti([
          for (var i = 1; i <= 4; i++) firsatJson(id: i, baslik: 'Fırsat $i'),
        ]),
        200,
      );
    }
    return jsonYanit([], 200);
  });

  void boyut(WidgetTester tester, Size size) {
    tester.view.physicalSize = size;
    tester.view.devicePixelRatio = 1;
    addTearDown(tester.view.resetPhysicalSize);
    addTearDown(tester.view.resetDevicePixelRatio);
  }

  int kolon(WidgetTester tester) =>
      (tester.widget<GridView>(find.byType(GridView)).gridDelegate
              as SliverGridDelegateWithFixedCrossAxisCount)
          .crossAxisCount;

  testWidgets('firsat listesi ekran boyutuna gore kolonlara ayrilir', (
    tester,
  ) async {
    appState = testAppState(sahteApi());
    boyut(tester, const Size(390, 844));
    await tester.pumpWidget(const MaterialApp(home: HomeScreen()));
    await tester.pumpAndSettle();

    for (final (size, beklenen) in [
      (const Size(390, 844), 1),
      (const Size(1280, 800), 3),
      (const Size(800, 1280), 2),
      (const Size(844, 390), 2),
    ]) {
      tester.view.physicalSize = size;
      await tester.pumpAndSettle();
      expect(kolon(tester), beklenen);
      expect(tester.takeException(), isNull);
    }
  });

  testWidgets('gezinti telefon ve tablette farkli yerlesir', (tester) async {
    FlutterSecureStorage.setMockInitialValues({'genc_pusula_jwt': testToken()});
    appState = testAppState(sahteApi());
    await appState.baslat();
    boyut(tester, const Size(390, 844));
    await tester.pumpWidget(
      MaterialApp.router(routerConfig: createAppRouter(appState)),
    );
    await tester.pumpAndSettle();

    for (final (size, ray) in [
      (const Size(390, 844), false),
      (const Size(1280, 800), true),
      (const Size(800, 1280), true),
      (const Size(844, 390), false),
    ]) {
      tester.view.physicalSize = size;
      await tester.pumpAndSettle();
      expect(find.byType(NavigationRail), ray ? findsOneWidget : findsNothing);
      expect(find.byType(NavigationBar), ray ? findsNothing : findsOneWidget);
      expect(tester.takeException(), isNull);
    }
  });

  testWidgets('giris ekrani farkli boyutlarda tasmaz', (tester) async {
    appState = testAppState(sahteApi());
    boyut(tester, const Size(320, 568));
    await tester.pumpWidget(const MaterialApp(home: LoginScreen()));
    await tester.pumpAndSettle();
    expect(tester.takeException(), isNull);

    for (final size in [const Size(568, 320), const Size(1024, 768)]) {
      tester.view.physicalSize = size;
      await tester.pumpAndSettle();
      expect(tester.takeException(), isNull);
    }
    expect(tester.getSize(find.byType(Card)).width, lessThanOrEqualTo(440));
  });
}
