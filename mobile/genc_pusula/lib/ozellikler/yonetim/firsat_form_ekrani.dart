import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../cekirdek/yardimcilar/mesaj.dart';
import '../../cekirdek/bilesenler/bos_durum.dart';
import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../cekirdek/bilesenler/kategori_ikonu.dart';
import '../../cekirdek/bilesenler/metin_alani.dart';
import '../../cekirdek/bilesenler/uygulama_butonu.dart';
import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/yardimcilar/tarih.dart';
import '../../paylasilan/modeller/firsat_ozeti.dart';

const _dilSecenekleri = [
  ('', 'Şart Belirtilmedi'),
  ('A1', 'A1 - Başlangıç'),
  ('A2', 'A2 - Temel'),
  ('B1', 'B1 - Orta Altı'),
  ('B2', 'B2 - Orta Üstü'),
  ('C1', 'C1 - İleri'),
  ('C2', 'C2 - Yetkin'),
];

class FirsatFormEkrani extends StatefulWidget {
  const FirsatFormEkrani({super.key, this.duzenleId, this.firsat});

  final int? duzenleId;
  final FirsatOzeti? firsat;

  @override
  State<FirsatFormEkrani> createState() => _FirsatFormEkraniState();
}

class _FirsatFormEkraniState extends State<FirsatFormEkrani> {
  final _form = GlobalKey<FormState>();
  final _kaydirma = ScrollController();
  final _baslik = TextEditingController();
  final _aciklama = TextEditingController();
  final _sehir = TextEditingController();
  final _kaynak = TextEditingController();
  final _tarih = TextEditingController();
  final _bolum = TextEditingController();
  final _sinif = TextEditingController();
  final _not = TextEditingController();

  List<String> _kategoriler = [];
  List<String> _bolumOnerileri = [];
  List<String> _sehirOnerileri = [];
  List<String> _sinifOnerileri = [];
  String? _kategori;
  String _dil = '';
  DateTime? _sonTarih;
  int? _duzenlenenId;
  bool _kategoriHata = false;
  bool _yukleniyor = true;
  bool _kaydediliyor = false;
  String? _yuklemeHatasi;

  List<TextEditingController> get _kontroller => [
    _baslik,
    _aciklama,
    _sehir,
    _kaynak,
    _tarih,
    _bolum,
    _sinif,
    _not,
  ];

  @override
  void initState() {
    super.initState();
    _duzenlenenId = widget.duzenleId;
    if (widget.firsat != null) _firsatDoldur(widget.firsat!);
    _yukle();
  }

  @override
  void dispose() {
    _kaydirma.dispose();
    for (final kontrol in _kontroller) {
      kontrol.dispose();
    }
    super.dispose();
  }

  Future<void> _yukle() async {
    setState(() {
      _yukleniyor = true;
      _yuklemeHatasi = null;
    });
    try {
      final kategoriler = await uygulamaDurumu.kategorileriGetir();
      List<String> bolumler = const [];
      List<String> sehirler = const [];
      List<String> siniflar = const [];
      try {
        final secenekler = await uygulamaDurumu.profilSecenekleriGetir();
        bolumler = secenekler.bolumler;
        sehirler = secenekler.sehirler;
        siniflar = secenekler.siniflar;
      } catch (_) {}
      FirsatOzeti? firsat = widget.firsat;
      if (firsat == null && widget.duzenleId != null) {
        firsat = await uygulamaDurumu.firsatDetayGetir(widget.duzenleId!);
      }
      if (!mounted) return;
      setState(() {
        _kategoriler = kategoriler;
        _bolumOnerileri = bolumler;
        _sehirOnerileri = sehirler;
        _sinifOnerileri = siniflar;
        if (firsat != null) _firsatDoldur(firsat);
      });
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _yuklemeHatasi = hataMesaji(e, 'Fırsat bilgileri yüklenemedi.');
      });
    } finally {
      if (mounted) setState(() => _yukleniyor = false);
    }
  }

  void _firsatDoldur(FirsatOzeti firsat) {
    final tarih = firsat.sonBasvuruTarihi.toLocal();
    _duzenlenenId = firsat.id;
    _kategori = firsat.firsatTuru;
    _baslik.text = firsat.baslik;
    _aciklama.text = firsat.aciklama;
    _sehir.text = firsat.sehir;
    _kaynak.text = firsat.kaynakBaglantisi;
    _tarih.text = firsat.sonTarih;
    _sonTarih = DateTime(tarih.year, tarih.month, tarih.day);
    _bolum.text = firsat.gerekliBolum ?? '';
    _sinif.text = firsat.gerekliSinif ?? '';
    _not.text = firsat.minNotOrtalamasi?.toString() ?? '';
    _dil = firsat.gerekliDilSeviyesi?.trim() ?? '';
    _kategoriHata = false;
  }

  Future<void> _tarihSec() async {
    final bugun = DateTime.now();
    final ilk = DateTime(bugun.year, bugun.month, bugun.day);
    final secili = _sonTarih;
    final tarih = await showDatePicker(
      context: context,
      initialDate: secili == null || secili.isBefore(ilk) ? ilk : secili,
      firstDate: ilk,
      lastDate: bugun.add(const Duration(days: 3650)),
    );
    if (tarih != null) {
      setState(() {
        _sonTarih = tarih;
        _tarih.text = trTarih(tarih);
      });
    }
  }

  Future<void> _kaydet() async {
    final formGecerli = _form.currentState!.validate();
    setState(() => _kategoriHata = _kategori == null);
    if (!formGecerli || _kategori == null) return;

    final baglanti = Uri.tryParse(_kaynak.text.trim());
    if (baglanti == null ||
        (baglanti.scheme != 'http' && baglanti.scheme != 'https') ||
        baglanti.host.isEmpty) {
      mesajGoster(context, 'Geçerli bir bağlantı girin.');
      return;
    }

    final duzenleme = _duzenlenenId != null;
    final govde = <String, dynamic>{
      'firsatTuru': _kategori,
      'baslik': _baslik.text.trim(),
      'aciklama': _aciklama.text.trim(),
      'sehir': _sehir.text.trim(),
      'sonBasvuruTarihi': _sonTarih!.toIso8601String(),
      'kaynakBaglantisi': _kaynak.text.trim(),
      'gerekliBolum': _bolum.text.trim(),
      'gerekliSinif': _sinif.text.trim(),
      'minNotOrtalamasi': double.tryParse(_not.text.replaceAll(',', '.')),
      'gerekliDilSeviyesi': _dil.isEmpty ? null : _dil,
    };

    setState(() => _kaydediliyor = true);
    try {
      if (duzenleme) {
        await uygulamaDurumu.firsatGuncelle(_duzenlenenId!, govde);
      } else {
        await uygulamaDurumu.firsatEkle(govde);
      }
      if (!mounted) return;
      mesajGoster(
        context,
        duzenleme ? 'Fırsat güncellendi.' : 'Fırsat eklendi.',
      );
      context.pop(true);
    } catch (e) {
      if (!mounted) return;
      mesajGoster(context, hataMesaji(e, 'Bir hata oluştu. Tekrar dene.'));
    } finally {
      if (mounted) setState(() => _kaydediliyor = false);
    }
  }

  String? _zorunlu(String? deger) =>
      deger == null || deger.trim().isEmpty ? 'Bu alan zorunludur.' : null;

  String? _notDogrula(String? deger) {
    final metin = (deger ?? '').trim().replaceAll(',', '.');
    if (metin.isEmpty) return null;
    final sayi = double.tryParse(metin);
    if (sayi == null || sayi < 0 || sayi > 4) {
      return '0.00 ile 4.00 arasında olmalıdır.';
    }
    return null;
  }

  @override
  Widget build(BuildContext context) {
    final duzenleme = _duzenlenenId != null;
    return Scaffold(
      appBar: AppBar(
        title: Row(
          children: [
            Icon(
              duzenleme ? Icons.edit_note_outlined : Icons.add_box_outlined,
              size: 22,
            ),
            const SizedBox(width: 8),
            Expanded(
              child: Text(
                duzenleme ? 'Fırsatı Düzenle' : 'Yeni Fırsat Ekle',
                maxLines: 1,
                overflow: TextOverflow.ellipsis,
                style: const TextStyle(
                  fontSize: 18,
                  fontWeight: FontWeight.w700,
                ),
              ),
            ),
          ],
        ),
      ),
      body: DuyarliGovde(maxWidth: 760, child: _govde()),
    );
  }

  Widget _govde() {
    if (_yukleniyor) {
      return const Center(child: CircularProgressIndicator());
    }
    if (_yuklemeHatasi != null) {
      return BosDurum(
        icon: Icons.cloud_off_rounded,
        title: 'Fırsat bilgileri yüklenemedi',
        message: _yuklemeHatasi!,
        actionLabel: 'Tekrar dene',
        onAction: _yukle,
      );
    }
    return ListView(
      controller: _kaydirma,
      padding: const EdgeInsets.fromLTRB(12, 8, 12, 32),
      children: [
        Card(
          child: Padding(
            padding: const EdgeInsets.all(12),
            child: _formAlani(),
          ),
        ),
      ],
    );
  }

  Widget _alan(
    TextEditingController kontrol,
    String etiket, {
    IconData? ikon,
    String? ipucu,
    TextInputType? klavye,
    String? Function(String?)? dogrulama,
    int? satir = 1,
  }) => Padding(
    padding: const EdgeInsets.only(bottom: 2),
    child: UygulamaMetinAlani(
      controller: kontrol,
      duz: true,
      sik: true,
      label: etiket,
      prefixIcon: ikon,
      hint: ipucu,
      keyboardType: klavye,
      validator: dogrulama,
      maxLines: satir,
    ),
  );

  Widget _formAlani() {
    final r = context.renk;
    final dilSecenekleri = [..._dilSecenekleri];
    if (_dil.isNotEmpty &&
        dilSecenekleri.every((secenek) => secenek.$1 != _dil)) {
      dilSecenekleri.add((_dil, _dil));
    }

    return Form(
      key: _form,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Text(
            'Fırsat Türü',
            style: TextStyle(
              fontSize: 12.5,
              fontWeight: FontWeight.w600,
              color: r.muted,
            ),
          ),
          const SizedBox(height: 6),
          Wrap(
            spacing: 6,
            runSpacing: 6,
            children: [
              for (final kategori in _kategoriler) _kategoriSecenegi(kategori),
              if (_kategori != null && !_kategoriler.contains(_kategori))
                _kategoriSecenegi(_kategori!),
            ],
          ),
          if (_kategoriHata)
            Padding(
              padding: const EdgeInsets.only(top: 4),
              child: Text(
                'Kategori seçin.',
                style: TextStyle(fontSize: 11.5, color: r.error),
              ),
            ),
          const SizedBox(height: 6),
          _alan(_baslik, 'Başlık', ikon: Icons.title, dogrulama: _zorunlu),
          Padding(
            padding: const EdgeInsets.only(bottom: 2),
            child: OneriliMetinAlani(
              controller: _sehir,
              label: 'Şehir / Bölge',
              icon: Icons.place_outlined,
              secenekler: _sehirOnerileri,
              hint: 'Bursa, İstanbul',
              validator: _zorunlu,
              coklu: true,
              sik: true,
            ),
          ),
          Padding(
            padding: const EdgeInsets.only(bottom: 2),
            child: TextFormField(
              controller: _tarih,
              readOnly: true,
              decoration: duzDekor(
                context,
                'Son başvuru tarihi',
                prefixIcon: Icons.event_outlined,
                suffixIcon: const Icon(Icons.calendar_month_outlined, size: 19),
                sik: true,
              ),
              onTap: _tarihSec,
              validator: (_) => _sonTarih == null ? 'Tarih seçin.' : null,
            ),
          ),
          _alan(
            _kaynak,
            'Kaynak bağlantısı',
            ikon: Icons.link_outlined,
            klavye: TextInputType.url,
            dogrulama: _zorunlu,
          ),
          const SizedBox(height: 4),
          Text(
            'Başvuru Şartları (isteğe bağlı)',
            style: TextStyle(
              fontSize: 12.5,
              fontWeight: FontWeight.w600,
              color: r.muted,
            ),
          ),
          const SizedBox(height: 2),
          Padding(
            padding: const EdgeInsets.only(bottom: 2),
            child: OneriliMetinAlani(
              controller: _bolum,
              label: 'Gerekli bölümler',
              icon: Icons.school_outlined,
              secenekler: _bolumOnerileri,
              hint: 'Bilgisayar Mühendisliği, Yazılım Mühendisliği',
              coklu: true,
              sik: true,
            ),
          ),
          Row(
            children: [
              Expanded(
                child: OneriliMetinAlani(
                  controller: _sinif,
                  label: 'Gerekli sınıflar',
                  icon: Icons.menu_book_outlined,
                  secenekler: _sinifOnerileri,
                  hint: '3. Sınıf, 4. Sınıf',
                  coklu: true,
                  sik: true,
                ),
              ),
              const SizedBox(width: 10),
              Expanded(
                child: _alan(
                  _not,
                  'Minimum not ortalaması',
                  ikon: Icons.grade_outlined,
                  klavye: const TextInputType.numberWithOptions(decimal: true),
                  dogrulama: _notDogrula,
                ),
              ),
            ],
          ),
          Padding(
            padding: const EdgeInsets.only(bottom: 2),
            child: DropdownButtonFormField<String>(
              key: ValueKey('dil-$_dil'),
              initialValue: _dil,
              isExpanded: true,
              isDense: true,
              decoration: duzDekor(
                context,
                'Dil seviyesi',
                prefixIcon: Icons.translate,
                sik: true,
              ),
              items: [
                for (final (deger, etiket) in dilSecenekleri)
                  DropdownMenuItem(
                    value: deger,
                    child: Text(
                      etiket,
                      maxLines: 1,
                      overflow: TextOverflow.ellipsis,
                    ),
                  ),
              ],
              onChanged: (deger) => setState(() => _dil = deger ?? ''),
            ),
          ),
          const SizedBox(height: 4),
          _alan(
            _aciklama,
            'Açıklama',
            ikon: Icons.notes_outlined,
            satir: null,
            dogrulama: _zorunlu,
          ),
          const SizedBox(height: 4),
          Row(
            children: [
              Expanded(
                child: OutlinedButton.icon(
                  onPressed: _kaydediliyor ? null : () => context.pop(false),
                  style: OutlinedButton.styleFrom(
                    padding: const EdgeInsets.symmetric(horizontal: 8),
                  ),
                  icon: const Icon(Icons.close_rounded, size: 17),
                  label: const Text(
                    'Vazgeç',
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                  ),
                ),
              ),
              const SizedBox(width: 10),
              Expanded(
                child: UygulamaButonu(
                  label: _duzenlenenId == null ? 'Fırsat Ekle' : 'Güncelle',
                  icon: _duzenlenenId == null
                      ? Icons.add_rounded
                      : Icons.save_outlined,
                  isLoading: _kaydediliyor,
                  onPressed: _kaydet,
                  padding: const EdgeInsets.symmetric(horizontal: 8),
                ),
              ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _kategoriSecenegi(String kategori) {
    final r = context.renk;
    final (bg, fg) = kategoriRenkleri(context, kategori);
    final secili = _kategori == kategori;

    return Material(
      color: secili ? bg : r.surface2,
      borderRadius: BorderRadius.circular(12),
      child: InkWell(
        borderRadius: BorderRadius.circular(12),
        onTap: () {
          setState(() {
            _kategori = kategori;
            _kategoriHata = false;
          });
        },
        child: Padding(
          padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 7),
          child: Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              Icon(
                kategoriIkonu(kategori),
                size: 17,
                color: secili ? fg : r.muted,
              ),
              const SizedBox(width: 6),
              Text(
                kategoriGorunenAd(kategori),
                style: TextStyle(
                  fontSize: 12.5,
                  fontWeight: secili ? FontWeight.w700 : FontWeight.w600,
                  color: secili ? fg : r.text,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
