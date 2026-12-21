import 'dart:async';

import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../cekirdek/yardimcilar/mesaj.dart';
import '../../cekirdek/bilesenler/bolum_basligi.dart';
import '../../cekirdek/bilesenler/basvuru_alani.dart';
import '../../cekirdek/bilesenler/bos_durum.dart';
import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../cekirdek/bilesenler/etiket_rozeti.dart';
import '../../cekirdek/bilesenler/kategori_ikonu.dart';
import '../../cekirdek/bilesenler/kaydet_ikonu.dart';
import '../../cekirdek/bilesenler/menu_secim.dart';
import '../../cekirdek/bilesenler/yukari_cik_butonu.dart';
import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/yardimcilar/baglanti.dart';
import '../../paylasilan/modeller/firsat_ozeti.dart';
import '../../paylasilan/modeller/kayitli_firsat.dart';
import '../../paylasilan/modeller/kontrol_maddesi.dart';

class FirsatDetayEkrani extends StatefulWidget {
  const FirsatDetayEkrani({super.key, required this.id});

  final int id;

  @override
  State<FirsatDetayEkrani> createState() => _FirsatDetayEkraniState();
}

class _FirsatDetayEkraniState extends State<FirsatDetayEkrani> {
  final _kaydirma = ScrollController();
  final _notKontrol = TextEditingController();
  final _notOdak = FocusNode();
  Timer? _notZamanlayici;
  late Future<FirsatOzeti> _firsat;
  KayitliFirsat? _kayit;
  List<KontrolMaddesi> _kontrol = [];
  bool _kayitYukleniyor = false;
  bool _guncelleniyor = false;
  bool _notKaydediliyor = false;
  bool _notDirty = false;
  bool _kontrolYukleniyor = true;
  bool _kontrolHata = false;
  final Set<int> _kontrolIslenenler = {};

  KayitliFirsat? _onbellekKayit(int id) {
    for (final kayit in uygulamaDurumu.kayitliFirsatlarOnbellek) {
      if (kayit.firsatId == id) return kayit;
    }
    return null;
  }

  @override
  void initState() {
    super.initState();
    _firsat = uygulamaDurumu.firsatDetayGetir(widget.id);
    _kayit = _onbellekKayit(widget.id);
    if (_kayit != null) _notKontrol.text = _kayit!.kisiselNotlar ?? '';
    _kayitYukle();
    _kontrolYukle();
    _notOdak.addListener(_notOdakDegisti);
    uygulamaDurumu.addListener(_kayitDinle);
  }

  @override
  void didUpdateWidget(covariant FirsatDetayEkrani oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.id != widget.id) {
      _firsat = uygulamaDurumu.firsatDetayGetir(widget.id);
      _kayit = _onbellekKayit(widget.id);
      _kontrol = [];
      _notZamanlayici?.cancel();
      _notKontrol.clear();
      _notDirty = false;
      _kayitYukle();
      _kontrolYukle();
    }
  }

  @override
  void dispose() {
    _notZamanlayici?.cancel();
    _notOdak.removeListener(_notOdakDegisti);
    _notOdak.dispose();
    _notKontrol.dispose();
    uygulamaDurumu.removeListener(_kayitDinle);
    _kaydirma.dispose();
    super.dispose();
  }

  void _kayitDinle() {
    if (_notKaydediliyor) return;
    if (uygulamaDurumu.kayitliMi(widget.id) != (_kayit != null)) {
      _kayitYukle();
    }
  }

  Future<void> _kayitYukle() async {
    if (_kayitYukleniyor) return;
    _kayitYukleniyor = true;
    try {
      final liste = await uygulamaDurumu.kayitliFirsatlariGetir();
      if (!mounted) return;
      KayitliFirsat? bulunan;
      for (final kayit in liste) {
        if (kayit.firsatId == widget.id) {
          bulunan = kayit;
          break;
        }
      }
      setState(() => _kayit = bulunan);
      if (!_notDirty && !_notOdak.hasFocus) {
        final not = bulunan?.kisiselNotlar ?? '';
        if (_notKontrol.text != not) _notKontrol.text = not;
      }
    } catch (_) {
    } finally {
      _kayitYukleniyor = false;
    }
  }

  Future<void> _kontrolYukle() async {
    if (mounted) {
      setState(() {
        _kontrolYukleniyor = true;
        _kontrolHata = false;
      });
    }
    try {
      final liste = await uygulamaDurumu.kontrolListesiGetir(widget.id);
      if (!mounted) return;
      setState(() {
        _kontrol = liste;
        _kontrolHata = false;
      });
    } catch (_) {
      if (!mounted) return;
      setState(() => _kontrolHata = true);
    } finally {
      if (mounted) setState(() => _kontrolYukleniyor = false);
    }
  }

  Future<void> _guncelle({
    String? basvuruDurumu,
    String? kisiselNotlar,
    bool notMu = false,
  }) async {
    final kayit = _kayit;
    if (kayit == null || _guncelleniyor) return;
    _guncelleniyor = true;
    try {
      final sonuc = await uygulamaDurumu.kayitGuncelle(
        kayit,
        basvuruDurumu: basvuruDurumu,
        kisiselNotlar: kisiselNotlar,
      );
      if (!mounted) return;
      setState(() => _kayit = sonuc);
      if (notMu) mesajGoster(context, 'Kişisel not kaydedildi.');
    } catch (e) {
      if (!mounted) return;
      mesajGoster(context, hataMesaji(e, 'Kayıt güncellenemedi. Tekrar dene.'));
    } finally {
      _guncelleniyor = false;
    }
  }

  Future<void> _durumSec(String durum) async {
    final kayit = _kayit;
    if (kayit != null) {
      await _guncelle(basvuruDurumu: durum);
      return;
    }
    if (_guncelleniyor) return;
    _guncelleniyor = true;
    try {
      final olusan = await uygulamaDurumu.firsatKaydet(widget.id);
      final guncel = await uygulamaDurumu.kayitGuncelle(
        olusan,
        basvuruDurumu: durum,
      );
      if (!mounted) return;
      setState(() => _kayit = guncel);
    } catch (e) {
      if (!mounted) return;
      _hataGoster(e, 'Başvuru durumu güncellenemedi. Tekrar dene.');
    } finally {
      _guncelleniyor = false;
    }
  }

  void _notDegisti() {
    _notDirty = true;
    _notZamanlayici?.cancel();
    _notZamanlayici = Timer(const Duration(milliseconds: 700), _notKaydet);
  }

  void _notOdakDegisti() {
    if (_notOdak.hasFocus) return;
    _notZamanlayici?.cancel();
    _notKaydet();
  }

  Future<void> _notKaydet() async {
    if (!_notDirty || _notKaydediliyor) return;
    final metin = _notKontrol.text.trim();
    var kayit = _kayit;
    if (kayit == null && metin.isEmpty) {
      _notDirty = false;
      return;
    }
    if (kayit != null && (kayit.kisiselNotlar ?? '').trim() == metin) {
      _notDirty = false;
      return;
    }
    _notDirty = false;
    _notKaydediliyor = true;
    try {
      kayit ??= await uygulamaDurumu.firsatKaydet(widget.id);
      final guncel = await uygulamaDurumu.kayitGuncelle(
        kayit,
        kisiselNotlar: metin,
      );
      if (!mounted) return;
      setState(() => _kayit = guncel);
    } catch (e) {
      _notDirty = _notKontrol.text.trim() != metin;
      if (!mounted) return;
      _hataGoster(e, 'Kişisel not kaydedilemedi. Tekrar dene.');
    } finally {
      _notKaydediliyor = false;
      if (_notDirty && mounted) {
        _notZamanlayici?.cancel();
        _notZamanlayici = Timer(const Duration(milliseconds: 700), _notKaydet);
      }
    }
  }

  Future<void> _kontrolDegistir(KontrolMaddesi madde) async {
    if (_kontrolIslenenler.contains(madde.id)) return;
    setState(() => _kontrolIslenenler.add(madde.id));
    try {
      final guncel = await uygulamaDurumu.kontrolMaddesiDegistir(
        widget.id,
        madde.id,
      );
      if (!mounted) return;
      setState(() {
        final i = _kontrol.indexWhere((m) => m.id == madde.id);
        if (i >= 0) _kontrol[i] = guncel;
      });
    } catch (e) {
      if (!mounted) return;
      mesajGoster(
        context,
        hataMesaji(e, 'Kontrol adımı güncellenemedi. Tekrar dene.'),
      );
    } finally {
      if (mounted) setState(() => _kontrolIslenenler.remove(madde.id));
    }
  }

  Future<void> _kontrolSifirla() async {
    if (_kontrol.any((m) => m.tamamlandiMi) == false) return;
    try {
      await uygulamaDurumu.kontrolListesiSifirla(widget.id);
      if (!mounted) return;
      setState(() {
        _kontrol = [
          for (final madde in _kontrol)
            KontrolMaddesi(
              id: madde.id,
              baslik: madde.baslik,
              aciklama: madde.aciklama,
            ),
        ];
      });
      mesajGoster(context, 'Kontrol listesi işaretleri temizlendi.');
    } catch (e) {
      if (!mounted) return;
      mesajGoster(
        context,
        hataMesaji(e, 'İşaretler temizlenemedi. Tekrar dene.'),
      );
    }
  }

  void _hataGoster(Object e, String varsayilan) {
    if (e is ApiHatasi && e.kod == 'ProfilGerekli') {
      mesajGoster(
        context,
        e.mesaj,
        aksiyon: SnackBarAction(
          label: 'Profil',
          onPressed: () => context.go('/profile'),
        ),
      );
    } else {
      mesajGoster(context, hataMesaji(e, varsayilan));
    }
  }

  void _yenile() {
    setState(() {
      _firsat = uygulamaDurumu.firsatDetayGetir(widget.id);
      _kayit = null;
      _kontrol = [];
    });
    _kayitYukle();
    _kontrolYukle();
  }

  @override
  Widget build(BuildContext context) {
    return FutureBuilder<FirsatOzeti>(
      future: _firsat,
      initialData: uygulamaDurumu.firsatDetayOnbellek(widget.id),
      builder: (context, snapshot) {
        final firsat = snapshot.data;

        return Scaffold(
          appBar: AppBar(
            toolbarHeight: firsat == null ? null : 68,
            title: firsat == null
                ? const SizedBox.shrink()
                : Row(
                    children: [
                      KategoriIkonu(kategori: firsat.firsatTuru, boyut: 34),
                      const SizedBox(width: 8),
                      Expanded(
                        child: Text(
                          firsat.baslik,
                          maxLines: 2,
                          overflow: TextOverflow.ellipsis,
                          style: const TextStyle(height: 1.2),
                        ),
                      ),
                    ],
                  ),
            actions: [
              if (uygulamaDurumu.yoneticiMi && firsat != null)
                IconButton(
                  onPressed: () async {
                    final degisti = await context.push<bool>(
                      '/admin/firsat',
                      extra: firsat,
                    );
                    if (degisti == true && mounted) _yenile();
                  },
                  tooltip: 'İlanı Düzenle',
                  iconSize: 21,
                  icon: const Icon(Icons.edit_outlined),
                ),
              KaydetIkonu(
                firsatId: widget.id,
                iconSize: 23,
                kompakt: false,
                color: Theme.of(context).colorScheme.onSurface,
                kaydetmeMesaji: 'Fırsat kaydedildi.',
                kaldirmaMesaji: 'Fırsat kaydedilenlerden kaldırıldı.',
                zatenKayitliMesajiniGoster: true,
                profilAksiyonu: () => context.go('/profile'),
              ),
            ],
          ),
          body: DuyarliGovde(maxWidth: 760, child: _govde(snapshot)),
          floatingActionButton: YukariCikButonu(controller: _kaydirma),
        );
      },
    );
  }

  Widget _govde(AsyncSnapshot<FirsatOzeti> snapshot) {
    final firsat = snapshot.data;
    if (firsat == null) {
      if (snapshot.connectionState == ConnectionState.waiting) {
        return const Center(child: CircularProgressIndicator());
      }
      if (snapshot.hasError) {
        return BosDurum(
          icon: Icons.cloud_off_rounded,
          title: 'Fırsat yüklenemedi',
          message: hataMesaji(
            snapshot.error!,
            'Fırsat yüklenemedi. Tekrar dene.',
          ),
          actionLabel: 'Tekrar dene',
          onAction: _yenile,
        );
      }
      return BosDurum(
        icon: Icons.search_off_rounded,
        title: 'Fırsat bulunamadı',
        message: 'Bu ilan kaldırılmış veya hiç var olmamış olabilir.',
        actionLabel: 'Tekrar dene',
        onAction: _yenile,
      );
    }

    return _detay(firsat);
  }

  Widget _detay(FirsatOzeti firsat) {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;
    final kayit = _kayit;
    final sartlar = _sartlar(firsat);
    final yakin = firsat.sonTarihYakin;

    return ListView(
      controller: _kaydirma,
      padding: const EdgeInsets.fromLTRB(14, 10, 14, 76),
      children: [
        if (firsat.onayDurumu.isNotEmpty) ...[
          Align(
            alignment: Alignment.centerLeft,
            child: EtiketRozeti(
              text: firsat.onayDurumu,
              icon: onayIkonu(firsat.onayDurumu),
              color: switch (firsat.onayDurumu) {
                'Onaylı' => r.success,
                'Reddedildi' => r.error,
                _ => r.warning,
              },
              buyuk: true,
            ),
          ),
          const SizedBox(height: 10),
        ],
        Card(
          child: Padding(
            padding: const EdgeInsets.fromLTRB(12, 4, 12, 10),
            child: Column(
              children: [
                _bilgiSatiri(Icons.place_outlined, 'Konum', firsat.sehir),
                Divider(height: 1, color: r.border),
                _bilgiSatiri(
                  Icons.event_outlined,
                  'Son başvuru',
                  firsat.sonTarih,
                  degerRengi: yakin ? r.error : null,
                  kalin: yakin,
                ),
                Divider(height: 1, color: r.border),
                Padding(
                  padding: const EdgeInsets.symmetric(vertical: 6),
                  child: Row(
                    children: [
                      Icon(
                        basvuruDurumuIkonu(kayit?.basvuruDurumu),
                        size: 16,
                        color: r.muted,
                      ),
                      const SizedBox(width: 7),
                      Expanded(
                        child: Text(
                          'Başvuru durumu',
                          style: textTheme.bodyMedium?.copyWith(
                            fontSize: 13,
                            color: r.muted,
                            fontWeight: FontWeight.w500,
                          ),
                        ),
                      ),
                      const SizedBox(width: 8),
                      MenuSecim(
                        deger: kayit?.basvuruDurumu ?? '',
                        etiket: (kayit?.basvuruDurumu ?? '').isEmpty
                            ? 'Durum seç'
                            : kayit!.basvuruDurumu,
                        ikon: basvuruDurumuIkonu(kayit?.basvuruDurumu),
                        arac: 'Başvuru durumu',
                        secenekler: basvuruDurumuSecenekleri,
                        onSecim: _durumSec,
                      ),
                    ],
                  ),
                ),
                if (firsat.sonKontrolTarihi != null) ...[
                  Divider(height: 1, color: r.border),
                  _bilgiSatiri(
                    Icons.history_rounded,
                    'Son kontrol',
                    firsat.sonKontrol,
                    kalin: true,
                  ),
                ],
                if (firsat.kaynakBaglantisi.trim().isNotEmpty) ...[
                  Divider(height: 1, color: r.border),
                  InkWell(
                    borderRadius: BorderRadius.circular(10),
                    onTap: () => kaynakGoster(context, firsat.kaynakBaglantisi),
                    child: Padding(
                      padding: const EdgeInsets.symmetric(vertical: 8),
                      child: Row(
                        children: [
                          Icon(Icons.link_rounded, size: 16, color: r.muted),
                          const SizedBox(width: 7),
                          Expanded(
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text(
                                  'Resmi kaynak',
                                  style: textTheme.bodySmall?.copyWith(
                                    fontSize: 11.5,
                                    color: r.muted,
                                  ),
                                ),
                                const SizedBox(height: 1),
                                Text(
                                  firsat.kaynakBaglantisi.trim(),
                                  maxLines: 1,
                                  overflow: TextOverflow.ellipsis,
                                  style: textTheme.bodyMedium?.copyWith(
                                    fontSize: 13,
                                    fontWeight: FontWeight.w600,
                                    color: r.heading,
                                  ),
                                ),
                              ],
                            ),
                          ),
                          const SizedBox(width: 6),
                          Icon(
                            Icons.open_in_new_rounded,
                            size: 16,
                            color: r.muted,
                          ),
                        ],
                      ),
                    ),
                  ),
                ],
              ],
            ),
          ),
        ),
        if (sartlar.isNotEmpty) ...[
          const SizedBox(height: 14),
          const BolumBasligi(Icons.checklist_rounded, 'Başvuru Şartları'),
          const SizedBox(height: 6),
          Card(
            child: Padding(
              padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
              child: Column(
                children: [
                  for (var i = 0; i < sartlar.length; i++) ...[
                    if (i > 0) Divider(height: 1, color: r.border),
                    Padding(
                      padding: const EdgeInsets.symmetric(vertical: 8),
                      child: Row(
                        children: [
                          Icon(
                            sartlar[i].$1,
                            size: 16,
                            color: sartlar[i].$3 ?? r.muted,
                          ),
                          const SizedBox(width: 8),
                          Expanded(
                            child: Text(
                              sartlar[i].$2,
                              style: textTheme.bodyMedium?.copyWith(
                                fontSize: 13.5,
                                fontWeight: sartlar[i].$3 != null
                                    ? FontWeight.w700
                                    : FontWeight.w500,
                                color: sartlar[i].$3 ?? r.text,
                              ),
                            ),
                          ),
                          if (sartlar[i].$3 != null) ...[
                            const SizedBox(width: 6),
                            Icon(
                              sartlar[i].$3 == r.error
                                  ? Icons.cancel_rounded
                                  : Icons.check_circle_rounded,
                              size: 16,
                              color: sartlar[i].$3,
                            ),
                          ],
                        ],
                      ),
                    ),
                  ],
                ],
              ),
            ),
          ),
        ],
        const SizedBox(height: 14),
        const BolumBasligi(Icons.notes_rounded, 'Açıklama'),
        const SizedBox(height: 6),
        Card(
          child: Padding(
            padding: const EdgeInsets.all(12),
            child: Text(
              firsat.aciklama.trim().isEmpty
                  ? 'Açıklama belirtilmemiş.'
                  : firsat.aciklama,
              style: textTheme.bodyMedium?.copyWith(
                fontSize: 13.5,
                height: 1.5,
              ),
            ),
          ),
        ),
        const SizedBox(height: 14),
        const BolumBasligi(Icons.sticky_note_2_outlined, 'Kişisel Not'),
        const SizedBox(height: 6),
        Container(
          padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
          decoration: BoxDecoration(
            color: r.surface,
            borderRadius: BorderRadius.circular(12),
          ),
          child: TextField(
            controller: _notKontrol,
            focusNode: _notOdak,
            onChanged: (_) => _notDegisti(),
            onTapOutside: (_) => FocusManager.instance.primaryFocus?.unfocus(),
            maxLines: null,
            minLines: 2,
            maxLength: 1000,
            style: textTheme.bodyMedium?.copyWith(fontSize: 13.5),
            decoration: InputDecoration(
              hintText: 'Bu fırsatla ilgili notunu yaz...',
              filled: false,
              border: InputBorder.none,
              enabledBorder: InputBorder.none,
              focusedBorder: InputBorder.none,
              disabledBorder: InputBorder.none,
              errorBorder: InputBorder.none,
              focusedErrorBorder: InputBorder.none,
              counterText: '',
              contentPadding: const EdgeInsets.symmetric(
                horizontal: 2,
                vertical: 6,
              ),
              hintStyle: textTheme.bodySmall?.copyWith(
                color: r.muted,
                fontSize: 13,
              ),
            ),
          ),
        ),
        const SizedBox(height: 14),
        _kontrolBolumu(),
      ],
    );
  }

  Widget _kontrolBolumu() {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;
    final toplam = _kontrol.length;
    final tamam = _kontrol.where((m) => m.tamamlandiMi).length;
    final hepsiTamam = toplam > 0 && tamam == toplam;

    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        BolumBasligi(
          Icons.task_alt_rounded,
          'Başvuru Kontrol Listesi',
          trailing: Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              if (toplam > 0)
                Text(
                  '$tamam/$toplam',
                  style: TextStyle(
                    fontSize: 12,
                    fontWeight: FontWeight.w700,
                    color: hepsiTamam ? r.success : r.muted,
                  ),
                ),
              SizedBox(
                width: 32,
                height: 30,
                child: Opacity(
                  opacity: tamam > 0 ? 1 : 0,
                  child: IgnorePointer(
                    ignoring: tamam == 0,
                    child: IconButton(
                      onPressed: _kontrolSifirla,
                      tooltip: 'İşaretleri Temizle',
                      padding: EdgeInsets.zero,
                      iconSize: 18,
                      icon: const Icon(Icons.restart_alt_rounded),
                    ),
                  ),
                ),
              ),
            ],
          ),
        ),
        const SizedBox(height: 6),
        if (_kontrolYukleniyor && _kontrol.isEmpty)
          const Card(
            child: Padding(
              padding: EdgeInsets.all(16),
              child: Center(
                child: SizedBox(
                  width: 18,
                  height: 18,
                  child: CircularProgressIndicator(strokeWidth: 2),
                ),
              ),
            ),
          )
        else if (_kontrolHata && _kontrol.isEmpty)
          Card(
            child: Padding(
              padding: const EdgeInsets.fromLTRB(12, 8, 8, 8),
              child: Row(
                children: [
                  Expanded(
                    child: Text(
                      'Kontrol listesi yüklenemedi.',
                      style: textTheme.bodySmall?.copyWith(color: r.muted),
                    ),
                  ),
                  TextButton(
                    onPressed: _kontrolYukle,
                    child: const Text('Tekrar dene'),
                  ),
                ],
              ),
            ),
          )
        else
          Card(
            child: Column(
              children: [
                for (var i = 0; i < _kontrol.length; i++) ...[
                  if (i > 0) Divider(height: 1, color: r.border, indent: 38),
                  _kontrolSatiri(_kontrol[i]),
                ],
              ],
            ),
          ),
      ],
    );
  }

  Widget _kontrolSatiri(KontrolMaddesi madde) {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;
    final isleniyor = _kontrolIslenenler.contains(madde.id);
    final aciklama = madde.aciklama?.trim() ?? '';

    return InkWell(
      onTap: isleniyor ? null : () => _kontrolDegistir(madde),
      child: Padding(
        padding: const EdgeInsets.fromLTRB(6, 7, 10, 7),
        child: Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            SizedBox(
              width: 26,
              height: 26,
              child: isleniyor
                  ? const Padding(
                      padding: EdgeInsets.all(5),
                      child: CircularProgressIndicator(strokeWidth: 2),
                    )
                  : Checkbox(
                      value: madde.tamamlandiMi,
                      onChanged: (_) => _kontrolDegistir(madde),
                    ),
            ),
            const SizedBox(width: 6),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    madde.baslik,
                    style: textTheme.bodyMedium?.copyWith(
                      fontSize: 13.2,
                      fontWeight: FontWeight.w600,
                      height: 1.3,
                      color: madde.tamamlandiMi ? r.muted : r.heading,
                      decoration: madde.tamamlandiMi
                          ? TextDecoration.lineThrough
                          : null,
                    ),
                  ),
                  if (aciklama.isNotEmpty)
                    Padding(
                      padding: const EdgeInsets.only(top: 2),
                      child: Text(
                        aciklama,
                        style: textTheme.bodySmall?.copyWith(
                          fontSize: 11.5,
                          color: r.muted,
                          height: 1.35,
                        ),
                      ),
                    ),
                ],
              ),
            ),
            if (madde.tamamlanmaTarihi != null) ...[
              const SizedBox(width: 6),
              Column(
                mainAxisSize: MainAxisSize.min,
                crossAxisAlignment: CrossAxisAlignment.end,
                children: [
                  Text(
                    madde.tamamlanmaGunu,
                    style: TextStyle(
                      fontSize: 10.5,
                      fontWeight: FontWeight.w700,
                      color: r.success,
                    ),
                  ),
                  Text(
                    madde.tamamlanmaSaati,
                    style: TextStyle(
                      fontSize: 10.5,
                      fontWeight: FontWeight.w700,
                      color: r.success,
                    ),
                  ),
                ],
              ),
            ],
          ],
        ),
      ),
    );
  }

  List<(IconData, String, Color?)> _sartlar(FirsatOzeti firsat) {
    final r = context.renk;
    final karsilananlar = firsat.uygunluk.karsilananlar.toSet();
    final karsilanmayanlar = firsat.uygunluk.karsilanmayanlar.toSet();

    Color? renk(String anahtar) => karsilanmayanlar.contains(anahtar)
        ? r.error
        : karsilananlar.contains(anahtar)
        ? r.success
        : null;

    return [
      if ((firsat.gerekliBolum ?? '').trim().isNotEmpty)
        (Icons.school_outlined, firsat.gerekliBolum!.trim(), renk('bolum')),
      if ((firsat.gerekliSinif ?? '').trim().isNotEmpty)
        (Icons.menu_book_outlined, firsat.gerekliSinif!.trim(), renk('sinif')),
      if (firsat.minNotOrtalamasi != null)
        (
          Icons.grade_outlined,
          firsat.minNotOrtalamasi!.toStringAsFixed(2),
          renk('not'),
        ),
      if ((firsat.gerekliDilSeviyesi ?? '').trim().isNotEmpty)
        (Icons.translate, firsat.gerekliDilSeviyesi!.trim(), renk('dil')),
    ];
  }

  Widget _bilgiSatiri(
    IconData icon,
    String etiket,
    String deger, {
    Color? degerRengi,
    bool kalin = false,
  }) {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;
    final agirlik = kalin ? FontWeight.w700 : FontWeight.w500;

    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 8),
      child: Row(
        children: [
          Icon(icon, size: 16, color: kalin ? r.heading : r.muted),
          const SizedBox(width: 7),
          Expanded(
            child: Text(
              etiket,
              style: textTheme.bodyMedium?.copyWith(
                fontSize: 13,
                color: r.muted,
                fontWeight: kalin ? FontWeight.w700 : FontWeight.w500,
              ),
            ),
          ),
          const SizedBox(width: 8),
          Expanded(
            child: Text(
              deger,
              textAlign: TextAlign.right,
              style: textTheme.bodyMedium?.copyWith(
                fontSize: 13,
                color: degerRengi ?? (kalin ? r.heading : r.text),
                fontWeight: agirlik,
              ),
            ),
          ),
        ],
      ),
    );
  }
}
