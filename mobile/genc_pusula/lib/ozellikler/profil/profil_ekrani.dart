import 'dart:async';
import 'dart:typed_data';

import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';
import 'package:image_picker/image_picker.dart';

import '../../cekirdek/yardimcilar/mesaj.dart';
import '../../cekirdek/bilesenler/bos_durum.dart';
import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../cekirdek/bilesenler/kategori_ikonu.dart';
import '../../cekirdek/bilesenler/metin_alani.dart';
import '../../cekirdek/bilesenler/yukari_cik_butonu.dart';
import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/tema/tema_durumu.dart';
import '../../cekirdek/yapilandirma/api_yapilandirmasi.dart';
import '../../cekirdek/yardimcilar/tarih.dart';
import '../../paylasilan/modeller/profil.dart';

const _siniflar = [
  'Hazırlık',
  '1. Sınıf',
  '2. Sınıf',
  '3. Sınıf',
  '4. Sınıf',
  '5. Sınıf',
  '6. Sınıf',
  'Yüksek Lisans',
  'Doktora',
  'Mezun',
];

const _tercihEdilenTurSecenekleri = [
  ('Burs', 'Burs'),
  ('Staj', 'Staj'),
  ('Etkinlik', 'Etkinlik'),
  ('Yarisma', 'Yarışma'),
];

const _dilSeviyeleri = [
  'A1 - Başlangıç',
  'A2 - Temel',
  'B1 - Orta Altı',
  'B2 - Orta Üstü',
  'C1 - İleri',
  'C2 - Yetkin',
];

String _kisaDil(String seviye) => seviye.split(' - ').first;

class ProfilEkrani extends StatefulWidget {
  const ProfilEkrani({super.key});

  @override
  State<ProfilEkrani> createState() => _ProfilEkraniState();
}

class _ProfilEkraniState extends State<ProfilEkrani> {
  final _ad = TextEditingController();
  final _soyad = TextEditingController();
  final _bolum = TextEditingController();
  final _ilgiAlanlari = TextEditingController();
  final _sehir = TextEditingController();
  final _notOrtalamasi = TextEditingController();
  final _adOdak = FocusNode();
  final _soyadOdak = FocusNode();
  final _bolumOdak = FocusNode();
  final _ilgiOdak = FocusNode();
  final _sehirOdak = FocusNode();
  final _notOdak = FocusNode();
  final _kaydirma = ScrollController();

  Profil? _profil;
  bool _yukleniyor = true;
  bool _kaydediliyor = false;
  bool _tekrarKaydet = false;
  bool _dolduruluyor = false;
  String _sonKaydedilenImza = '';
  Timer? _kaydetZamanlayici;
  String? _hata;
  String? _sinif;
  String? _dil;
  Set<String> _tercihEdilenTurler = {};
  List<String> _bolumler = [];
  List<String> _sehirler = [];
  XFile? _seciliFoto;
  Uint8List? _fotoOnizleme;

  List<TextEditingController> get _denetleyiciler => [
    _ad,
    _soyad,
    _bolum,
    _ilgiAlanlari,
    _sehir,
    _notOrtalamasi,
  ];

  List<FocusNode> get _odaklar => [
    _adOdak,
    _soyadOdak,
    _bolumOdak,
    _ilgiOdak,
    _sehirOdak,
    _notOdak,
  ];

  @override
  void initState() {
    super.initState();
    for (final denetleyici in _denetleyiciler) {
      denetleyici.addListener(_metinDegisti);
    }
    for (final odak in _odaklar) {
      odak.addListener(_odakDegisti);
    }
    final onbellek = uygulamaDurumu.profilOnbellek;
    final secenekler = uygulamaDurumu.profilSecenekleriOnbellek;
    if (secenekler != null) {
      _bolumler = secenekler.bolumler;
      _sehirler = secenekler.sehirler;
    }
    if (onbellek != null) {
      _profil = onbellek;
      _formuDoldur(onbellek);
      _yukleniyor = false;
      if (secenekler == null) _secenekleriYukle();
    } else {
      _yukle(baslangic: true);
    }
  }

  Future<void> _secenekleriYukle() async {
    try {
      final secenekler = await uygulamaDurumu.profilSecenekleriGetir();
      if (!mounted) return;
      setState(() {
        _bolumler = secenekler.bolumler;
        _sehirler = secenekler.sehirler;
      });
    } catch (_) {}
  }

  @override
  void dispose() {
    _kaydetZamanlayici?.cancel();
    _kaydirma.dispose();
    for (final denetleyici in _denetleyiciler) {
      denetleyici.dispose();
    }
    for (final odak in _odaklar) {
      odak.dispose();
    }
    super.dispose();
  }

  Future<void> _yukle({bool baslangic = false}) async {
    if (!baslangic) {
      setState(() {
        _yukleniyor = true;
        _hata = null;
      });
    }

    try {
      final profil = await uygulamaDurumu.profilGetir();
      if (!mounted) return;
      setState(() {
        _profil = profil;
        final secenekler = uygulamaDurumu.profilSecenekleriOnbellek;
        if (secenekler != null) {
          _bolumler = secenekler.bolumler;
          _sehirler = secenekler.sehirler;
        }
        _formuDoldur(profil);
      });
      if (uygulamaDurumu.profilSecenekleriOnbellek == null) {
        _secenekleriYukle();
      }
    } catch (e) {
      if (!mounted) return;
      if (_profil == null) {
        setState(() {
          _hata = hataMesaji(e, 'Profil yüklenemedi. Tekrar dene.');
        });
      }
    } finally {
      if (mounted) setState(() => _yukleniyor = false);
    }
  }

  void _formuDoldur(Profil profil) {
    _dolduruluyor = true;
    try {
      _ad.text = profil.ad;
      _soyad.text = profil.soyad;
      _bolum.text = profil.bolum;
      _ilgiAlanlari.text = profil.ilgiAlanlari;
      _tercihEdilenTurler = profil.tercihEdilenTurler
          .split(',')
          .map(_turApiDegeri)
          .whereType<String>()
          .toSet();
      _sehir.text = profil.sehir;
      _notOrtalamasi.text = profil.genelNotOrtalamasi == null
          ? ''
          : profil.genelNotOrtalamasi!.toStringAsFixed(2);
      _sinif = _siniflar.contains(profil.sinif) ? profil.sinif : null;
      _dil = _dilSeviyeleri.contains(profil.yabanciDilSeviyesi)
          ? profil.yabanciDilSeviyesi
          : null;
      _sonKaydedilenImza = _formImzasi();
    } finally {
      _dolduruluyor = false;
    }
  }

  String _formImzasi() => [
    _ad.text.trim(),
    _soyad.text.trim(),
    _bolum.text.trim(),
    _sinif ?? '',
    _ilgiAlanlari.text.trim(),
    [
      for (final (apiDegeri, _) in _tercihEdilenTurSecenekleri)
        if (_tercihEdilenTurler.contains(apiDegeri)) apiDegeri,
    ].join(','),
    _sehir.text.trim(),
    _notOrtalamasi.text.trim().replaceAll(',', '.'),
    _dil ?? '',
  ].join('\u0001');

  void _metinDegisti() {
    if (_dolduruluyor || _yukleniyor || _hata != null) return;
    _kaydetZamanlayici?.cancel();
    _kaydetZamanlayici = Timer(const Duration(milliseconds: 700), _kaydet);
  }

  void _odakDegisti() {
    if (_dolduruluyor || _yukleniyor || _hata != null) return;
    if (_odaklar.any((odak) => odak.hasFocus)) return;
    _kaydetZamanlayici?.cancel();
    _kaydet();
  }

  void _hemenKaydet() {
    _kaydetZamanlayici?.cancel();
    _kaydet();
  }

  String? _turApiDegeri(String deger) {
    final temiz = deger.trim();
    for (final (apiDegeri, gorunenAd) in _tercihEdilenTurSecenekleri) {
      if (temiz == apiDegeri || temiz == gorunenAd) return apiDegeri;
    }
    return null;
  }

  Future<void> _fotoSec() async {
    try {
      final secilen = await ImagePicker().pickImage(
        source: ImageSource.gallery,
        maxWidth: 1600,
        imageQuality: 85,
      );
      if (secilen == null) return;
      final bytes = await secilen.readAsBytes();
      if (!mounted) return;
      if (bytes.length > 2 * 1024 * 1024) {
        mesajGoster(context, 'Profil fotoğrafı en fazla 2 MB olabilir.');
        return;
      }
      setState(() {
        _seciliFoto = secilen;
        _fotoOnizleme = bytes;
      });
      _hemenKaydet();
    } catch (_) {
      if (mounted) mesajGoster(context, 'Fotoğraf seçilemedi.');
    }
  }

  Future<void> _kaydet() async {
    if (!mounted) return;
    final notMetni = _notOrtalamasi.text.trim();
    double? notDegeri;
    if (notMetni.isNotEmpty) {
      notDegeri = double.tryParse(notMetni.replaceAll(',', '.'));
      if (notDegeri == null || !notDegeri.isFinite) {
        mesajGoster(context, 'Genel not ortalaması geçerli bir sayı olmalı.');
        return;
      }
      if (notDegeri < 0 || notDegeri > 4) {
        mesajGoster(
          context,
          'Genel not ortalaması 0 ile 4 arasında olmalıdır.',
        );
        return;
      }
    }

    if (_ad.text.trim().isEmpty ||
        _soyad.text.trim().isEmpty ||
        _bolum.text.trim().isEmpty ||
        _sinif == null) {
      return;
    }

    final imza = _formImzasi();
    if (_seciliFoto == null && imza == _sonKaydedilenImza) return;

    if (_kaydediliyor) {
      _tekrarKaydet = true;
      return;
    }
    _kaydediliyor = true;

    try {
      final profil = Profil(
        ad: _ad.text.trim(),
        soyad: _soyad.text.trim(),
        bolum: _bolum.text.trim(),
        sinif: _sinif ?? '',
        ilgiAlanlari: _ilgiAlanlari.text.trim(),
        tercihEdilenTurler: [
          for (final (apiDegeri, _) in _tercihEdilenTurSecenekleri)
            if (_tercihEdilenTurler.contains(apiDegeri)) apiDegeri,
        ].join(', '),
        sehir: _sehir.text.trim(),
        genelNotOrtalamasi: notDegeri,
        yabanciDilSeviyesi: _dil,
      );

      var kaydedilen = await uygulamaDurumu.profilKaydet(profil);
      String? fotoHatasi;
      if (_seciliFoto != null) {
        try {
          kaydedilen = await uygulamaDurumu.profilFotografiYukle(
            _seciliFoto!.path,
          );
        } catch (e) {
          fotoHatasi = hataMesaji(e, 'Profil fotoğrafı yüklenemedi.');
        }
      }
      _sonKaydedilenImza = imza;
      if (!mounted) return;
      setState(() {
        _profil = kaydedilen;
        if (fotoHatasi == null) {
          _seciliFoto = null;
          _fotoOnizleme = null;
        }
      });
      if (fotoHatasi != null) mesajGoster(context, fotoHatasi);
    } catch (e) {
      if (!mounted) return;
      mesajGoster(context, hataMesaji(e, 'Profil kaydedilemedi. Tekrar dene.'));
    } finally {
      _kaydediliyor = false;
      if (_tekrarKaydet && mounted) {
        _tekrarKaydet = false;
        _kaydetZamanlayici?.cancel();
        _kaydetZamanlayici = Timer(const Duration(milliseconds: 300), _kaydet);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    return Scaffold(
      appBar: AppBar(
        toolbarHeight: 58,
        title: const Row(
          children: [
            Icon(Icons.person_outline, size: 24),
            SizedBox(width: 8),
            Text(
              'Profil',
              style: TextStyle(fontSize: 20, fontWeight: FontWeight.w800),
            ),
          ],
        ),
        actions: [
          ListenableBuilder(
            listenable: temaDurumu,
            builder: (context, _) => IconButton(
              onPressed: temaDurumu.degistir,
              tooltip: temaDurumu.koyu ? 'Açık tema' : 'Koyu tema',
              iconSize: 20,
              icon: Icon(
                temaDurumu.koyu
                    ? Icons.light_mode_outlined
                    : Icons.dark_mode_outlined,
              ),
            ),
          ),
          IconButton(
            icon: const Icon(Icons.shield_outlined),
            tooltip: 'Gizlilik Politikası',
            onPressed: () => context.push('/gizlilik'),
          ),
          IconButton(
            icon: const Icon(Icons.logout_rounded),
            tooltip: 'Çıkış yap',
            color: r.muted,
            onPressed: () async {
              await uygulamaDurumu.cikisYap();
            },
          ),
        ],
      ),
      body: DuyarliGovde(maxWidth: 720, child: _govde()),
      floatingActionButton: YukariCikButonu(controller: _kaydirma),
    );
  }

  Widget _govde() {
    if (_yukleniyor) {
      return const Center(child: CircularProgressIndicator());
    }

    if (_hata != null) {
      return BosDurum(
        icon: Icons.cloud_off_rounded,
        title: 'Profil yüklenemedi',
        message: _hata!,
        actionLabel: 'Tekrar dene',
        onAction: _yukle,
      );
    }

    final profil = _profil;

    return ListView(
      controller: _kaydirma,
      padding: const EdgeInsets.fromLTRB(14, 10, 14, 76),
      children: [
        _baslik(),
        const SizedBox(height: 12),
        if (profil != null && !profil.profilVar) ...[
          _uyariKarti(
            icon: Icons.person_add_alt_1_outlined,
            title: 'Profilini tamamla',
            message:
                'Sana uygun fırsatları değerlendirebilmemiz için aşağıdaki '
                'formu doldur.',
          ),
          const SizedBox(height: 10),
        ],
        if (profil != null &&
            profil.profilVar &&
            profil.eksikAlanlar.isNotEmpty) ...[
          _uyariKarti(
            icon: Icons.warning_amber_rounded,
            title: 'Profilinde eksik bilgiler var',
            message: 'Aşağıdaki zorunlu alanları tamamlaman gerekiyor:',
            color: context.renk.warning,
            maddeler: profil.eksikAlanlar,
          ),
          const SizedBox(height: 10),
        ],
        Card(
          child: Padding(padding: const EdgeInsets.all(12), child: _form()),
        ),
      ],
    );
  }

  Widget _baslik() {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;
    final rol = uygulamaDurumu.yoneticiMi ? 'Yönetici' : 'Kullanıcı';
    final fotoYolu = _profil?.profilFotografiYolu;
    final fotoUrl = fotoYolu == null || fotoYolu.isEmpty
        ? null
        : '${ApiYapilandirmasi.apiBaseUrl}$fotoYolu';
    final profilVar = _profil?.profilVar == true;

    ImageProvider? resim;
    if (_fotoOnizleme != null) {
      resim = MemoryImage(_fotoOnizleme!);
    } else if (fotoUrl != null) {
      resim = NetworkImage(fotoUrl);
    }

    return Row(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Semantics(
          button: true,
          label: 'Profil fotoğrafını değiştir',
          child: GestureDetector(
            onTap: _fotoSec,
            child: Stack(
              clipBehavior: Clip.none,
              children: [
                Container(
                  padding: const EdgeInsets.all(2),
                  decoration: BoxDecoration(
                    shape: BoxShape.circle,
                    border: Border.all(color: r.border),
                  ),
                  child: CircleAvatar(
                    radius: 32,
                    backgroundColor: r.primary,
                    backgroundImage: resim,
                    onBackgroundImageError: resim == null ? null : (_, _) {},
                    child: resim == null
                        ? Icon(Icons.person, color: r.onPrimary, size: 32)
                        : null,
                  ),
                ),
                Positioned(
                  right: -2,
                  bottom: -2,
                  child: CircleAvatar(
                    radius: 12,
                    backgroundColor: r.heading,
                    child: Icon(
                      Icons.photo_camera_outlined,
                      size: 13,
                      color: r.onPrimary,
                    ),
                  ),
                ),
              ],
            ),
          ),
        ),
        const SizedBox(width: 12),
        Expanded(
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Row(
                      children: [
                        Icon(Icons.mail_outline, size: 15, color: r.muted),
                        const SizedBox(width: 5),
                        Expanded(
                          child: Text(
                            uygulamaDurumu.email,
                            style: textTheme.titleMedium?.copyWith(
                              fontSize: 17,
                              fontWeight: FontWeight.w700,
                              color: r.heading,
                              height: 1.2,
                            ),
                            maxLines: 1,
                            overflow: TextOverflow.ellipsis,
                          ),
                        ),
                      ],
                    ),
                    const SizedBox(height: 6),
                    Container(
                      padding: const EdgeInsets.symmetric(
                        horizontal: 9,
                        vertical: 4,
                      ),
                      decoration: BoxDecoration(
                        color: r.surface,
                        borderRadius: BorderRadius.circular(999),
                        border: Border.all(color: r.border),
                      ),
                      child: Row(
                        mainAxisSize: MainAxisSize.min,
                        children: [
                          Icon(
                            uygulamaDurumu.yoneticiMi
                                ? Icons.admin_panel_settings_outlined
                                : Icons.person_outline,
                            size: 14,
                            color: r.muted,
                          ),
                          const SizedBox(width: 5),
                          Text(
                            rol,
                            style: TextStyle(
                              fontSize: 12,
                              color: r.text,
                              fontWeight: FontWeight.w700,
                            ),
                          ),
                        ],
                      ),
                    ),
                  ],
                ),
              ),
              if (profilVar && _profil?.guncellenmeTarihi != null) ...[
                const SizedBox(width: 6),
                Column(
                  mainAxisSize: MainAxisSize.min,
                  crossAxisAlignment: CrossAxisAlignment.center,
                  children: [
                    Icon(Icons.schedule_rounded, size: 15, color: r.muted),
                    const SizedBox(height: 1),
                    Text(
                      trTarih(_profil!.guncellenmeTarihi!),
                      style: textTheme.bodySmall?.copyWith(
                        fontSize: 11.5,
                        fontWeight: FontWeight.w700,
                        color: r.text,
                        height: 1.2,
                      ),
                    ),
                    Text(
                      trSaat(_profil!.guncellenmeTarihi!),
                      style: textTheme.bodySmall?.copyWith(
                        fontSize: 11.5,
                        fontWeight: FontWeight.w600,
                        color: r.muted,
                        height: 1.2,
                      ),
                    ),
                  ],
                ),
              ],
            ],
          ),
        ),
      ],
    );
  }

  Widget _uyariKarti({
    required IconData icon,
    required String title,
    required String message,
    Color? color,
    List<String>? maddeler,
  }) {
    final r = context.renk;
    final vurgu = color ?? r.heading;
    final textTheme = Theme.of(context).textTheme;

    return Card(
      color: r.surface2,
      child: Padding(
        padding: const EdgeInsets.all(11),
        child: Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Icon(icon, color: vurgu, size: 18),
            const SizedBox(width: 8),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    title,
                    style: textTheme.titleSmall?.copyWith(fontSize: 13),
                  ),
                  const SizedBox(height: 3),
                  Text(
                    message,
                    style: textTheme.bodySmall?.copyWith(color: r.muted),
                  ),
                  if (maddeler != null) ...[
                    const SizedBox(height: 4),
                    for (final madde in maddeler)
                      Text(
                        '• $madde',
                        style: textTheme.bodySmall?.copyWith(color: r.muted),
                      ),
                  ],
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _turSecimi() {
    final r = context.renk;
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Padding(
          padding: const EdgeInsets.only(left: 4),
          child: Row(
            children: [
              Icon(Icons.category_outlined, size: 20, color: r.muted),
              const SizedBox(width: 8),
              Text(
                'Tercih Edilen Türler',
                style: Theme.of(context).textTheme.bodySmall?.copyWith(
                  fontSize: 15,
                  fontWeight: FontWeight.w600,
                  color: r.muted,
                ),
              ),
            ],
          ),
        ),
        const SizedBox(height: 8),
        Row(
          children: [
            for (var i = 0; i < _tercihEdilenTurSecenekleri.length; i++) ...[
              if (i > 0) const SizedBox(width: 8),
              Expanded(
                child: _turSecenegi(
                  _tercihEdilenTurSecenekleri[i].$1,
                  _tercihEdilenTurSecenekleri[i].$2,
                ),
              ),
            ],
          ],
        ),
      ],
    );
  }

  Widget _turSecenegi(String apiDegeri, String gorunenAd) {
    final r = context.renk;
    final secili = _tercihEdilenTurler.contains(apiDegeri);
    final (bg, fg) = kategoriRenkleri(context, apiDegeri);
    return InkWell(
      borderRadius: BorderRadius.circular(14),
      onTap: () {
        setState(() {
          if (secili) {
            _tercihEdilenTurler.remove(apiDegeri);
          } else {
            _tercihEdilenTurler.add(apiDegeri);
          }
        });
        _hemenKaydet();
      },
      child: Container(
        padding: const EdgeInsets.symmetric(vertical: 9),
        decoration: BoxDecoration(
          color: secili ? bg : Colors.transparent,
          borderRadius: BorderRadius.circular(14),
          border: Border.all(
            color: secili ? fg.withValues(alpha: 0.35) : r.border,
          ),
        ),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(
              kategoriIkonu(apiDegeri),
              size: 22,
              color: secili ? fg : r.muted,
            ),
            const SizedBox(height: 4),
            Text(
              gorunenAd,
              style: TextStyle(
                fontSize: 11.5,
                fontWeight: secili ? FontWeight.w700 : FontWeight.w500,
                color: secili ? fg : r.muted,
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _alan(
    TextEditingController controller,
    FocusNode odak,
    String label,
    IconData icon, {
    String? hint,
    TextInputAction? action,
    int? satir,
    TextInputType? klavye,
  }) => UygulamaMetinAlani(
    controller: controller,
    focusNode: odak,
    duz: true,
    label: label,
    hint: hint,
    prefixIcon: icon,
    textInputAction: action,
    maxLines: satir ?? 1,
    keyboardType: klavye,
  );

  List<DropdownMenuItem<String>> _menuOgeleri(List<String> degerler) => [
    for (final deger in degerler)
      DropdownMenuItem(
        value: deger,
        child: Text(deger, maxLines: 1, overflow: TextOverflow.ellipsis),
      ),
  ];

  Widget _form() {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        _alan(
          _ad,
          _adOdak,
          'Ad *',
          Icons.person_outline,
          action: TextInputAction.next,
        ),
        const SizedBox(height: 8),
        _alan(
          _soyad,
          _soyadOdak,
          'Soyad *',
          Icons.person_outline,
          action: TextInputAction.next,
        ),
        const SizedBox(height: 8),
        OneriliMetinAlani(
          controller: _bolum,
          focusNode: _bolumOdak,
          label: 'Bölüm *',
          icon: Icons.school_outlined,
          secenekler: _bolumler,
          textInputAction: TextInputAction.next,
        ),
        const SizedBox(height: 8),
        DropdownButtonFormField<String>(
          initialValue: _sinif,
          isExpanded: true,
          isDense: true,
          decoration: duzDekor(
            context,
            'Sınıf',
            prefixIcon: Icons.stairs_outlined,
          ),
          hint: const Text('Seç'),
          items: _menuOgeleri(_siniflar),
          onChanged: (deger) {
            setState(() => _sinif = deger);
            _hemenKaydet();
          },
        ),
        const SizedBox(height: 8),
        Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Expanded(
              child: _alan(
                _notOrtalamasi,
                _notOdak,
                'Not Ortalaması',
                Icons.grade_outlined,
                hint: '0 - 4',
                klavye: const TextInputType.numberWithOptions(decimal: true),
              ),
            ),
            const SizedBox(width: 10),
            Expanded(
              child: DropdownButtonFormField<String>(
                initialValue: _dil,
                isExpanded: true,
                decoration: duzDekor(
                  context,
                  'Yabancı Dil',
                  prefixIcon: Icons.translate,
                ),
                hint: const Text('Seç'),
                items: _menuOgeleri(_dilSeviyeleri),
                selectedItemBuilder: (context) => [
                  for (final seviye in _dilSeviyeleri)
                    Align(
                      alignment: Alignment.centerLeft,
                      child: Text(_kisaDil(seviye)),
                    ),
                ],
                onChanged: (deger) {
                  setState(() => _dil = deger);
                  _hemenKaydet();
                },
              ),
            ),
          ],
        ),
        const SizedBox(height: 8),
        OneriliMetinAlani(
          controller: _sehir,
          focusNode: _sehirOdak,
          label: 'Şehir / Bölge',
          hint: 'örn. İstanbul, Ankara, Online',
          icon: Icons.place_outlined,
          secenekler: _sehirler,
          textInputAction: TextInputAction.next,
        ),
        const SizedBox(height: 8),
        _turSecimi(),
        const SizedBox(height: 10),
        _alan(
          _ilgiAlanlari,
          _ilgiOdak,
          'İlgi Alanları',
          Icons.interests_outlined,
          hint: 'örn. Web Geliştirme, Yapay Zeka, Veri Bilimi...',
          satir: 3,
        ),
      ],
    );
  }
}
