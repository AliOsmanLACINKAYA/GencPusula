import '../../cekirdek/yardimcilar/tarih.dart';
import 'uygunluk.dart';

class KayitliFirsat {
  const KayitliFirsat({
    required this.id,
    required this.firsatId,
    required this.baslik,
    required this.firsatTuru,
    required this.sehir,
    required this.sonBasvuruTarihi,
    required this.basvuruDurumu,
    this.kisiselNotlar,
    required this.kayitTarihi,
    this.uygunluk = const Uygunluk(),
  });

  final int id;
  final int firsatId;
  final String baslik;
  final String firsatTuru;
  final String sehir;
  final DateTime sonBasvuruTarihi;
  final String basvuruDurumu;
  final String? kisiselNotlar;
  final DateTime kayitTarihi;
  final Uygunluk uygunluk;

  factory KayitliFirsat.fromJson(Map<String, dynamic> json) {
    return KayitliFirsat(
      id: (json['id'] as num?)?.toInt() ?? 0,
      firsatId: (json['firsatId'] as num?)?.toInt() ?? 0,
      baslik: json['baslik']?.toString() ?? '',
      firsatTuru: json['firsatTuru']?.toString() ?? '',
      sehir: json['sehir']?.toString() ?? '',
      sonBasvuruTarihi:
          DateTime.tryParse(json['sonBasvuruTarihi']?.toString() ?? '') ??
          DateTime.now(),
      basvuruDurumu: json['basvuruDurumu']?.toString() ?? '',
      kisiselNotlar: json['kisiselNotlar']?.toString(),
      kayitTarihi:
          DateTime.tryParse(json['kayitTarihi']?.toString() ?? '') ??
          DateTime.now(),
      uygunluk: Uygunluk.fromJson(json['uygunluk'] as Map<String, dynamic>?),
    );
  }

  String get sonTarih => trTarih(sonBasvuruTarihi);

  int get kalanGun => kalanGunHesapla(sonBasvuruTarihi);
}
