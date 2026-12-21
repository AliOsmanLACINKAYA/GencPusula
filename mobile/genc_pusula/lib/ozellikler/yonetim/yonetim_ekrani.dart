import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/yardimcilar/tarih.dart';
import '../../cekirdek/bilesenler/uygulama_butonu.dart';
import '../../cekirdek/bilesenler/bos_durum.dart';
import '../../cekirdek/bilesenler/etiket_rozeti.dart';
import '../../cekirdek/bilesenler/kategori_ikonu.dart';
import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../cekirdek/bilesenler/metin_alani.dart';
import '../../paylasilan/modeller/firsat_ozeti.dart';

class YonetimEkrani extends StatefulWidget {
  const YonetimEkrani({super.key});

  @override
  State<YonetimEkrani> createState() => _AdminScreenState();
}

class _AdminScreenState extends State<YonetimEkrani> {
  final _form = GlobalKey<FormState>();
  final _baslik = TextEditingController();
  final _aciklama = TextEditingController();
  final _sehir = TextEditingController();
  final _kaynak = TextEditingController();
  final _tarih = TextEditingController();
  final _bolum = TextEditingController();
  final _sinif = TextEditingController();
  final _not = TextEditingController();
  final _dil = TextEditingController();

  final _kaydirma = ScrollController();

  List<FirsatOzeti> _firsatlar = [];
  List<String> _kategoriler = [];
  String? _kategori;
  DateTime? _sonTarih;
  int? _duzenlenenId;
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
    _dil,
  ];

  @override
  void initState() {
    super.initState();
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
      final firsatlar = await uygulamaDurumu.firsatlariGetir();
      final kategoriler = await uygulamaDurumu.kategorileriGetir();
      if (!mounted) return;
      setState(() {
        _firsatlar = firsatlar;
        _kategoriler = kategoriler;
      });
    } catch (e) {
      if (!mounted) return;
      if (_firsatlar.isEmpty) {
        setState(() => _yuklemeHatasi = _hata(e));
      } else {
        _mesaj(_hata(e));
      }
    } finally {
      if (mounted) setState(() => _yukleniyor = false);
    }
  }

  Future<void> _tarihSec() async {
    final bugun = DateTime.now();
    final ilk = DateTime(bugun.year, bugun.month, bugun.day);
    final secili = _sonTarih;
    final tarih = await showDatePicker(
      context: context,
      initialDate: secili == null || secili.isBefore(ilk) ? ilk : secili,
      firstDate: ilk,
      lastDate: bugun.add(const Duration(days: 365)),
    );
    if (tarih != null) {
      setState(() {
        _sonTarih = tarih;
        _tarih.text = trTarih(tarih);
      });
    }
  }

  Future<void> _kaydet() async {
    if (!_form.currentState!.validate()) return;

    final baglanti = Uri.tryParse(_kaynak.text.trim());
    if (baglanti == null ||
        (baglanti.scheme != 'http' && baglanti.scheme != 'https') ||
        baglanti.host.isEmpty) {
      _mesaj('Geçerli bir bağlantı girin.');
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
      'gerekliDilSeviyesi': _dil.text.trim(),
    };

    setState(() => _kaydediliyor = true);
    try {
      if (duzenleme) {
        await uygulamaDurumu.firsatGuncelle(_duzenlenenId!, govde);
      } else {
        await uygulamaDurumu.firsatEkle(govde);
      }
      if (!mounted) return;

      setState(_formuTemizle);
      _mesaj(duzenleme ? 'Fırsat güncellendi.' : 'Fırsat eklendi.');
      await _yukle();
    } catch (e) {
      if (!mounted) return;
      _mesaj(_hata(e));
    } finally {
      if (mounted) setState(() => _kaydediliyor = false);
    }
  }

  void _formuTemizle() {
    for (final kontrol in _kontroller) {
      kontrol.clear();
    }
    _kategori = null;
    _sonTarih = null;
    _duzenlenenId = null;
  }

  void _duzenle(FirsatOzeti firsat) {
    final tarih = firsat.sonBasvuruTarihi.toLocal();
    setState(() {
      _duzenlenenId = firsat.id;
      _kategori = _kategoriler.contains(firsat.firsatTuru)
          ? firsat.firsatTuru
          : null;
      _baslik.text = firsat.baslik;
      _aciklama.text = firsat.aciklama;
      _sehir.text = firsat.sehir;
      _kaynak.text = firsat.kaynakBaglantisi;
      _tarih.text = firsat.sonTarih;
      _sonTarih = DateTime(tarih.year, tarih.month, tarih.day);
      _bolum.text = firsat.gerekliBolum ?? '';
      _sinif.text = firsat.gerekliSinif ?? '';
      _not.text = firsat.minNotOrtalamasi?.toString() ?? '';
      _dil.text = firsat.gerekliDilSeviyesi ?? '';
    });
    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (!_kaydirma.hasClients) return;
      _kaydirma.animateTo(
        _kaydirma.position.maxScrollExtent,
        duration: const Duration(milliseconds: 300),
        curve: Curves.easeOut,
      );
    });
  }

  Future<void> _sil(FirsatOzeti firsat) async {
    final onay = await showDialog<bool>(
      context: context,
      builder: (context) => AlertDialog(
        title: const Text('Fırsatı sil'),
        content: Text('“${firsat.baslik}” kalıcı olarak silinsin mi?'),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(context, false),
            child: const Text('Vazgeç'),
          ),
          TextButton(
            onPressed: () => Navigator.pop(context, true),
            child: const Text('Sil'),
          ),
        ],
      ),
    );
    if (onay != true || !mounted) return;

    try {
      await uygulamaDurumu.firsatSil(firsat.id);
      if (!mounted) return;
      if (_duzenlenenId == firsat.id) setState(_formuTemizle);
      _mesaj('Fırsat silindi.');
      await _yukle();
    } catch (e) {
      if (!mounted) return;
      _mesaj(_hata(e));
    }
  }

  Future<void> _onayla(FirsatOzeti firsat, String durum) async {
    if (firsat.onayDurumu == durum) return;
    try {
      await uygulamaDurumu.firsatOnayla(firsat.id, durum);
      if (!mounted) return;
      _mesaj('Onay durumu güncellendi.');
      await _yukle();
    } catch (e) {
      if (!mounted) return;
      _mesaj(_hata(e));
    }
  }

  String? _zorunlu(String? deger) =>
      deger == null || deger.trim().isEmpty ? 'Bu alan zorunludur.' : null;

  String _hata(Object hata) =>
      hataMesaji(hata, 'Bir hata oluştu. Tekrar dene.');

  void _mesaj(String metin) {
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(metin)));
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Yönetim'),
        actions: [
          IconButton(
            onPressed: _yukle,
            tooltip: 'Yenile',
            icon: const Icon(Icons.refresh),
          ),
        ],
      ),
      body: DuyarliGovde(
        maxWidth: 900,
        child: _yukleniyor
            ? const Center(child: CircularProgressIndicator())
            : _yuklemeHatasi != null
            ? BosDurum(
                icon: Icons.cloud_off_rounded,
                title: 'Fırsatlar yüklenemedi',
                message: _yuklemeHatasi!,
                actionLabel: 'Tekrar dene',
                onAction: _yukle,
              )
            : ListView(
                controller: _kaydirma,
                padding: const EdgeInsets.all(16),
                children: [
                  Text(
                    'Fırsatlar (${_firsatlar.length})',
                    style: Theme.of(context).textTheme.titleLarge,
                  ),
                  const SizedBox(height: 8),
                  for (final firsat in _firsatlar) _satir(firsat),
                  const Divider(height: 32),
                  Text(
                    _duzenlenenId == null
                        ? 'Yeni Fırsat Ekle'
                        : 'Fırsatı Düzenle',
                    style: Theme.of(context).textTheme.titleLarge,
                  ),
                  const SizedBox(height: 12),
                  _formAlani(),
                ],
              ),
      ),
    );
  }

  Widget _satir(FirsatOzeti firsat) {
    return ListTile(
      contentPadding: EdgeInsets.zero,
      onTap: () => context.push('/firsat/${firsat.id}'),
      title: Text(firsat.baslik, maxLines: 2, overflow: TextOverflow.ellipsis),
      subtitle: Wrap(
        spacing: 8,
        runSpacing: 4,
        crossAxisAlignment: WrapCrossAlignment.center,
        children: [
          if (firsat.onayDurumu.isNotEmpty)
            EtiketRozeti(
              text: firsat.onayDurumu,
              color: firsat.onayDurumu == 'Onaylı'
                  ? Renkler.success
                  : Renkler.accent,
              buyuk: true,
            ),
          Text(
            firsat.sonTarih,
            style: const TextStyle(fontSize: 12, color: Renkler.muted),
          ),
          if (firsat.sonKontrolTarihi != null)
            Text(
              'Son kontrol: ${firsat.sonKontrol}',
              style: const TextStyle(
                fontSize: 12,
                color: Renkler.muted,
                fontWeight: FontWeight.w700,
              ),
            ),
        ],
      ),
      trailing: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          IconButton(
            onPressed: () => _duzenle(firsat),
            tooltip: 'Düzenle',
            icon: const Icon(Icons.edit_outlined),
          ),
          PopupMenuButton<String>(
            tooltip: 'Onay ve silme',
            onSelected: (deger) {
              if (deger == 'sil') {
                _sil(firsat);
              } else {
                _onayla(firsat, deger);
              }
            },
            itemBuilder: (context) => const [
              PopupMenuItem(value: 'Onaylı', child: Text('Onayla')),
              PopupMenuItem(value: 'Reddedildi', child: Text('Reddet')),
              PopupMenuItem(
                value: 'Onay Bekliyor',
                child: Text('Onay bekliyor'),
              ),
              PopupMenuItem(value: 'sil', child: Text('Sil')),
            ],
          ),
        ],
      ),
    );
  }

  Widget _alan(
    TextEditingController kontrol,
    String etiket, {
    String? ipucu,
    TextInputType? klavye,
    String? Function(String?)? dogrulama,
    int satir = 1,
  }) => Padding(
    padding: const EdgeInsets.only(bottom: 12),
    child: UygulamaMetinAlani(
      controller: kontrol,
      label: etiket,
      hint: ipucu,
      keyboardType: klavye,
      validator: dogrulama,
      maxLines: satir,
    ),
  );

  Widget _formAlani() {
    return Form(
      key: _form,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          DropdownButtonFormField<String>(
            key: ValueKey(_kategori ?? 'secilmedi'),
            initialValue: _kategori,
            decoration: const InputDecoration(labelText: 'Kategori'),
            items: [
              for (final kategori in _kategoriler)
                DropdownMenuItem(
                  value: kategori,
                  child: Text(kategoriGorunenAd(kategori)),
                ),
            ],
            onChanged: (deger) => setState(() => _kategori = deger),
            validator: (deger) => deger == null ? 'Kategori seçin.' : null,
          ),
          const SizedBox(height: 12),
          _alan(_baslik, 'Başlık', dogrulama: _zorunlu),
          _alan(_aciklama, 'Açıklama', satir: 3, dogrulama: _zorunlu),
          _alan(_sehir, 'Şehir / Bölge', dogrulama: _zorunlu),
          TextFormField(
            controller: _tarih,
            readOnly: true,
            decoration: const InputDecoration(
              labelText: 'Son başvuru tarihi',
              suffixIcon: Icon(Icons.calendar_today_outlined),
            ),
            onTap: _tarihSec,
            validator: (_) => _sonTarih == null ? 'Tarih seçin.' : null,
          ),
          const SizedBox(height: 12),
          _alan(
            _kaynak,
            'Kaynak bağlantısı',
            klavye: TextInputType.url,
            dogrulama: _zorunlu,
          ),
          ExpansionTile(
            title: const Text('Şartlar (isteğe bağlı)'),
            children: [
              _alan(
                _bolum,
                'Gerekli bölümler',
                ipucu: 'Bilgisayar Mühendisliği, Yazılım Mühendisliği',
              ),
              _alan(_sinif, 'Gerekli sınıflar', ipucu: '3. Sınıf, 4. Sınıf'),
              _alan(
                _not,
                'Minimum not ortalaması',
                klavye: TextInputType.number,
              ),
              _alan(_dil, 'Dil seviyesi', ipucu: 'B1'),
            ],
          ),
          LayoutBuilder(
            builder: (context, constraints) {
              final vazgec = OutlinedButton.icon(
                onPressed: _kaydediliyor
                    ? null
                    : () => setState(_formuTemizle),
                style: OutlinedButton.styleFrom(
                  padding: const EdgeInsets.symmetric(horizontal: 10),
                ),
                icon: const Icon(Icons.close, size: 18),
                label: const Text('Vazgeç'),
              );
              final kaydet = UygulamaButonu(
                label: _duzenlenenId == null ? 'Fırsat Ekle' : 'Güncelle',
                icon: _duzenlenenId == null
                    ? Icons.add
                    : Icons.save_outlined,
                isLoading: _kaydediliyor,
                onPressed: _kaydet,
                padding: const EdgeInsets.symmetric(horizontal: 10),
              );
              if (constraints.maxWidth < 400) {
                return Column(
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [vazgec, const SizedBox(height: 8), kaydet],
                );
              }
              return Row(
                children: [
                  Expanded(child: vazgec),
                  const SizedBox(width: 12),
                  Expanded(child: kaydet),
                ],
              );
            },
          ),
        ],
      ),
    );
  }
}
