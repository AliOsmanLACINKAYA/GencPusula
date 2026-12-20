import 'package:flutter/material.dart';

import '../../paylasilan/modeller/kayitli_firsat.dart';
import '../tema/renkler.dart';

class BasvuruAlani extends StatelessWidget {
  const BasvuruAlani({
    super.key,
    required this.kayit,
    required this.onDurumSec,
    required this.onNotDuzenle,
  });

  final KayitliFirsat kayit;
  final ValueChanged<String> onDurumSec;
  final VoidCallback onNotDuzenle;

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;
    final notVar = kayit.kisiselNotlar?.trim().isNotEmpty == true;

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Wrap(
          spacing: 8,
          children: [
            for (final durum in [
              'İlgileniyorum',
              'Hazırlanıyorum',
              'Başvurdum',
            ])
              ChoiceChip(
                label: Text(durum),
                selected: kayit.basvuruDurumu == durum,
                onSelected: kayit.basvuruDurumu == durum
                    ? null
                    : (_) => onDurumSec(durum),
              ),
          ],
        ),
        const SizedBox(height: 8),
        Row(
          children: [
            Expanded(
              child: Text(
                notVar ? kayit.kisiselNotlar! : 'Kişisel not yok',
                style: textTheme.bodyMedium?.copyWith(
                  color: Renkler.muted,
                  fontStyle: notVar ? null : FontStyle.italic,
                ),
              ),
            ),
            TextButton(
              onPressed: onNotDuzenle,
              child: Text(notVar ? 'Notu Düzenle' : 'Not Ekle'),
            ),
          ],
        ),
      ],
    );
  }
}
