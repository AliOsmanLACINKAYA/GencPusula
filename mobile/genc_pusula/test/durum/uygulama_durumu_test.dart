import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:genc_pusula/cekirdek/durum/uygulama_durumu.dart';

import '../yardimcilar/test_yardimcilari.dart';

void main() {
  setUp(() => FlutterSecureStorage.setMockInitialValues({}));

  test('giris sonrasi token istekte gider ve 401 oturumu kapatir', () async {
    final api = SahteApi((options) async {
      if (options.path == '/api/auth/login') {
        return jsonYanit({
          'token': 'token-1',
          'email': 'ayse@uni.edu.tr',
          'roller': ['Kullanici'],
        }, 200);
      }
      return jsonYanit({'mesaj': 'Oturum gerekli.'}, 401);
    });
    final state = testUygulamaDurumu(api);

    await state.girisYap('ayse@uni.edu.tr', '123456');
    await expectLater(state.firsatlariAra(), throwsA(isA<ApiHatasi>()));

    expect(api.istekler.last.headers['Authorization'], 'Bearer token-1');
    await pumpEventQueue();
    expect(state.girisYapildi, isFalse);
  });

  test('oturum uygulama yeniden acilinca korunur', () async {
    FlutterSecureStorage.setMockInitialValues({});
    final api = SahteApi((options) async {
      if (options.path == '/api/auth/login') {
        return jsonYanit({
          'token': testToken(roller: ['Kullanici', 'Yonetici']),
          'email': 'ayse@uni.edu.tr',
          'roller': ['Kullanici', 'Yonetici'],
        }, 200);
      }
      return jsonYanit({'mesaj': 'Bulunamadı.'}, 404);
    });

    await testUygulamaDurumu(api).girisYap('ayse@uni.edu.tr', '123456');
    final yeni = testUygulamaDurumu(api);
    await yeni.baslat();

    expect(yeni.girisYapildi, isTrue);
    expect(yeni.email, 'ayse@uni.edu.tr');
    expect(yeni.yoneticiMi, isTrue);
  });

  test('yetkisiz islemde 403 mesaji gosterilir', () async {
    final api = SahteApi((_) async => jsonYanit(null, 403));
    final state = testUygulamaDurumu(api);

    await expectLater(
      state.firsatEkle({'baslik': 'Deneme'}),
      throwsA(
        isA<ApiHatasi>().having(
          (e) => e.mesaj,
          'mesaj',
          'Bu işlem için yetkiniz yok.',
        ),
      ),
    );
  });

  test('dogrulama hatalari ilk alan mesajiyla aktarilir', () async {
    final api = SahteApi(
      (_) async => jsonYanit({
        'kod': 'DogrulamaHatasi',
        'errors': {
          'Baslik': ['Başlık zorunludur.'],
        },
      }, 400),
    );
    final state = testUygulamaDurumu(api);

    await expectLater(
      state.firsatEkle({'baslik': ''}),
      throwsA(
        isA<ApiHatasi>()
            .having((e) => e.mesaj, 'mesaj', 'Başlık zorunludur.')
            .having((e) => e.kod, 'kod', 'DogrulamaHatasi'),
      ),
    );
  });

  test('firsat ekleme, guncelleme, onaylama ve silme calisir', () async {
    final kayit = firsatJson(id: 7, baslik: 'Yeni');
    final api = SahteApi((options) async {
      final govde = options.data as Map<String, dynamic>?;
      switch ('${options.method} ${options.path}') {
        case 'POST /api/firsatlar':
          kayit['baslik'] = govde!['baslik'];
          return jsonYanit(kayit, 201);
        case 'PUT /api/firsatlar/7':
          kayit['baslik'] = govde!['baslik'];
          return jsonYanit(kayit, 200);
        case 'PATCH /api/firsatlar/7/onay':
          kayit['onayDurumu'] = govde!['onayDurumu'];
          return jsonYanit(kayit, 200);
        case 'DELETE /api/firsatlar/7':
          return jsonYanit(null, 204);
      }
      return jsonYanit({'mesaj': 'Bulunamadı.'}, 404);
    });
    final state = testUygulamaDurumu(api);

    expect((await state.firsatEkle({'baslik': 'Deneme'})).baslik, 'Deneme');
    expect(
      (await state.firsatGuncelle(7, {'baslik': 'Güncel'})).baslik,
      'Güncel',
    );
    expect((await state.firsatOnayla(7, 'Onaylı')).onayDurumu, 'Onaylı');
    await state.firsatSil(7);

    expect(api.istekler.map((e) => '${e.method} ${e.path}'), [
      'POST /api/firsatlar',
      'PUT /api/firsatlar/7',
      'PATCH /api/firsatlar/7/onay',
      'DELETE /api/firsatlar/7',
    ]);
  });
}
