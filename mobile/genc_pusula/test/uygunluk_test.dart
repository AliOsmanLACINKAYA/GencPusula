import 'package:flutter_test/flutter_test.dart';
import 'package:genc_pusula/shared/models/firsat_ozeti.dart';
import 'package:genc_pusula/shared/models/uygunluk.dart';

void main() {
  test('uygunluk JSON alanları doğru okunur', () {
    final uygunluk = Uygunluk.fromJson({
      'durum': 'BilgiEksik',
      'neden': 'Profilinde bölüm bilgisi eksik.',
      'profilUyarilari': ['Profilinde bölüm bilgisi eksik.'],
      'ilanUyarilari': ['İlanda dil şartı belirtilmemiş.'],
    });

    expect(uygunluk.durum, 'BilgiEksik');
    expect(uygunluk.neden, contains('bölüm'));
    expect(uygunluk.profilUyarilari.single, contains('bölüm'));
    expect(uygunluk.ilanUyarilari.single, contains('dil'));
    expect(uygunluk.bosMu, isFalse);
  });

  test('uygunluk yoksa boş nesne döner', () {
    final firsat = FirsatOzeti.fromJson({
      'id': 1,
      'baslik': 'Burs',
      'firsatTuru': 'Burs',
      'sonBasvuruTarihi': '2026-12-15T00:00:00',
    });

    expect(firsat.uygunluk.bosMu, isTrue);
    expect(Uygunluk.fromJson(null).bosMu, isTrue);
  });
}
