import '../../cekirdek/yardimcilar/tarih.dart';

import 'uygunluk.dart';

class FirsatOzeti {
  const FirsatOzeti({
    required this.id,
    required this.baslik,
    required this.aciklama,
    required this.firsatTuru,
    required this.sehir,
    required this.sonBasvuruTarihi,
    required this.sonKontrolTarihi,
    required this.kaynakBaglantisi,
    this.onayDurumu = '',
    this.gerekliBolum,
    this.gerekliSinif,
    this.minNotOrtalamasi,
    this.gerekliDilSeviyesi,
    this.uygunluk = const Uygunluk(),
  });

  final int id;
  final String baslik;
  final String aciklama;
  final String firsatTuru;
  final String sehir;
  final DateTime sonBasvuruTarihi;
  final DateTime? sonKontrolTarihi;
  final String kaynakBaglantisi;
  final String onayDurumu;
  final String? gerekliBolum;
  final String? gerekliSinif;
  final double? minNotOrtalamasi;
  final String? gerekliDilSeviyesi;
  final Uygunluk uygunluk;

  factory FirsatOzeti.fromJson(Map<String, dynamic> json) {
    return FirsatOzeti(
      id: (json['id'] as num?)?.toInt() ?? 0,
      baslik: json['baslik']?.toString() ?? '',
      aciklama: json['aciklama']?.toString() ?? '',
      firsatTuru: json['firsatTuru']?.toString() ?? '',
      sehir: json['sehir']?.toString() ?? '',
      sonBasvuruTarihi:
          DateTime.tryParse(json['sonBasvuruTarihi']?.toString() ?? '') ??
          DateTime.now(),
      sonKontrolTarihi: DateTime.tryParse(
        json['sonKontrolTarihi']?.toString() ?? '',
      ),
      kaynakBaglantisi: json['kaynakBaglantisi']?.toString() ?? '',
      onayDurumu: json['onayDurumu']?.toString() ?? '',
      gerekliBolum: json['gerekliBolum']?.toString(),
      gerekliSinif: json['gerekliSinif']?.toString(),
      minNotOrtalamasi: (json['minNotOrtalamasi'] as num?)?.toDouble(),
      gerekliDilSeviyesi: json['gerekliDilSeviyesi']?.toString(),
      uygunluk: Uygunluk.fromJson(json['uygunluk'] as Map<String, dynamic>?),
    );
  }

  String get sonTarih => trTarih(sonBasvuruTarihi);

  int get kalanGun => kalanGunHesapla(sonBasvuruTarihi);

  bool get sonTarihYakin {
    final gun = kalanGun;
    return gun >= 0 && gun <= 7;
  }

  String get sonKontrol =>
      sonKontrolTarihi == null ? 'Belirtilmedi' : trTarih(sonKontrolTarihi!);
}

class FirsatSayfasi {
  const FirsatSayfasi({
    required this.toplamKayit,
    required this.sayfa,
    required this.toplamSayfa,
    required this.kayitlar,
  });

  final int toplamKayit;
  final int sayfa;
  final int toplamSayfa;
  final List<FirsatOzeti> kayitlar;

  bool get devamVarMi => sayfa < toplamSayfa;

  factory FirsatSayfasi.fromJson(Map<String, dynamic> json) {
    final kayitlar = (json['kayitlar'] as List? ?? const [])
        .map((e) => FirsatOzeti.fromJson(e as Map<String, dynamic>))
        .toList();

    return FirsatSayfasi(
      toplamKayit: (json['toplamKayit'] as num?)?.toInt() ?? 0,
      sayfa: (json['sayfa'] as num?)?.toInt() ?? 1,
      toplamSayfa: (json['toplamSayfa'] as num?)?.toInt() ?? 1,
      kayitlar: kayitlar,
    );
  }
}
