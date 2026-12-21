import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../paylasilan/modeller/firsat_ozeti.dart';
import '../durum/uygulama_durumu.dart';
import '../tema/renkler.dart';
import '../yardimcilar/baglanti.dart';
import 'etiket_rozeti.dart';
import 'kategori_ikonu.dart';
import 'kaydet_ikonu.dart';

class FirsatKarti extends StatelessWidget {
  const FirsatKarti({super.key, required this.firsat, this.onDuzenlendi});

  final FirsatOzeti firsat;
  final VoidCallback? onDuzenlendi;

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;
    final aciklama = firsat.aciklama.trim();
    final yakin = firsat.sonTarihYakin;
    final kaynakVar = firsat.kaynakBaglantisi.trim().isNotEmpty;

    Widget yanIkon(
      IconData icon,
      String tooltip,
      VoidCallback onPressed, {
      double size = 21,
    }) => SizedBox(
      width: 38,
      height: 30,
      child: IconButton(
        onPressed: onPressed,
        tooltip: tooltip,
        iconSize: size,
        padding: EdgeInsets.zero,
        color: r.muted,
        icon: Icon(icon),
      ),
    );

    return Card(
      clipBehavior: Clip.antiAlias,
      child: InkWell(
        onTap: () => context.push('/firsat/${firsat.id}'),
        child: Padding(
          padding: const EdgeInsets.fromLTRB(11, 8, 8, 8),
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Column(
                mainAxisSize: MainAxisSize.min,
                children: [
                  KategoriIkonu(kategori: firsat.firsatTuru, boyut: 38),
                  if (kaynakVar) ...[
                    const SizedBox(height: 2),
                    yanIkon(
                      Icons.open_in_new_rounded,
                      'Resmi kaynağı aç',
                      () => kaynakGoster(context, firsat.kaynakBaglantisi),
                    ),
                  ],
                  const SizedBox(height: 2),
                  SizedBox(
                    width: 38,
                    height: 30,
                    child: KaydetIkonu(firsatId: firsat.id, iconSize: 21),
                  ),
                  if (uygulamaDurumu.yoneticiMi) ...[
                    const SizedBox(height: 2),
                    yanIkon(Icons.edit_outlined, 'Düzenle', () async {
                      final degisti = await context.push<bool>(
                        '/admin/firsat',
                        extra: firsat,
                      );
                      if (degisti == true) onDuzenlendi?.call();
                    }, size: 20),
                  ],
                ],
              ),
              const SizedBox(width: 8),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    SizedBox(
                      height: 38,
                      child: Align(
                        alignment: Alignment.centerLeft,
                        child: Text(
                          firsat.baslik,
                          maxLines: 2,
                          overflow: TextOverflow.ellipsis,
                          style: textTheme.titleMedium?.copyWith(
                            fontSize: 14.5,
                            fontWeight: FontWeight.w700,
                            height: 1.25,
                          ),
                        ),
                      ),
                    ),
                    if (aciklama.isNotEmpty)
                      Padding(
                        padding: const EdgeInsets.only(top: 2),
                        child: Text(
                          aciklama,
                          maxLines: 2,
                          overflow: TextOverflow.ellipsis,
                          style: textTheme.bodySmall?.copyWith(
                            fontSize: 11.8,
                            height: 1.35,
                            color: r.muted,
                          ),
                        ),
                      ),
                    const SizedBox(height: 6),
                    Row(
                      children: [
                        Icon(Icons.place_outlined, size: 13, color: r.muted),
                        const SizedBox(width: 2),
                        Expanded(
                          child: Text(
                            firsat.sehir,
                            maxLines: 1,
                            overflow: TextOverflow.ellipsis,
                            style: textTheme.bodySmall?.copyWith(
                              fontSize: 11.5,
                              color: r.muted,
                            ),
                          ),
                        ),
                        Icon(
                          Icons.event_outlined,
                          size: 13,
                          color: yakin ? r.error : r.muted,
                        ),
                        const SizedBox(width: 3),
                        Text(
                          firsat.sonTarih,
                          style: textTheme.bodySmall?.copyWith(
                            fontSize: 11.5,
                            fontWeight: yakin
                                ? FontWeight.w700
                                : FontWeight.w500,
                            color: yakin ? r.error : r.muted,
                          ),
                        ),
                      ],
                    ),
                    if (firsat.onayDurumu.isNotEmpty ||
                        firsat.sonKontrolTarihi != null)
                      Padding(
                        padding: const EdgeInsets.only(top: 5),
                        child: Row(
                          children: [
                            if (firsat.onayDurumu.isNotEmpty)
                              EtiketRozeti(
                                text: firsat.onayDurumu,
                                icon: onayIkonu(firsat.onayDurumu),
                                color: switch (firsat.onayDurumu) {
                                  'Onaylı' => r.success,
                                  'Reddedildi' => r.error,
                                  _ => r.warning,
                                },
                                buyuk: true,
                              ),
                            const Spacer(),
                            if (firsat.sonKontrolTarihi != null) ...[
                              Icon(
                                Icons.history_rounded,
                                size: 12,
                                color: r.muted,
                              ),
                              const SizedBox(width: 3),
                              Text(
                                firsat.sonKontrol,
                                maxLines: 1,
                                overflow: TextOverflow.ellipsis,
                                style: textTheme.bodySmall?.copyWith(
                                  fontSize: 11.5,
                                  color: r.muted,
                                  fontWeight: FontWeight.w700,
                                ),
                              ),
                            ],
                          ],
                        ),
                      ),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
