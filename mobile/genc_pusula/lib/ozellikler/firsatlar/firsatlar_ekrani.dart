import 'dart:async';

import 'package:flutter/material.dart';

import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/bilesenler/uygulama_butonu.dart';
import '../../cekirdek/bilesenler/bos_durum.dart';
import '../../cekirdek/bilesenler/firsat_karti.dart';
import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../paylasilan/modeller/firsat_ozeti.dart';

class FirsatlarEkrani extends StatefulWidget {
  const FirsatlarEkrani({super.key});

  @override
  State<FirsatlarEkrani> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<FirsatlarEkrani> {
  final _arama = TextEditingController();

  List<FirsatOzeti> _firsatlar = [];
  _AramaTuru _aramaTuru = _AramaTuru.arama;
  int _sayfa = 1;
  bool _devamVarMi = false;
  int _toplamKayit = 0;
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
    uygulamaDurumu.kayitliFirsatlariTazele();
    uygulamaDurumu.profilTazele();
  }

  @override
  void dispose() {
    _aramaZamanlayici?.cancel();
    uygulamaDurumu.removeListener(_durumDinle);
    _arama.dispose();
    super.dispose();
  }

  void _aramaDegisti() {
    _aramaZamanlayici?.cancel();
    _aramaZamanlayici = Timer(const Duration(seconds: 1), () {
      if (mounted) _sayfaYukle(yenile: true);
    });
  }

  void _durumDinle() {
    if (mounted) setState(() {});
  }

  Future<void> _sayfaYukle({required bool yenile}) async {
    if (!yenile && _yukleniyor) return;

    final istekNo = ++_istekNo;

    setState(() {
      _yukleniyor = true;
      if (yenile) _hata = null;
    });

    final metin = _arama.text.trim();

    try {
      final cevap = await uygulamaDurumu.firsatlariAra(
        kategori: _aramaTuru == _AramaTuru.kategori ? metin : null,
        sehir: _aramaTuru == _AramaTuru.sehir ? metin : null,
        arama: _aramaTuru == _AramaTuru.arama ? metin : null,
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
        _toplamKayit = cevap.toplamKayit;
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
        ScaffoldMessenger.of(context)
            .showSnackBar(SnackBar(content: Text(mesaj)));
      }
    } finally {
      if (mounted && istekNo == _istekNo) {
        setState(() => _yukleniyor = false);
      }
    }
  }

  void _filtrele() {
    _aramaZamanlayici?.cancel();
    FocusScope.of(context).unfocus();
    _sayfaYukle(yenile: true);
  }

  void _temizle() {
    _arama.clear();
    _filtrele();
  }

  String get _ipucu {
    return switch (_aramaTuru) {
      _AramaTuru.kategori => 'Kategori (örn. Burs)',
      _AramaTuru.sehir => 'Şehir / Bölge (örn. İstanbul)',
      _AramaTuru.arama => 'Başlık, açıklama veya şehir ara...',
    };
  }

  IconData get _ikon {
    return switch (_aramaTuru) {
      _AramaTuru.kategori => Icons.category_outlined,
      _AramaTuru.sehir => Icons.place_outlined,
      _AramaTuru.arama => Icons.search,
    };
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
    );
  }

  Widget _icerik() {
    final textTheme = Theme.of(context).textTheme;
    final profilAdi = (uygulamaDurumu.adSoyad ?? '').trim();
    final eposta = uygulamaDurumu.email.trim();
    final gorunenAd = profilAdi.isNotEmpty ? profilAdi : eposta;
    final ilkHarf = gorunenAd.isEmpty ? 'GP' : gorunenAd[0].toUpperCase();

    return ListView(
      physics: const AlwaysScrollableScrollPhysics(),
      padding: const EdgeInsets.fromLTRB(20, 16, 20, 24),
      children: [
        Row(
          children: [
            Expanded(
              child: Text(
                gorunenAd.isEmpty ? 'Merhaba 👋' : 'Merhaba, $gorunenAd 👋',
                style: textTheme.headlineSmall,
                maxLines: 2,
                overflow: TextOverflow.ellipsis,
              ),
            ),
            IconButton(
              onPressed: () => _sayfaYukle(yenile: true),
              tooltip: 'Yenile',
              icon: const Icon(Icons.refresh),
            ),
            CircleAvatar(
              radius: 20,
              backgroundColor: Renkler.primary,
              child: Text(
                ilkHarf,
                style: const TextStyle(
                  color: Colors.white,
                  fontWeight: FontWeight.w700,
                ),
              ),
            ),
          ],
        ),
        const SizedBox(height: 8),
        Text(
          'Bugün hangi fırsatı yakalıyorsun?',
          style: textTheme.bodyMedium?.copyWith(color: Renkler.muted),
        ),
        const SizedBox(height: 16),
        TextField(
          controller: _arama,
          textInputAction: TextInputAction.search,
          onSubmitted: (_) => _filtrele(),
          decoration: InputDecoration(
            hintText: _ipucu,
            prefixIcon: Icon(_ikon),
            isDense: true,
            suffixIcon: PopupMenuButton<_AramaTuru>(
              icon: const Icon(Icons.tune),
              tooltip: 'Arama türü',
              initialValue: _aramaTuru,
              onSelected: (tur) {
                setState(() {
                  _aramaTuru = tur;
                  _arama.clear();
                });
                _filtrele();
              },
              itemBuilder: (context) => const [
                PopupMenuItem(
                  value: _AramaTuru.kategori,
                  child: Text('Kategori'),
                ),
                PopupMenuItem(
                  value: _AramaTuru.sehir,
                  child: Text('Şehir / Bölge'),
                ),
                PopupMenuItem(value: _AramaTuru.arama, child: Text('Arama')),
              ],
            ),
          ),
        ),
        const SizedBox(height: 20),
        Row(
          children: [
            Expanded(child: Text('Fırsatlar', style: textTheme.titleLarge)),
            if (_yukleniyor && _firsatlar.isNotEmpty) ...[
              const SizedBox(
                width: 14,
                height: 14,
                child: CircularProgressIndicator(strokeWidth: 2),
              ),
              const SizedBox(width: 8),
            ],
            Text(
              '$_toplamKayit fırsat',
              style: textTheme.bodySmall?.copyWith(color: Renkler.muted),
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
              message: 'Arama türünü veya metni değiştirip tekrar dene.',
              actionLabel: 'Temizle',
              onAction: _temizle,
            ),
          )
        else ...[
          LayoutBuilder(
            builder: (context, constraints) => GridView.builder(
              shrinkWrap: true,
              physics: const NeverScrollableScrollPhysics(),
              itemCount: _firsatlar.length,
              gridDelegate: SliverGridDelegateWithFixedCrossAxisCount(
                crossAxisCount: duyarliKolonSayisi(constraints.maxWidth),
                mainAxisSpacing: 12,
                crossAxisSpacing: 12,
                mainAxisExtent: uygulamaDurumu.yoneticiMi ? 140 : 96,
              ),
              itemBuilder: (context, i) => FirsatKarti(firsat: _firsatlar[i]),
            ),
          ),
          if (_devamVarMi)
            UygulamaButonu(
              label: 'Daha fazla yükle',
              isLoading: _yukleniyor,
              onPressed: () => _sayfaYukle(yenile: false),
            ),
        ],
      ],
    );
  }
}

enum _AramaTuru { kategori, sehir, arama }
