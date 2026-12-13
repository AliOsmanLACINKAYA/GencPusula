import 'package:flutter/material.dart';

import '../../shared/models/kayitli_firsat.dart';
import '../theme/colors.dart';

/// Kişisel not düzenleme penceresi; vazgeçilirse null döner.
Future<String?> kisiselNotSor(BuildContext context, String? mevcutNot) async {
  final kontrol = TextEditingController(text: mevcutNot ?? '');
  final not = await showDialog<String>(
    context: context,
    builder: (context) => AlertDialog(
      title: const Text('Kişisel Not'),
      content: TextField(
        controller: kontrol,
        maxLines: 4,
        maxLength: 1000,
        decoration: const InputDecoration(
          hintText: 'Bu fırsatla ilgili notun...',
        ),
      ),
      actions: [
        TextButton(
          onPressed: () => Navigator.pop(context),
          child: const Text('Vazgeç'),
        ),
        FilledButton(
          onPressed: () => Navigator.pop(context, kontrol.text.trim()),
          child: const Text('Kaydet'),
        ),
      ],
    ),
  );
  // Pencere kapanış animasyonu bitmeden controller'ı bırakmak çökertiyor.
  Future<void>.delayed(const Duration(milliseconds: 300), kontrol.dispose);
  return not;
}

/// Kayıtlı fırsatın durum çipleri ve kişisel not satırı.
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
            for (final durum in ['İlgileniyorum', 'Hazırlanıyorum', 'Başvurdum'])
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
                  color: AppColors.muted,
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
