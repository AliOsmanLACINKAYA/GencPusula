import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../paylasilan/modeller/firsat_ozeti.dart';
import '../tema/renkler.dart';
import 'etiket_rozeti.dart';
import 'kategori_ikonu.dart';
import 'kaydet_ikonu.dart';

class FirsatKarti extends StatelessWidget {
  const FirsatKarti({super.key, required this.firsat});

  final FirsatOzeti firsat;

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return Card(
      clipBehavior: Clip.antiAlias,
      child: ListTile(
        contentPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
        leading: KategoriIkonu(kategori: firsat.firsatTuru),
        title: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Expanded(
                  child: Text(
                    firsat.baslik,
                    maxLines: 2,
                    overflow: TextOverflow.ellipsis,
                    style: textTheme.titleMedium,
                  ),
                ),
                const SizedBox(width: 4),
                KaydetIkonu(firsatId: firsat.id),
              ],
            ),
            if (firsat.onayDurumu.isNotEmpty)
              Padding(
                padding: const EdgeInsets.only(top: 4),
                child: EtiketRozeti(
                  text: firsat.onayDurumu,
                  color: firsat.onayDurumu == 'Onaylı'
                      ? Renkler.success
                      : Renkler.accent,
                  buyuk: true,
                ),
              ),
          ],
        ),
        subtitle: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                const Icon(
                  Icons.place_outlined,
                  size: 14,
                  color: Renkler.muted,
                ),
                const SizedBox(width: 3),
                Expanded(
                  child: Text(
                    firsat.sehir,
                    overflow: TextOverflow.ellipsis,
                    style: textTheme.bodySmall?.copyWith(color: Renkler.muted),
                  ),
                ),
                Text(
                  firsat.sonTarih,
                  style: textTheme.bodySmall?.copyWith(color: Renkler.muted),
                ),
              ],
            ),
            if (firsat.sonKontrolTarihi != null)
              Padding(
                padding: const EdgeInsets.only(top: 2),
                child: Text(
                  'Son kontrol: ${firsat.sonKontrol}',
                  style: textTheme.bodySmall?.copyWith(
                    color: Renkler.muted,
                    fontWeight: FontWeight.w700,
                  ),
                ),
              ),
          ],
        ),
        onTap: () => context.push('/firsat/${firsat.id}'),
      ),
    );
  }
}
