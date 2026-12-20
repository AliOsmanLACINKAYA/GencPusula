import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/bilesenler/basvuru_alani.dart';
import '../../cekirdek/bilesenler/kisisel_not_penceresi.dart';
import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/bilesenler/bos_durum.dart';
import '../../cekirdek/bilesenler/kategori_ikonu.dart';
import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../paylasilan/modeller/kayitli_firsat.dart';

class KaydedilenlerEkrani extends StatefulWidget {
  const KaydedilenlerEkrani({super.key});

  @override
  State<KaydedilenlerEkrani> createState() => _SavedScreenState();
}

class _SavedScreenState extends State<KaydedilenlerEkrani> {
  List<KayitliFirsat> _kayitlar = [];
  bool _yukleniyor = true;
  bool _guncelleniyor = false;
  String? _hata;
  int _sonSurum = 0;
  int _istekNo = 0;
  final Set<int> _silinenler = <int>{};

  @override
  void initState() {
    super.initState();
    _sonSurum = uygulamaDurumu.kayitliFirsatSurumu;
    uygulamaDurumu.addListener(_surumDinle);
    _yukle(baslangic: true);
  }

  @override
  void dispose() {
    uygulamaDurumu.removeListener(_surumDinle);
    super.dispose();
  }

  void _surumDinle() {
    if (uygulamaDurumu.kayitliFirsatSurumu == _sonSurum) return;
    _sonSurum = uygulamaDurumu.kayitliFirsatSurumu;
    _yukle();
  }

  Future<void> _yukle({bool baslangic = false}) async {
    final istekNo = ++_istekNo;
    if (!baslangic) {
      setState(() {
        _yukleniyor = true;
        _hata = null;
      });
    }

    try {
      final kayitlar = await uygulamaDurumu.kayitliFirsatlariGetir();
      if (!mounted || istekNo != _istekNo) return;
      setState(() {
        _kayitlar = kayitlar;
        _hata = null;
      });
    } catch (e) {
      if (!mounted || istekNo != _istekNo) return;
      setState(() {
        _hata = hataMesaji(e, 'Kaydedilenler yüklenemedi. Tekrar dene.');
      });
    } finally {
      if (mounted && istekNo == _istekNo) {
        setState(() => _yukleniyor = false);
      }
    }
  }

  Future<void> _sil(KayitliFirsat kayit) async {
    if (_silinenler.contains(kayit.id)) return;
    setState(() => _silinenler.add(kayit.id));

    try {
      await uygulamaDurumu.firsatKaydiniKaldir(kayit.id);
      if (!mounted) return;
      setState(() => _kayitlar.removeWhere((k) => k.id == kayit.id));
      _mesaj('Kayıt kaldırıldı.');
    } catch (e) {
      if (!mounted) return;
      _mesaj(hataMesaji(e, 'Kayıt kaldırılamadı. Tekrar dene.'));
    } finally {
      if (mounted) setState(() => _silinenler.remove(kayit.id));
    }
  }

  void _mesaj(String metin) {
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(metin)));
  }

  Future<void> _guncelle(
    KayitliFirsat kayit, {
    String? basvuruDurumu,
    String? kisiselNotlar,
  }) async {
    if (_guncelleniyor) return;
    _guncelleniyor = true;
    try {
      final sonuc = await uygulamaDurumu.kayitGuncelle(
        kayit,
        basvuruDurumu: basvuruDurumu,
        kisiselNotlar: kisiselNotlar,
      );
      if (!mounted) return;
      setState(() {
        final i = _kayitlar.indexWhere((k) => k.id == kayit.id);
        if (i >= 0) _kayitlar[i] = sonuc;
      });
    } catch (e) {
      if (!mounted) return;
      _mesaj(hataMesaji(e, 'Kayıt güncellenemedi. Tekrar dene.'));
    } finally {
      _guncelleniyor = false;
    }
  }

  Future<void> _notDuzenle(KayitliFirsat kayit) async {
    final not = await kisiselNotSor(context, kayit.kisiselNotlar);
    if (not == null || !mounted) return;
    await _guncelle(kayit, kisiselNotlar: not);
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Kaydedilenler')),
      body: DuyarliGovde(maxWidth: 760, child: _govde()),
    );
  }

  Widget _govde() {
    if (_yukleniyor && _kayitlar.isEmpty) {
      return const Center(child: CircularProgressIndicator());
    }

    if (_hata != null && _kayitlar.isEmpty) {
      return BosDurum(
        icon: Icons.cloud_off_rounded,
        title: 'Kaydedilenler yüklenemedi',
        message: _hata!,
        actionLabel: 'Tekrar dene',
        onAction: () => _yukle(),
      );
    }

    return RefreshIndicator(
      onRefresh: () => _yukle(),
      child: _kayitlar.isEmpty
          ? ListView(
              physics: const AlwaysScrollableScrollPhysics(),
              children: [
                SizedBox(
                  height: MediaQuery.sizeOf(context).height * 0.7,
                  child: BosDurum(
                    icon: Icons.bookmark_border_rounded,
                    title: 'Henüz kayıtlı fırsat yok',
                    message:
                        'İlgilendiğin fırsatları kaydederek burada takip '
                        'edebilirsin.',
                    actionLabel: 'Fırsatları keşfet',
                    onAction: () => context.go('/home'),
                  ),
                ),
              ],
            )
          : ListView.separated(
              physics: const AlwaysScrollableScrollPhysics(),
              padding: const EdgeInsets.fromLTRB(20, 16, 20, 24),
              itemCount: _kayitlar.length,
              separatorBuilder: (context, index) => const SizedBox(height: 12),
              itemBuilder: (context, index) => _kart(_kayitlar[index]),
            ),
    );
  }

  Widget _kart(KayitliFirsat kayit) {
    final textTheme = Theme.of(context).textTheme;
    final tarihStil = textTheme.bodyMedium?.copyWith(
      color: Renkler.muted,
      fontWeight: FontWeight.w700,
    );

    return Card(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          ListTile(
            contentPadding: const EdgeInsets.symmetric(
              horizontal: 16,
              vertical: 8,
            ),
            leading: KategoriIkonu(kategori: kayit.firsatTuru),
            title: Text(
              kayit.baslik,
              maxLines: 2,
              overflow: TextOverflow.ellipsis,
              style: textTheme.titleMedium?.copyWith(
                fontWeight: FontWeight.w700,
              ),
            ),
            subtitle: Padding(
              padding: const EdgeInsets.only(top: 4),
              child: Text(kayit.sonTarih, style: tarihStil),
            ),
            trailing: _silinenler.contains(kayit.id)
                ? const Padding(
                    padding: EdgeInsets.all(12),
                    child: SizedBox(
                      width: 20,
                      height: 20,
                      child: CircularProgressIndicator(strokeWidth: 2.2),
                    ),
                  )
                : IconButton(
                    tooltip: 'Kaydı kaldır',
                    onPressed: () => _sil(kayit),
                    icon: const Icon(Icons.delete_outline),
                  ),
            onTap: () => context.push('/firsat/${kayit.firsatId}'),
          ),
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 0, 16, 12),
            child: BasvuruAlani(
              kayit: kayit,
              onDurumSec: (durum) => _guncelle(kayit, basvuruDurumu: durum),
              onNotDuzenle: () => _notDuzenle(kayit),
            ),
          ),
        ],
      ),
    );
  }
}
