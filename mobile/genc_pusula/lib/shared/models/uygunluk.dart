/// Fırsat yanıtındaki uygunluk bilgisi.
class Uygunluk {
  const Uygunluk({
    this.durum = '',
    this.neden = '',
    this.profilUyarilari = const [],
    this.ilanUyarilari = const [],
  });

  /// Uygun | BilgiEksik | SartKarsilanmiyor
  final String durum;
  final String neden;
  final List<String> profilUyarilari;
  final List<String> ilanUyarilari;

  bool get bosMu => durum.isEmpty;

  factory Uygunluk.fromJson(Map<String, dynamic>? json) {
    if (json == null) return const Uygunluk();

    List<String> liste(dynamic deger) =>
        deger is List ? deger.map((e) => e.toString()).toList() : const [];

    return Uygunluk(
      durum: json['durum']?.toString() ?? '',
      neden: json['neden']?.toString() ?? '',
      profilUyarilari: liste(json['profilUyarilari']),
      ilanUyarilari: liste(json['ilanUyarilari']),
    );
  }
}
