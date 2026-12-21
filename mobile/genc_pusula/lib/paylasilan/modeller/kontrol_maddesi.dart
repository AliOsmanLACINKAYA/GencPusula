import '../../cekirdek/yardimcilar/tarih.dart';

class KontrolMaddesi {
  const KontrolMaddesi({
    required this.id,
    required this.baslik,
    this.aciklama,
    this.tamamlandiMi = false,
    this.tamamlanmaTarihi,
  });

  final int id;
  final String baslik;
  final String? aciklama;
  final bool tamamlandiMi;
  final DateTime? tamamlanmaTarihi;

  factory KontrolMaddesi.fromJson(Map<String, dynamic> json) {
    return KontrolMaddesi(
      id: (json['id'] as num?)?.toInt() ?? 0,
      baslik: json['baslik']?.toString() ?? '',
      aciklama: json['aciklama']?.toString(),
      tamamlandiMi: json['tamamlandiMi'] == true,
      tamamlanmaTarihi: DateTime.tryParse(
        json['tamamlanmaTarihi']?.toString() ?? '',
      ),
    );
  }

  String get tamamlanmaGunu =>
      tamamlanmaTarihi == null ? '' : trTarih(tamamlanmaTarihi!);

  String get tamamlanmaSaati =>
      tamamlanmaTarihi == null ? '' : trSaat(tamamlanmaTarihi!);
}
