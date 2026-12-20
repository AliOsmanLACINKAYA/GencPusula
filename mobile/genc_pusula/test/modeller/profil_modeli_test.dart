import 'package:flutter_test/flutter_test.dart';
import 'package:genc_pusula/paylasilan/modeller/profil.dart';

void main() {
  test('profil ad soyad ve fotoğraf alanlarını okur', () {
    final profil = Profil.fromJson({
      'profilVar': true,
      'ad': 'Ayşe',
      'soyad': 'Yılmaz',
      'profilFotografiYolu': '/uploads/profiller/foto.jpg',
    });

    expect(profil.ad, 'Ayşe');
    expect(profil.soyad, 'Yılmaz');
    expect(profil.adSoyad, 'Ayşe Yılmaz');
    expect(profil.profilFotografiYolu, '/uploads/profiller/foto.jpg');
  });

  test('eski adSoyad alanı ad ve soyada bölünür', () {
    final profil = Profil.fromJson({
      'profilVar': true,
      'adSoyad': 'Ayşe Nur Yılmaz',
    });

    expect(profil.ad, 'Ayşe');
    expect(profil.soyad, 'Nur Yılmaz');
    expect(profil.toJson()['ad'], 'Ayşe');
    expect(profil.toJson()['soyad'], 'Nur Yılmaz');
  });
}
