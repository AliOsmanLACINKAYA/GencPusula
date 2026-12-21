import 'dart:async';

import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../cekirdek/yardimcilar/mesaj.dart';
import '../../cekirdek/bilesenler/arama_alani.dart';
import '../../cekirdek/bilesenler/bolge_secici.dart';
import '../../cekirdek/bilesenler/bos_durum.dart';
import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../cekirdek/bilesenler/firsat_karti.dart';
import '../../cekirdek/bilesenler/kategori_ikonu.dart';
import '../../cekirdek/bilesenler/menu_secim.dart';
import '../../cekirdek/bilesenler/uygulama_butonu.dart';
import '../../cekirdek/bilesenler/yukari_cik_butonu.dart';
import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/tema/tema_durumu.dart';
import '../../paylasilan/modeller/firsat_ozeti.dart';

class FirsatlarEkrani extends StatefulWidget {
  const FirsatlarEkrani({super.key});

  @override
  State<FirsatlarEkrani> createState() => _FirsatlarEkraniState();
}

class _FirsatlarEkraniState extends State<FirsatlarEkrani> {
  final _arama = TextEditingController();
  final _kaydirma = ScrollController();

  List<FirsatOzeti> _firsatlar = [];
  List<String> _kategoriler = [];
  List<String> _sehirler = [];
  String? _kategori;
  String _sehir = '';
  int _sayfa = 1;
  bool _devamVarMi = false;
  bool _yukleniyor = false;
  String? _hata;

  int _istekNo = 0;
  Timer? _aramaZamanlayici;

  @override
  void initState() {
    super.initState();
    _arama.addListener(_aramaDegisti);
    uygulamaDurumu.addListener(_durumDinle);
    _sayfaYukle(yenile: true);
    _filtreSecenekleriniYukle();
    uygulamaDurumu.kayitliFirsatlariTazele();
    uygulamaDurumu.profilTazele();
  }

  @override
  void dispose() {
    _aramaZamanlayici?.cancel();
    uygulamaDurumu.removeListener(_durumDinle);
    _kaydirma.dispose();
    _arama.dispose();
    super.dispose();
  }

  void _aramaDegisti() {
    _aramaZamanlayici?.cancel();
    if (mounted) setState(() {});
    _aramaZamanlayici = Timer(const Duration(seconds: 1), () {
      if (mounted) _sayfaYukle(yenile: true);
    });
  }

  void _durumDinle() {
    if (mounted) setState(() {});
  }

  Future<void> _filtreSecenekleriniYukle() async {
    try {
      final sonuclar = await Future.wait([
        uygulamaDurumu.kategorileriGetir(),
        uygulamaDurumu.sehirleriGetir(),
      ]);
      if (!mounted) return;
      setState(() {
        _kategoriler = sonuclar[0];
        _sehirler = sonuclar[1];
      });
    } catch (_) {}
  }

  Future<void> _sayfaYukle({required bool yenile}) async {
    if (!yenile && _yukleniyor) return;

    final istekNo = ++_istekNo;

    setState(() {
      _yukleniyor = true;
      if (yenile) _hata = null;
    });

    try {
      final cevap = await uygulamaDurumu.firsatlariAra(
        kategori: _kategori,
        sehir: _sehir,
        arama: _arama.text.trim(),
        sayfa: yenile ? 1 : _sayfa + 1,
        sayfaBoyutu: 10,
      );

      if (!mounted || istekNo != _istekNo) return;
      setState(() {
        _firsatlar = yenile
            ? cevap.kayitlar
            : [..._firsatlar, ...cevap.kayitlar];
        _sayfa = cevap.sayfa;
        _devamVarMi = cevap.devamVarMi;
        _hata = null;
      });
    } catch (e) {
      if (!mounted || istekNo != _istekNo) return;
      final mesaj = hataMesaji(
        e,
        yenile
            ? 'Fırsatlar yüklenemedi. Tekrar dene.'
            : 'Daha fazla fırsat yüklenemedi.',
      );
      if (yenile && _firsatlar.isEmpty) {
        setState(() => _hata = mesaj);
      } else {
        mesajGoster(context, mesaj);
      }
    } finally {
      if (mounted && istekNo == _istekNo) {
        setState(() => _yukleniyor = false);
      }
    }
  }

  void _filtrele() {
    _aramaZamanlayici?.cancel();
    FocusManager.instance.primaryFocus?.unfocus();
    _sayfaYukle(yenile: true);
  }

  void _temizle() {
    _aramaZamanlayici?.cancel();
    _arama.removeListener(_aramaDegisti);
    _arama.clear();
    _arama.addListener(_aramaDegisti);
    setState(() {
      _kategori = null;
      _sehir = '';
    });
    _filtrele();
  }

  void _kategoriSec(String deger) {
    setState(() => _kategori = deger.isEmpty ? null : deger);
    _filtrele();
  }

  void _sehirSec(String deger) {
    setState(() => _sehir = deger);
    _filtrele();
  }

  bool get _filtreVarMi =>
      _arama.text.trim().isNotEmpty || _kategori != null || _sehir.isNotEmpty;

  List<FirsatOzeti> get _siraliFirsatlar {
    final kaydedilmeyenler = <FirsatOzeti>[];
    final kaydedilenler = <FirsatOzeti>[];
    for (final firsat in _firsatlar) {
      (uygulamaDurumu.kayitliMi(firsat.id) ? kaydedilenler : kaydedilmeyenler)
          .add(firsat);
    }
    return [...kaydedilmeyenler, ...kaydedilenler];
  }

  @override
  Widget build(BuildContext context) {
    if (_yukleniyor && _firsatlar.isEmpty) {
      return const Scaffold(body: Center(child: CircularProgressIndicator()));
    }

    if (_hata != null && _firsatlar.isEmpty) {
      return Scaffold(
        body: SafeArea(
          child: BosDurum(
            icon: Icons.cloud_off_rounded,
            title: 'Fırsatlar yüklenemedi',
            message: _hata!,
            actionLabel: 'Tekrar dene',
            onAction: () => _sayfaYukle(yenile: true),
          ),
        ),
      );
    }

    return Scaffold(
      body: SafeArea(
        child: DuyarliGovde(
          maxWidth: 1200,
          child: RefreshIndicator(
            onRefresh: () => _sayfaYukle(yenile: true),
            child: _icerik(),
          ),
        ),
      ),
      floatingActionButton: YukariCikButonu(controller: _kaydirma),
    );
  }

  Widget _icerik() {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;
    final koyu = Theme.of(context).brightness == Brightness.dark;
    final profilAdi = (uygulamaDurumu.adSoyad ?? '').trim();
    final eposta = uygulamaDurumu.email.trim();
    final gorunenAd = profilAdi.isNotEmpty ? profilAdi : eposta;
    final ilkHarf = gorunenAd.isEmpty ? 'GP' : gorunenAd[0].toUpperCase();
    final kategoriFg = kategoriRenkleri(context, _kategori ?? '').$2;
    final firsatlar = _siraliFirsatlar;

    return ListView(
      controller: _kaydirma,
      physics: const AlwaysScrollableScrollPhysics(),
      padding: const EdgeInsets.fromLTRB(14, 10, 14, 76),
      children: [
        Row(
          children: [
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    gorunenAd.isEmpty ? 'Merhaba 👋' : 'Merhaba, $gorunenAd 👋',
                    style: textTheme.titleLarge,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                  ),
                  const SizedBox(height: 2),
                  Text(
                    'Bugün hangi fırsatı yakalıyorsun?',
                    style: textTheme.bodySmall?.copyWith(
                      fontSize: 12,
                      color: r.muted,
                    ),
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                  ),
                ],
              ),
            ),
            IconButton(
              onPressed: temaDurumu.degistir,
              tooltip: koyu ? 'Açık tema' : 'Koyu tema',
              iconSize: 20,
              icon: Icon(
                koyu ? Icons.light_mode_outlined : Icons.dark_mode_outlined,
              ),
            ),
            IconButton(
              onPressed: () => _sayfaYukle(yenile: true),
              tooltip: 'Yenile',
              iconSize: 20,
              icon: const Icon(Icons.refresh_rounded),
            ),
            const SizedBox(width: 2),
            Tooltip(
              message: 'Profil',
              child: InkWell(
                borderRadius: BorderRadius.circular(999),
                onTap: () => context.go('/profile'),
                child: CircleAvatar(
                  radius: 17,
                  backgroundColor: r.primary,
                  child: Text(
                    ilkHarf,
                    style: TextStyle(
                      color: r.onPrimary,
                      fontSize: 14,
                      fontWeight: FontWeight.w700,
                    ),
                  ),
                ),
              ),
            ),
          ],
        ),
        const SizedBox(height: 10),
        AramaAlani(
          controller: _arama,
          hint: 'Başlık, açıklama veya şehir ara...',
          onSubmitted: (_) => _filtrele(),
          onTemizle: _filtreVarMi ? _temizle : null,
        ),
        const SizedBox(height: 8),
        Row(
          children: [
            Expanded(
              child: MenuSecim(
                deger: _kategori ?? '',
                etiket: _kategori == null
                    ? 'Tümü'
                    : kategoriGorunenAd(_kategori!),
                ikon: kategoriIkonu(_kategori ?? ''),
                ikonRengi: _kategori == null ? r.muted : kategoriFg,
                arac: 'Fırsat türü filtresi',
                secenekler: [
                  const MenuOgesi(
                    deger: '',
                    etiket: 'Tümü',
                    ikon: Icons.apps_rounded,
                  ),
                  for (final kategori in _kategoriler)
                    MenuOgesi(
                      deger: kategori,
                      etiket: kategoriGorunenAd(kategori),
                      ikon: kategoriIkonu(kategori),
                      renk: kategoriRenkleri(context, kategori).$2,
                    ),
                ],
                onAcildi: () => FocusManager.instance.primaryFocus?.unfocus(),
                onSecim: _kategoriSec,
              ),
            ),
            const SizedBox(width: 6),
            Expanded(
              child: BolgeSecici(
                sehir: _sehir,
                sehirler: _sehirler,
                onSecim: _sehirSec,
              ),
            ),
          ],
        ),
        const SizedBox(height: 12),
        if (_firsatlar.isEmpty)
          SizedBox(
            height: 320,
            child: BosDurum(
              icon: Icons.search_off_rounded,
              title: 'Sonuç bulunamadı',
              message: 'Arama veya filtreleri değiştirip tekrar dene.',
              actionLabel: 'Temizle',
              onAction: _temizle,
            ),
          )
        else ...[
          LayoutBuilder(
            builder: (context, constraints) => GridView.builder(
              shrinkWrap: true,
              physics: const NeverScrollableScrollPhysics(),
              itemCount: firsatlar.length,
              gridDelegate: SliverGridDelegateWithFixedCrossAxisCount(
                crossAxisCount: duyarliKolonSayisi(constraints.maxWidth),
                mainAxisSpacing: 10,
                crossAxisSpacing: 10,
                mainAxisExtent: uygulamaDurumu.yoneticiMi ? 160 : 130,
              ),
              itemBuilder: (context, i) => FirsatKarti(
                firsat: firsatlar[i],
                onDuzenlendi: () => _sayfaYukle(yenile: true),
              ),
            ),
          ),
          if (_devamVarMi) ...[
            const SizedBox(height: 12),
            UygulamaButonu(
              label: 'Daha fazla yükle',
              isLoading: _yukleniyor,
              onPressed: () => _sayfaYukle(yenile: false),
            ),
          ],
        ],
      ],
    );
  }
}
