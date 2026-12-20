class Uygunluk {
  const Uygunluk({
    this.durum = '',
    this.neden = '',
    this.profilUyarilari = const [],
    this.ilanUyarilari = const [],
    this.karsilananlar = const [],
    this.karsilanmayanlar = const [],
  });

  final String durum;
  final String neden;
  final List<String> profilUyarilari;
  final List<String> ilanUyarilari;
  final List<String> karsilananlar;
  final List<String> karsilanmayanlar;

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
      karsilananlar: liste(json['karsilananlar']),
      karsilanmayanlar: liste(json['karsilanmayanlar']),
    );
  }
}
