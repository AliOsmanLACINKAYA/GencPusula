import 'package:flutter/material.dart';
import 'package:url_launcher/url_launcher.dart';

import '../tema/renkler.dart';
import 'mesaj.dart';

Future<void> baglantiAc(BuildContext context, String adres) async {
  final uri = Uri.tryParse(adres.trim());
  if (uri == null || (uri.scheme != 'http' && uri.scheme != 'https')) {
    mesajGoster(context, 'Geçerli bir bağlantı bulunamadı.');
    return;
  }
  try {
    final acildi = await launchUrl(uri, mode: LaunchMode.externalApplication);
    if (!acildi && context.mounted) {
      mesajGoster(context, 'Bağlantı açılamadı.');
    }
  } catch (_) {
    if (context.mounted) mesajGoster(context, 'Bağlantı açılamadı.');
  }
}

Future<void> kaynakGoster(BuildContext context, String adres) async {
  final acilsin = await showModalBottomSheet<bool>(
    context: context,
    builder: (context) => _KaynakBaglantisiSayfasi(adres: adres),
  );
  if (acilsin == true && context.mounted) {
    await baglantiAc(context, adres);
  }
}

class _KaynakBaglantisiSayfasi extends StatelessWidget {
  const _KaynakBaglantisiSayfasi({required this.adres});

  final String adres;

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;

    return SafeArea(
      child: Padding(
        padding: const EdgeInsets.fromLTRB(16, 10, 16, 16),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Container(
              width: 36,
              height: 4,
              decoration: BoxDecoration(
                color: r.border,
                borderRadius: BorderRadius.circular(99),
              ),
            ),
            const SizedBox(height: 8),
            InkWell(
              borderRadius: BorderRadius.circular(12),
              onTap: () => Navigator.of(context).pop(true),
              child: Padding(
                padding: const EdgeInsets.symmetric(
                  horizontal: 4,
                  vertical: 10,
                ),
                child: Row(
                  children: [
                    Icon(Icons.link_rounded, size: 18, color: r.heading),
                    const SizedBox(width: 9),
                    Expanded(
                      child: Text(
                        adres.trim(),
                        maxLines: 2,
                        overflow: TextOverflow.ellipsis,
                        style: textTheme.bodyMedium?.copyWith(
                          fontSize: 13.5,
                          fontWeight: FontWeight.w600,
                          color: r.heading,
                          height: 1.35,
                        ),
                      ),
                    ),
                    const SizedBox(width: 8),
                    Icon(Icons.open_in_new_rounded, size: 17, color: r.muted),
                  ],
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
