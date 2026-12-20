import 'package:flutter/material.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:genc_pusula/core/app_state.dart';
import 'package:genc_pusula/features/auth/login_screen.dart';

import 'test_helpers.dart';

void main() {
  setUp(() => FlutterSecureStorage.setMockInitialValues({}));
  tearDown(() => appState = AppState());

  testWidgets('bos ve gecersiz girislerde dogrulama mesajlari gorunur', (
    tester,
  ) async {
    appState = testAppState(SahteApi((_) async => jsonYanit({}, 200)));
    await tester.pumpWidget(const MaterialApp(home: LoginScreen()));

    await tester.tap(find.widgetWithText(FilledButton, 'Giriş yap'));
    await tester.pump();

    expect(find.text('E-posta gerekli'), findsOneWidget);
    expect(find.text('Parola gerekli'), findsOneWidget);

    await tester.enterText(find.byType(TextFormField).at(0), 'gecersiz');
    await tester.enterText(find.byType(TextFormField).at(1), '123');
    await tester.tap(find.widgetWithText(FilledButton, 'Giriş yap'));
    await tester.pump();

    expect(find.text('Geçerli bir e-posta gir'), findsOneWidget);
    expect(find.text('Parola en az 6 karakter olmalı'), findsOneWidget);
  });

  testWidgets('gecerli bilgilerle giris oturumu acar', (tester) async {
    final api = SahteApi((options) async {
      if (options.path == '/api/auth/login') {
        return jsonYanit({
          'token': 'token-1',
          'email': 'ayse@uni.edu.tr',
          'roller': ['Kullanici'],
        }, 200);
      }
      return jsonYanit({}, 404);
    });
    appState = testAppState(api);

    await tester.pumpWidget(const MaterialApp(home: LoginScreen()));
    await tester.enterText(find.byType(TextFormField).at(0), 'ayse@uni.edu.tr');
    await tester.enterText(find.byType(TextFormField).at(1), '123456');
    await tester.tap(find.widgetWithText(FilledButton, 'Giriş yap'));
    await tester.pumpAndSettle();

    expect(appState.girisYapildi, isTrue);
    expect(appState.email, 'ayse@uni.edu.tr');
  });
}
