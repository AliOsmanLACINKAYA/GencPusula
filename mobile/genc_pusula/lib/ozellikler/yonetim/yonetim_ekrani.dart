import 'dart:async';

import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../cekirdek/yardimcilar/mesaj.dart';
import '../../cekirdek/bilesenler/arama_alani.dart';
import '../../cekirdek/bilesenler/bos_durum.dart';
import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../cekirdek/bilesenler/kategori_ikonu.dart';
import '../../cekirdek/bilesenler/menu_secim.dart';
import '../../cekirdek/bilesenler/yukari_cik_butonu.dart';
import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/yardimcilar/baglanti.dart';
import '../../cekirdek/yardimcilar/metin.dart';
import '../../paylasilan/modeller/firsat_ozeti.dart';

class YonetimEkrani extends StatefulWidget {
  const YonetimEkrani({super.key});

  @override
  State<YonetimEkrani> createState() => _YonetimEkraniState();
}

class _YonetimEkraniState extends State<YonetimEkrani> {
  final _arama = TextEditingController();
  final _kaydirma = ScrollController();

  List<FirsatOzeti> _firsatlar = [];
  bool _yukleniyor = true;
  String? _yuklemeHatasi;
  String _aramaMetni = '';
  String _onayFiltresi = '';
  Timer? _aramaZamanlayici;

  @override
  void initState() {
    super.initState();
    _arama.addListener(_aramaDegisti);
    _yukle();
  }

  @override
  void dispose() {
    _aramaZamanlayici?.cancel();
    _arama.removeListener(_aramaDegisti);
    _arama.dispose();
    _kaydirma.dispose();
    super.dispose();
  }

  void _aramaDegisti() {
    _aramaZamanlayici?.cancel();
    if (mounted) setState(() {});
    _aramaZamanlayici = Timer(const Duration(seconds: 1), () {
      if (mounted) setState(() => _aramaMetni = _arama.text.trim());
    });
  }

  Future<void> _yukle() async {
    setState(() {
      if (_firsatlar.isEmpty) _yukleniyor = true;
      _yuklemeHatasi = null;
    });
    try {
      final firsatlar = await uygulamaDurumu.firsatlariGetir();
      if (!mounted) return;
      setState(() => _firsatlar = firsatlar);
    } catch (e) {
      if (!mounted) return;
      if (_firsatlar.isEmpty) {
        setState(() => _yuklemeHatasi = _hata(e));
      } else {
        mesajGoster(context, _hata(e));
      }
    } finally {
      if (mounted) setState(() => _yukleniyor = false);
    }
  }

  Future<void> _yeniFirsat() async {
    FocusManager.instance.primaryFocus?.unfocus();
    final eklendi = await context.push<bool>('/admin/firsat');
    if (eklendi == true && mounted) await _yukle();
  }

  Future<void> _duzenle(FirsatOzeti firsat) async {
    final guncellendi = await context.push<bool>(
      '/admin/firsat',
      extra: firsat,
    );
    if (guncellendi == true && mounted) await _yukle();
  }

  Future<void> _sil(FirsatOzeti firsat) async {
    final r = context.renk;
    final onay = await showDialog<bool>(
      context: context,
      builder: (context) => AlertDialog(
        title: const Row(
          children: [
            Icon(Icons.delete_outline, size: 20),
            SizedBox(width: 8),
            Text('Fırsatı sil'),
          ],
        ),
        content: Text('“${firsat.baslik}” kalıcı olarak silinsin mi?'),
        actions: [
          TextButton.icon(
            onPressed: () => Navigator.pop(context, false),
            icon: const Icon(Icons.close, size: 16),
            label: const Text('Vazgeç'),
          ),
          TextButton.icon(
            onPressed: () => Navigator.pop(context, true),
            style: TextButton.styleFrom(foregroundColor: r.error),
            icon: const Icon(Icons.delete_outline, size: 16),
            label: const Text('Sil'),
          ),
        ],
      ),
    );
    if (onay != true || !mounted) return;

    try {
      await uygulamaDurumu.firsatSil(firsat.id);
      if (!mounted) return;
      mesajGoster(context, 'Fırsat silindi.');
      await _yukle();
    } catch (e) {
      if (!mounted) return;
      mesajGoster(context, _hata(e));
    }
  }

  Future<void> _onayla(FirsatOzeti firsat, String durum) async {
    if (firsat.onayDurumu == durum) return;
    try {
      await uygulamaDurumu.firsatOnayla(firsat.id, durum);
      if (!mounted) return;
      mesajGoster(context, 'Onay durumu güncellendi.');
      await _yukle();
    } catch (e) {
      if (!mounted) return;
      mesajGoster(context, _hata(e));
    }
  }

  void _temizle() {
    _aramaZamanlayici?.cancel();
    _arama.removeListener(_aramaDegisti);
    _arama.clear();
    _arama.addListener(_aramaDegisti);
    setState(() {
      _aramaMetni = '';
      _onayFiltresi = '';
    });
    FocusManager.instance.primaryFocus?.unfocus();
  }

  void _filtrele() {
    _aramaZamanlayici?.cancel();
    FocusManager.instance.primaryFocus?.unfocus();
    setState(() => _aramaMetni = _arama.text.trim());
  }

  List<FirsatOzeti> get _filtreliFirsatlar {
    final metin = trKucuk(_aramaMetni);
    return _firsatlar.where((f) {
      if (_onayFiltresi.isNotEmpty && f.onayDurumu != _onayFiltresi) {
        return false;
      }
      if (metin.isEmpty) return true;
      return trKucuk(f.baslik).contains(metin) ||
          trKucuk(f.aciklama).contains(metin) ||
          trKucuk(f.sehir).contains(metin);
    }).toList();
  }

  bool get _filtreVarMi =>
      _arama.text.trim().isNotEmpty ||
      _aramaMetni.isNotEmpty ||
      _onayFiltresi.isNotEmpty;

  String _hata(Object hata) =>
      hataMesaji(hata, 'Bir hata oluştu. Tekrar dene.');

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Row(
          children: [
            Icon(Icons.admin_panel_settings_outlined, size: 20),
            SizedBox(width: 7),
            Text('Yönetim'),
          ],
        ),
        actions: [
          IconButton(
            onPressed: _yeniFirsat,
            tooltip: 'Yeni fırsat ekle',
            iconSize: 22,
            icon: const Icon(Icons.add_rounded),
          ),
          IconButton(
            onPressed: _yukle,
            tooltip: 'Yenile',
            iconSize: 21,
            icon: const Icon(Icons.refresh_rounded),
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
            : _icerik(),
      ),
      floatingActionButton: YukariCikButonu(controller: _kaydirma),
    );
  }

  Widget _icerik() {
    final filtreli = _filtreliFirsatlar;

    return ListView(
      controller: _kaydirma,
      padding: const EdgeInsets.fromLTRB(12, 8, 12, 76),
      children: [
        AramaAlani(
          controller: _arama,
          hint: 'Başlık, açıklama veya şehir ara...',
          onSubmitted: (_) => _filtrele(),
          onTemizle: _filtreVarMi ? _temizle : null,
        ),
        const SizedBox(height: 8),
        MenuSecim(
          deger: _onayFiltresi,
          etiket: _onayFiltresi.isEmpty ? 'Durum' : _onayFiltresi,
          ikon: Icons.flag_outlined,
          arac: 'Onay durumuna göre filtrele',
          secenekler: const [
            MenuOgesi(
              deger: '',
              etiket: 'Tüm Kayıtlar',
              ikon: Icons.apps_rounded,
            ),
            MenuOgesi(
              deger: 'Onay Bekliyor',
              etiket: 'Onay Bekliyor',
              ikon: Icons.schedule_outlined,
            ),
            MenuOgesi(
              deger: 'Onaylı',
              etiket: 'Onaylı',
              ikon: Icons.verified_outlined,
            ),
            MenuOgesi(
              deger: 'Reddedildi',
              etiket: 'Reddedildi',
              ikon: Icons.block_outlined,
            ),
          ],
          onSecim: (deger) => setState(() => _onayFiltresi = deger),
        ),
        const SizedBox(height: 10),
        if (_firsatlar.isEmpty)
          SizedBox(
            height: 230,
            child: BosDurum(
              icon: Icons.list_alt_outlined,
              title: 'Kayıtlı fırsat bulunmuyor',
              message: 'Henüz sisteme eklenmiş bir fırsat ilanı yok.',
              actionLabel: 'İlk fırsatı ekle',
              onAction: _yeniFirsat,
            ),
          )
        else if (filtreli.isEmpty)
          SizedBox(
            height: 230,
            child: BosDurum(
              icon: Icons.search_off_rounded,
              title: 'Sonuç bulunamadı',
              message: 'Seçilen filtrelere uygun bir fırsat ilanı bulunamadı.',
              actionLabel: 'Filtreleri Temizle',
              onAction: _temizle,
            ),
          )
        else
          Card(
            clipBehavior: Clip.antiAlias,
            child: Column(
              children: [
                for (var i = 0; i < filtreli.length; i++) ...[
                  if (i > 0)
                    Divider(height: 1, indent: 46, color: context.renk.border),
                  _satir(filtreli[i]),
                ],
              ],
            ),
          ),
      ],
    );
  }

  Color _durumRengiColor(BuildContext context, String durum) {
    final r = context.renk;
    return switch (durum) {
      'Onaylı' => r.success,
      'Reddedildi' => r.error,
      _ => r.warning,
    };
  }

  Widget _onaySecimi(FirsatOzeti firsat) {
    final r = context.renk;
    final renk = _durumRengiColor(context, firsat.onayDurumu);
    const durumlar = ['Onay Bekliyor', 'Onaylı', 'Reddedildi'];
    const ikonlar = {
      'Onay Bekliyor': Icons.schedule_outlined,
      'Onaylı': Icons.verified_outlined,
      'Reddedildi': Icons.block_outlined,
    };

    return PopupMenuButton<String>(
      tooltip: 'Onay durumu',
      initialValue: firsat.onayDurumu,
      position: PopupMenuPosition.under,
      onSelected: (durum) => _onayla(firsat, durum),
      itemBuilder: (context) => [
        for (final durum in durumlar)
          PopupMenuItem<String>(
            value: durum,
            height: 40,
            child: Row(
              children: [
                Icon(
                  ikonlar[durum],
                  size: 17,
                  color: _durumRengiColor(context, durum),
                ),
                const SizedBox(width: 8),
                Expanded(
                  child: Text(
                    durum,
                    style: TextStyle(
                      fontSize: 13,
                      fontWeight: durum == firsat.onayDurumu
                          ? FontWeight.w700
                          : FontWeight.w500,
                      color: r.text,
                    ),
                  ),
                ),
                if (durum == firsat.onayDurumu)
                  Icon(Icons.check_rounded, size: 17, color: r.heading),
              ],
            ),
          ),
      ],
      child: Container(
        padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
        decoration: BoxDecoration(
          color: renk.withValues(alpha: 0.12),
          borderRadius: BorderRadius.circular(999),
        ),
        child: Row(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(
              ikonlar[firsat.onayDurumu] ?? Icons.schedule_outlined,
              size: 13,
              color: renk,
            ),
            const SizedBox(width: 3),
            Flexible(
              child: Text(
                firsat.onayDurumu,
                maxLines: 1,
                overflow: TextOverflow.ellipsis,
                style: TextStyle(
                  fontSize: 11.5,
                  fontWeight: FontWeight.w700,
                  color: renk,
                ),
              ),
            ),
            const SizedBox(width: 1),
            Icon(Icons.expand_more_rounded, size: 14, color: renk),
          ],
        ),
      ),
    );
  }

  Widget _satir(FirsatOzeti firsat) {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;
    final kaynakVar = firsat.kaynakBaglantisi.trim().isNotEmpty;

    return InkWell(
      onTap: () => context.push('/firsat/${firsat.id}'),
      child: Padding(
        padding: const EdgeInsets.fromLTRB(10, 8, 4, 8),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Row(
              crossAxisAlignment: CrossAxisAlignment.center,
              children: [
                KategoriIkonu(kategori: firsat.firsatTuru, boyut: 36),
                const SizedBox(width: 8),
                Expanded(
                  child: Text(
                    firsat.baslik,
                    maxLines: 2,
                    overflow: TextOverflow.ellipsis,
                    style: textTheme.titleMedium?.copyWith(
                      fontSize: 14,
                      fontWeight: FontWeight.w700,
                      height: 1.25,
                    ),
                  ),
                ),
                const SizedBox(width: 2),
                Row(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    if (kaynakVar) ...[
                      SizedBox(
                        width: 40,
                        height: 38,
                        child: IconButton(
                          onPressed: () =>
                              kaynakGoster(context, firsat.kaynakBaglantisi),
                          tooltip: 'Resmi kaynağı aç',
                          padding: EdgeInsets.zero,
                          iconSize: 21,
                          color: r.muted,
                          icon: const Icon(Icons.open_in_new_rounded),
                        ),
                      ),
                      const SizedBox(width: 2),
                    ],
                    SizedBox(
                      width: 40,
                      height: 38,
                      child: IconButton(
                        onPressed: () => _duzenle(firsat),
                        tooltip: 'Düzenle',
                        padding: EdgeInsets.zero,
                        iconSize: 22,
                        icon: const Icon(Icons.edit_outlined),
                      ),
                    ),
                    const SizedBox(width: 2),
                    SizedBox(
                      width: 40,
                      height: 38,
                      child: IconButton(
                        onPressed: () => _sil(firsat),
                        tooltip: 'Sil',
                        padding: EdgeInsets.zero,
                        iconSize: 22,
                        color: r.error,
                        icon: const Icon(Icons.delete_outline_rounded),
                      ),
                    ),
                  ],
                ),
              ],
            ),
            const SizedBox(height: 5),
            Row(
              children: [
                _onaySecimi(firsat),
                const Spacer(),
                if (firsat.sonKontrolTarihi != null) ...[
                  Icon(Icons.history_rounded, size: 12, color: r.muted),
                  const SizedBox(width: 3),
                  Text(
                    firsat.sonKontrol,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                    style: TextStyle(
                      fontSize: 11.5,
                      color: r.muted,
                      fontWeight: FontWeight.w700,
                    ),
                  ),
                ],
              ],
            ),
          ],
        ),
      ),
    );
  }
}
