import 'dart:async';

import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../cekirdek/yardimcilar/mesaj.dart';
import '../../cekirdek/bilesenler/arama_alani.dart';
import '../../cekirdek/bilesenler/basvuru_alani.dart';
import '../../cekirdek/bilesenler/bos_durum.dart';
import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../cekirdek/bilesenler/etiket_rozeti.dart';
import '../../cekirdek/bilesenler/kategori_ikonu.dart';
import '../../cekirdek/bilesenler/menu_secim.dart';
import '../../cekirdek/bilesenler/yukari_cik_butonu.dart';
import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/yardimcilar/metin.dart';
import '../../cekirdek/yardimcilar/tarih.dart';
import '../../paylasilan/modeller/kayitli_firsat.dart';
import '../../paylasilan/modeller/uygunluk.dart';

class KaydedilenlerEkrani extends StatefulWidget {
  const KaydedilenlerEkrani({super.key});

  @override
  State<KaydedilenlerEkrani> createState() => _KaydedilenlerEkraniState();
}

class _KaydedilenlerEkraniState extends State<KaydedilenlerEkrani> {
  final _arama = TextEditingController();
  final _kaydirma = ScrollController();

  List<KayitliFirsat> _kayitlar = [];
  bool _yukleniyor = true;
  bool _guncelleniyor = false;
  String? _hata;
  bool? _profilVar;
  int _sonSurum = 0;
  int _istekNo = 0;
  final Set<int> _silinenler = <int>{};
  Timer? _aramaZamanlayici;
  String _aramaMetni = '';
  String _durumFiltresi = '';
  String _siralama = 'kayitTarihi';

  @override
  void initState() {
    super.initState();
    _arama.addListener(_aramaDegisti);
    _sonSurum = uygulamaDurumu.kayitliFirsatSurumu;
    uygulamaDurumu.addListener(_surumDinle);
    if (uygulamaDurumu.kayitliFirsatlarYuklendi) {
      _kayitlar = uygulamaDurumu.kayitliFirsatlarOnbellek;
      _profilVar = uygulamaDurumu.profilVar ?? true;
      _yukleniyor = false;
    }
    _yukle(baslangic: true);
  }

  @override
  void dispose() {
    _aramaZamanlayici?.cancel();
    _arama.removeListener(_aramaDegisti);
    _kaydirma.dispose();
    _arama.dispose();
    uygulamaDurumu.removeListener(_surumDinle);
    super.dispose();
  }

  void _aramaDegisti() {
    _aramaZamanlayici?.cancel();
    if (mounted) setState(() {});
    _aramaZamanlayici = Timer(const Duration(seconds: 1), () {
      if (mounted) setState(() => _aramaMetni = _arama.text.trim());
    });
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
      var profilVar = uygulamaDurumu.profilVar;
      if (kayitlar.isEmpty && profilVar == null) {
        try {
          profilVar = (await uygulamaDurumu.profilGetir()).profilVar;
        } catch (_) {}
      }
      setState(() {
        _kayitlar = kayitlar;
        _profilVar = kayitlar.isEmpty ? (profilVar ?? true) : true;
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
    final r = context.renk;
    final onay = await showDialog<bool>(
      context: context,
      builder: (context) => AlertDialog(
        title: const Row(
          children: [
            Icon(Icons.bookmark_remove_outlined, size: 20),
            SizedBox(width: 8),
            Text('Kaydı kaldır'),
          ],
        ),
        content: Text(
          '“${kayit.baslik}” kayıtlı fırsatlarından çıkarılsın mı?',
        ),
        actions: [
          TextButton.icon(
            onPressed: () => Navigator.pop(context, false),
            icon: const Icon(Icons.close, size: 16),
            label: const Text('Vazgeç'),
          ),
          TextButton.icon(
            onPressed: () => Navigator.pop(context, true),
            style: TextButton.styleFrom(foregroundColor: r.error),
            icon: const Icon(Icons.bookmark_remove_outlined, size: 16),
            label: const Text('Kaldır'),
          ),
        ],
      ),
    );
    if (onay != true || !mounted) return;

    setState(() => _silinenler.add(kayit.id));

    try {
      await uygulamaDurumu.firsatKaydiniKaldir(kayit.id);
      if (!mounted) return;
      setState(() => _kayitlar.removeWhere((k) => k.id == kayit.id));
      mesajGoster(context, 'Kayıt kaldırıldı.');
    } catch (e) {
      if (!mounted) return;
      mesajGoster(context, hataMesaji(e, 'Kayıt kaldırılamadı. Tekrar dene.'));
    } finally {
      if (mounted) setState(() => _silinenler.remove(kayit.id));
    }
  }

  Future<void> _guncelle(KayitliFirsat kayit, {String? basvuruDurumu}) async {
    if (_guncelleniyor) return;
    _guncelleniyor = true;
    try {
      final sonuc = await uygulamaDurumu.kayitGuncelle(
        kayit,
        basvuruDurumu: basvuruDurumu,
      );
      if (!mounted) return;
      setState(() {
        final i = _kayitlar.indexWhere((k) => k.id == kayit.id);
        if (i >= 0) _kayitlar[i] = sonuc;
      });
    } catch (e) {
      if (!mounted) return;
      mesajGoster(context, hataMesaji(e, 'Kayıt güncellenemedi. Tekrar dene.'));
    } finally {
      _guncelleniyor = false;
    }
  }

  void _temizle() {
    _aramaZamanlayici?.cancel();
    _arama.removeListener(_aramaDegisti);
    _arama.clear();
    _arama.addListener(_aramaDegisti);
    setState(() {
      _aramaMetni = '';
      _durumFiltresi = '';
      _siralama = 'kayitTarihi';
    });
    FocusManager.instance.primaryFocus?.unfocus();
  }

  void _filtrele() {
    _aramaZamanlayici?.cancel();
    FocusManager.instance.primaryFocus?.unfocus();
    setState(() => _aramaMetni = _arama.text.trim());
  }

  List<KayitliFirsat> get _filtreliKayitlar {
    final metin = trKucuk(_aramaMetni);
    final liste = _kayitlar.where((k) {
      if (_durumFiltresi.isNotEmpty && k.basvuruDurumu != _durumFiltresi) {
        return false;
      }
      if (metin.isEmpty) return true;
      return trKucuk(k.baslik).contains(metin) ||
          trKucuk(k.sehir).contains(metin);
    }).toList();
    if (_siralama == 'sonBasvuru') {
      liste.sort((a, b) => a.sonBasvuruTarihi.compareTo(b.sonBasvuruTarihi));
    } else {
      liste.sort((a, b) => b.kayitTarihi.compareTo(a.kayitTarihi));
    }
    return liste;
  }

  bool get _filtreVarMi =>
      _arama.text.trim().isNotEmpty ||
      _aramaMetni.isNotEmpty ||
      _durumFiltresi.isNotEmpty ||
      _siralama != 'kayitTarihi';

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Row(
          children: [
            Icon(Icons.bookmarks_outlined, size: 20),
            SizedBox(width: 7),
            Text('Kaydedilenler'),
          ],
        ),
        actions: [
          IconButton(
            onPressed: _yukle,
            tooltip: 'Yenile',
            iconSize: 21,
            icon: const Icon(Icons.refresh_rounded),
          ),
        ],
      ),
      body: DuyarliGovde(maxWidth: 760, child: _govde()),
      floatingActionButton: YukariCikButonu(controller: _kaydirma),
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

    if (_kayitlar.isEmpty) {
      if (_profilVar == false) {
        return BosDurum(
          icon: Icons.person_add_alt_1_outlined,
          title: 'Önce profilini oluştur',
          message:
              'Fırsatları kaydedebilmek ve takip edebilmek için profil '
              'bilgilerini tamamla.',
          actionLabel: 'Profil oluştur',
          onAction: () => context.go('/profile'),
        );
      }
      return BosDurum(
        icon: Icons.bookmark_border_rounded,
        title: 'Henüz kayıtlı fırsat yok',
        message: 'İlgilendiğin fırsatları kaydederek burada takip edebilirsin.',
        actionLabel: 'Fırsatları keşfet',
        onAction: () => context.go('/home'),
      );
    }

    final filtreli = _filtreliKayitlar;
    final toplam = _kayitlar.length;
    final sayim = <String, int>{};
    for (final k in _kayitlar) {
      sayim[k.basvuruDurumu] = (sayim[k.basvuruDurumu] ?? 0) + 1;
    }
    final ilgileniyorum = sayim['İlgileniyorum'] ?? 0;
    final hazirlaniyorum = sayim['Hazırlanıyorum'] ?? 0;
    final basvurdum = sayim['Başvurdum'] ?? 0;

    return RefreshIndicator(
      onRefresh: () => _yukle(),
      child: ListView(
        controller: _kaydirma,
        physics: const AlwaysScrollableScrollPhysics(),
        padding: const EdgeInsets.fromLTRB(14, 10, 14, 76),
        children: [
          AramaAlani(
            controller: _arama,
            hint: 'Başlık veya şehir ara...',
            onSubmitted: (_) => _filtrele(),
            onTemizle: _filtreVarMi ? _temizle : null,
          ),
          const SizedBox(height: 8),
          Row(
            children: [
              Expanded(
                flex: 3,
                child: MenuSecim(
                  deger: _durumFiltresi,
                  etiket: _durumFiltresi.isEmpty ? 'Durum' : _durumFiltresi,
                  ikon: Icons.flag_outlined,
                  arac: 'Başvuru durumu filtresi',
                  secenekler: [
                    MenuOgesi(
                      deger: '',
                      etiket: 'Tüm Durumlar ($toplam)',
                      ikon: Icons.apps_rounded,
                    ),
                    MenuOgesi(
                      deger: 'İlgileniyorum',
                      etiket: 'İlgileniyorum ($ilgileniyorum)',
                      ikon: Icons.bookmark_outline,
                    ),
                    MenuOgesi(
                      deger: 'Hazırlanıyorum',
                      etiket: 'Hazırlanıyorum ($hazirlaniyorum)',
                      ikon: Icons.edit_note_outlined,
                    ),
                    MenuOgesi(
                      deger: 'Başvurdum',
                      etiket: 'Başvurdum ($basvurdum)',
                      ikon: Icons.send_outlined,
                    ),
                  ],
                  onSecim: (deger) => setState(() => _durumFiltresi = deger),
                ),
              ),
              const SizedBox(width: 6),
              Expanded(
                flex: 2,
                child: MenuSecim(
                  deger: _siralama,
                  etiket: _siralama == 'sonBasvuru' ? 'En Yakın' : 'En Yeni',
                  ikon: Icons.sort_rounded,
                  arac: 'Sıralama',
                  secenekler: const [
                    MenuOgesi(
                      deger: 'kayitTarihi',
                      etiket: 'En Son Kaydedilenler',
                      ikon: Icons.history_rounded,
                    ),
                    MenuOgesi(
                      deger: 'sonBasvuru',
                      etiket: 'Son Başvuru Yaklaşanlar',
                      ikon: Icons.event_outlined,
                    ),
                  ],
                  onSecim: (deger) => setState(() => _siralama = deger),
                ),
              ),
            ],
          ),
          const SizedBox(height: 10),
          if (filtreli.isEmpty)
            SizedBox(
              height: 300,
              child: BosDurum(
                icon: Icons.search_off_rounded,
                title: 'Sonuç bulunamadı',
                message: 'Seçilen filtrelere uygun kayıtlı fırsat bulunamadı.',
                actionLabel: 'Filtreleri Temizle',
                onAction: _temizle,
              ),
            )
          else
            for (var i = 0; i < filtreli.length; i++) ...[
              if (i > 0) const SizedBox(height: 8),
              _kart(filtreli[i]),
            ],
        ],
      ),
    );
  }

  Widget _kart(KayitliFirsat kayit) {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;
    final gun = kayit.kalanGun;
    final gunRengi = gun < 0
        ? r.muted
        : gun <= 7
        ? r.error
        : r.text;
    final uygunlukGoster = !kayit.uygunluk.bosMu;

    return Card(
      clipBehavior: Clip.antiAlias,
      child: Padding(
        padding: const EdgeInsets.fromLTRB(11, 9, 8, 9),
        child: Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                KategoriIkonu(kategori: kayit.firsatTuru, boyut: 38),
                const SizedBox(height: 6),
                _silinenler.contains(kayit.id)
                    ? const Padding(
                        padding: EdgeInsets.symmetric(vertical: 4),
                        child: SizedBox(
                          width: 22,
                          height: 22,
                          child: CircularProgressIndicator(strokeWidth: 2),
                        ),
                      )
                    : SizedBox(
                        width: 38,
                        height: 32,
                        child: IconButton(
                          tooltip: 'Kayıtlı fırsatlardan kaldır',
                          onPressed: () => _sil(kayit),
                          padding: EdgeInsets.zero,
                          iconSize: 24,
                          color: r.heading,
                          icon: const Icon(Icons.bookmark_rounded),
                        ),
                      ),
              ],
            ),
            const SizedBox(width: 8),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  InkWell(
                    onTap: () => context.push('/firsat/${kayit.firsatId}'),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          kayit.baslik,
                          maxLines: 2,
                          overflow: TextOverflow.ellipsis,
                          style: textTheme.titleMedium?.copyWith(
                            fontSize: 14.5,
                            fontWeight: FontWeight.w700,
                            height: 1.25,
                          ),
                        ),
                        const SizedBox(height: 5),
                        Row(
                          children: [
                            Icon(
                              Icons.place_outlined,
                              size: 13,
                              color: r.muted,
                            ),
                            const SizedBox(width: 2),
                            Expanded(
                              child: Text(
                                kayit.sehir,
                                maxLines: 1,
                                overflow: TextOverflow.ellipsis,
                                style: textTheme.bodySmall?.copyWith(
                                  fontSize: 11.5,
                                  color: r.muted,
                                ),
                              ),
                            ),
                            const SizedBox(width: 6),
                            Text(
                              kalanGunMetni(gun),
                              style: textTheme.bodySmall?.copyWith(
                                fontSize: 11.5,
                                fontWeight: FontWeight.w700,
                                color: gunRengi,
                              ),
                            ),
                          ],
                        ),
                      ],
                    ),
                  ),
                  const SizedBox(height: 7),
                  Row(
                    children: [
                      Expanded(
                        child: Align(
                          alignment: Alignment.centerLeft,
                          child: uygunlukGoster
                              ? _uygunlukRozeti(kayit.uygunluk)
                              : const SizedBox.shrink(),
                        ),
                      ),
                      const SizedBox(width: 6),
                      BasvuruAlani(
                        kayit: kayit,
                        onDurumSec: (durum) =>
                            _guncelle(kayit, basvuruDurumu: durum),
                      ),
                    ],
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _uygunlukRozeti(Uygunluk uygunluk) {
    final r = context.renk;
    return switch (uygunluk.durum) {
      'Uygun' => EtiketRozeti(
        text: 'Uygun',
        icon: Icons.verified_outlined,
        color: r.success,
      ),
      'SartKarsilanmiyor' => EtiketRozeti(
        text: 'Şart Karşılanmıyor',
        icon: Icons.cancel_outlined,
        color: r.error,
      ),
      _ => EtiketRozeti(
        text: 'Bilgi Eksik',
        icon: Icons.info_outline_rounded,
        color: r.warning,
      ),
    };
  }
}
