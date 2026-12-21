class Profil {
  const Profil({
    this.profilVar = false,
    this.ad = '',
    this.soyad = '',
    this.bolum = '',
    this.sinif = '',
    this.ilgiAlanlari = '',
    this.tercihEdilenTurler = '',
    this.sehir = '',
    this.genelNotOrtalamasi,
    this.yabanciDilSeviyesi,
    this.profilFotografiYolu,
    this.guncellenmeTarihi,
    this.profilTamamlandi = false,
    this.eksikAlanlar = const [],
  });

  final bool profilVar;
  final String ad;
  final String soyad;
  final String bolum;
  final String sinif;
  final String ilgiAlanlari;
  final String tercihEdilenTurler;
  final String sehir;
  final double? genelNotOrtalamasi;
  final String? yabanciDilSeviyesi;
  final String? profilFotografiYolu;
  final DateTime? guncellenmeTarihi;
  final bool profilTamamlandi;
  final List<String> eksikAlanlar;

  String get adSoyad =>
      [ad.trim(), soyad.trim()].where((parca) => parca.isNotEmpty).join(' ');

  factory Profil.fromJson(Map<String, dynamic> json) {
    var ad = json['ad']?.toString().trim() ?? '';
    var soyad = json['soyad']?.toString().trim() ?? '';

    if (ad.isEmpty && soyad.isEmpty) {
      final adSoyad = (json['adSoyad']?.toString() ?? '').trim();
      final bosluk = adSoyad.indexOf(' ');
      if (bosluk < 0) {
        ad = adSoyad;
      } else {
        ad = adSoyad.substring(0, bosluk);
        soyad = adSoyad.substring(bosluk + 1).trim();
      }
    }

    return Profil(
      profilVar: json['profilVar'] == true,
      ad: ad,
      soyad: soyad,
      bolum: json['bolum']?.toString() ?? '',
      sinif: json['sinif']?.toString() ?? '',
      ilgiAlanlari: json['ilgiAlanlari']?.toString() ?? '',
      tercihEdilenTurler: json['tercihEdilenTurler']?.toString() ?? '',
      sehir: json['sehir']?.toString() ?? '',
      genelNotOrtalamasi: (json['genelNotOrtalamasi'] as num?)?.toDouble(),
      yabanciDilSeviyesi: _metinVeyaNull(
        json['yabanciDilSeviyesi']?.toString(),
      ),
      profilFotografiYolu: _metinVeyaNull(
        json['profilFotografiYolu']?.toString(),
      ),
      guncellenmeTarihi: DateTime.tryParse(
        json['guncellenmeTarihi']?.toString() ?? '',
      ),
      profilTamamlandi: json['profilTamamlandi'] == true,
      eksikAlanlar: (json['eksikAlanlar'] as List? ?? const [])
          .map((e) => e.toString())
          .toList(),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'ad': ad.trim(),
      'soyad': soyad.trim(),
      'bolum': bolum.trim(),
      'sinif': sinif.trim(),
      'ilgiAlanlari': _metinVeyaNull(ilgiAlanlari),
      'tercihEdilenTurler': _metinVeyaNull(tercihEdilenTurler),
      'sehir': _metinVeyaNull(sehir),
      'genelNotOrtalamasi': genelNotOrtalamasi,
      'yabanciDilSeviyesi': _metinVeyaNull(yabanciDilSeviyesi),
    };
  }

  static String? _metinVeyaNull(String? deger) {
    final metin = deger?.trim() ?? '';
    return metin.isEmpty ? null : metin;
  }
}
