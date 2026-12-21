import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/bilesenler/bos_durum.dart';
import '../../cekirdek/bilesenler/etiket_rozeti.dart';
import '../../cekirdek/bilesenler/kategori_ikonu.dart';
import '../../cekirdek/bilesenler/kaydet_ikonu.dart';
import '../../cekirdek/bilesenler/basvuru_alani.dart';
import '../../cekirdek/bilesenler/kisisel_not_penceresi.dart';
import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../paylasilan/modeller/firsat_ozeti.dart';
import '../../paylasilan/modeller/kayitli_firsat.dart';

class FirsatDetayEkrani extends StatefulWidget {
  const FirsatDetayEkrani({super.key, required this.id});

  final int id;

  @override
  State<FirsatDetayEkrani> createState() => _FirsatDetayScreenState();
}

class _FirsatDetayScreenState extends State<FirsatDetayEkrani> {
  late Future<FirsatOzeti> _firsat;
  KayitliFirsat? _kayit;
  bool _kayitYukleniyor = false;
  bool _guncelleniyor = false;

  @override
  void initState() {
    super.initState();
    _firsat = uygulamaDurumu.firsatDetayGetir(widget.id);
    _kayitYukle();
    uygulamaDurumu.addListener(_kayitDinle);
  }

  @override
  void didUpdateWidget(covariant FirsatDetayEkrani oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.id != widget.id) {
      _firsat = uygulamaDurumu.firsatDetayGetir(widget.id);
      _kayit = null;
      _kayitYukle();
    }
  }

  @override
  void dispose() {
    uygulamaDurumu.removeListener(_kayitDinle);
    super.dispose();
  }

  void _kayitDinle() {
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
    } catch (_) {
    } finally {
      _kayitYukleniyor = false;
    }
  }

  Future<void> _guncelle({String? basvuruDurumu, String? kisiselNotlar}) async {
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
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(hataMesaji(e, 'Kayıt güncellenemedi. Tekrar dene.')),
        ),
      );
    } finally {
      _guncelleniyor = false;
    }
  }

  Future<void> _notDuzenle() async {
    final kayit = _kayit;
    if (kayit == null) return;
    final not = await kisiselNotSor(context, kayit.kisiselNotlar);
    if (not == null || !mounted) return;
    await _guncelle(kisiselNotlar: not);
  }

  void _yenile() {
    setState(() {
      _firsat = uygulamaDurumu.firsatDetayGetir(widget.id);
    });
  }

  @override
  Widget build(BuildContext context) {
    return FutureBuilder<FirsatOzeti>(
      future: _firsat,
      builder: (context, snapshot) {
        final firsat = snapshot.data;

        return Scaffold(
          appBar: AppBar(
            title: Text(
              firsat?.baslik ?? 'Fırsat Detayı',
              maxLines: 1,
              overflow: TextOverflow.ellipsis,
            ),
            actions: [
              KaydetIkonu(
                firsatId: widget.id,
                iconSize: 24,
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
        );
      },
    );
  }

  Widget _govde(AsyncSnapshot<FirsatOzeti> snapshot) {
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

    final firsat = snapshot.data;
    if (firsat == null) {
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
    final textTheme = Theme.of(context).textTheme;
    final kayit = _kayit;
    final sartlar = _sartlar(firsat);

    return ListView(
      padding: const EdgeInsets.fromLTRB(20, 16, 20, 24),
      children: [
        Row(
          children: [
            KategoriIkonu(kategori: firsat.firsatTuru),
            const SizedBox(width: 4),
            EtiketRozeti(
              text: kategoriGorunenAd(firsat.firsatTuru),
              color: Renkler.primary,
            ),
            if (firsat.onayDurumu.isNotEmpty) ...[
              const SizedBox(width: 6),
              EtiketRozeti(
                text: firsat.onayDurumu,
                color: firsat.onayDurumu == 'Onaylı'
                    ? Renkler.success
                    : Renkler.accent,
                buyuk: true,
              ),
            ],
            Expanded(
              child: Row(
                mainAxisAlignment: MainAxisAlignment.end,
                children: [
                  const Icon(
                    Icons.place_outlined,
                    size: 16,
                    color: Renkler.muted,
                  ),
                  const SizedBox(width: 4),
                  Flexible(
                    child: Text(
                      firsat.sehir,
                      overflow: TextOverflow.ellipsis,
                      textAlign: TextAlign.right,
                      style: textTheme.bodyMedium?.copyWith(
                        color: Renkler.muted,
                      ),
                    ),
                  ),
                ],
              ),
            ),
          ],
        ),
        const SizedBox(height: 20),
        Card(
          child: Padding(
            padding: const EdgeInsets.all(16),
            child: Column(
              children: [
                _bilgiSatiri('Son başvuru', firsat.sonTarih, textTheme),
                if (firsat.sonKontrolTarihi != null) ...[
                  const Divider(height: 20),
                  _bilgiSatiri(
                    'Son kontrol',
                    firsat.sonKontrol,
                    textTheme,
                    kalin: true,
                  ),
                ],
              ],
            ),
          ),
        ),
        if (sartlar.isNotEmpty) ...[
          const SizedBox(height: 20),
          Text('Başvuru Şartları', style: textTheme.titleMedium),
          const SizedBox(height: 8),
          Card(
            child: Padding(
              padding: const EdgeInsets.all(16),
              child: Wrap(
                spacing: 16,
                runSpacing: 10,
                children: [
                  for (final (ikon, deger, renk) in sartlar)
                    Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        Icon(ikon, size: 16, color: renk ?? Renkler.muted),
                        const SizedBox(width: 6),
                        Text(
                          deger,
                          style: textTheme.bodyMedium?.copyWith(
                            color: renk,
                            fontWeight: renk != null ? FontWeight.w700 : null,
                          ),
                        ),
                      ],
                    ),
                ],
              ),
            ),
          ),
        ],
        const SizedBox(height: 20),
        Text('Açıklama', style: textTheme.titleMedium),
        const SizedBox(height: 8),
        Text(
          firsat.aciklama.isEmpty ? 'Açıklama belirtilmemiş.' : firsat.aciklama,
          style: textTheme.bodyMedium?.copyWith(height: 1.5),
        ),
        const SizedBox(height: 20),
        Text('Kaynak', style: textTheme.titleMedium),
        const SizedBox(height: 8),
        SelectableText(
          firsat.kaynakBaglantisi.isEmpty
              ? 'Kaynak bağlantısı belirtilmemiş.'
              : firsat.kaynakBaglantisi,
          style: textTheme.bodyMedium?.copyWith(color: Renkler.primary),
        ),
        if (kayit != null) ...[
          const SizedBox(height: 20),
          Text('Başvurun', style: textTheme.titleMedium),
          const SizedBox(height: 8),
          BasvuruAlani(
            kayit: kayit,
            onDurumSec: (durum) => _guncelle(basvuruDurumu: durum),
            onNotDuzenle: _notDuzenle,
          ),
        ],
      ],
    );
  }

  List<(IconData, String, Color?)> _sartlar(FirsatOzeti firsat) {
    final karsilananlar = firsat.uygunluk.karsilananlar.toSet();
    final karsilanmayanlar = firsat.uygunluk.karsilanmayanlar.toSet();

    Color? renk(String anahtar) => karsilanmayanlar.contains(anahtar)
        ? Renkler.error
        : karsilananlar.contains(anahtar)
        ? Renkler.success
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
    String etiket,
    String deger,
    TextTheme textTheme, {
    bool kalin = false,
  }) {
    final agirlik = kalin ? FontWeight.w700 : null;
    return Row(
      children: [
        Expanded(
          child: Text(
            etiket,
            style: textTheme.bodyMedium?.copyWith(
              color: kalin ? Renkler.primary : Renkler.muted,
              fontWeight: agirlik,
            ),
          ),
        ),
        Text(
          deger,
          style: textTheme.bodyMedium?.copyWith(
            color: kalin ? Renkler.primary : null,
            fontWeight: agirlik,
          ),
        ),
      ],
    );
  }
}
