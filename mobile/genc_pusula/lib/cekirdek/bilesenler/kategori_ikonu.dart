import 'package:flutter/material.dart';

import '../tema/renkler.dart';
import '../yardimcilar/metin.dart';

String kategoriAnahtari(String kategori) => trKucuk(kategori.trim());

String kategoriGorunenAd(String kategori) {
  return switch (kategoriAnahtari(kategori)) {
    'burs' => 'Burs',
    'staj' => 'Staj',
    'etkinlik' => 'Etkinlik',
    'yarisma' => 'Yarışma',
    _ => kategori.trim(),
  };
}

IconData kategoriIkonu(String kategori) {
  final anahtar = kategoriAnahtari(kategori);
  if (anahtar.contains('burs')) return Icons.school_outlined;
  if (anahtar.contains('staj')) return Icons.work_outline;
  if (anahtar.contains('etkinlik')) return Icons.event_outlined;
  if (anahtar.contains('yarisma')) return Icons.emoji_events_outlined;
  return Icons.work_outline;
}

(Color, Color) kategoriRenkleri(BuildContext context, String kategori) {
  final r = context.renk;
  final anahtar = kategoriAnahtari(kategori);
  if (anahtar.contains('burs')) return (r.bursBg, r.bursFg);
  if (anahtar.contains('staj')) return (r.stajBg, r.stajFg);
  if (anahtar.contains('etkinlik')) return (r.etkinlikBg, r.etkinlikFg);
  if (anahtar.contains('yarisma')) return (r.yarismaBg, r.yarismaFg);
  return (r.digerBg, r.digerFg);
}

class KategoriIkonu extends StatelessWidget {
  const KategoriIkonu({super.key, required this.kategori, this.boyut = 34});

  final String kategori;
  final double boyut;

  @override
  Widget build(BuildContext context) {
    final (bg, fg) = kategoriRenkleri(context, kategori);
    return Tooltip(
      message: kategoriGorunenAd(kategori),
      child: Container(
        width: boyut,
        height: boyut,
        decoration: BoxDecoration(
          color: bg,
          borderRadius: BorderRadius.circular(boyut * 0.3),
        ),
        child: Icon(kategoriIkonu(kategori), color: fg, size: boyut * 0.54),
      ),
    );
  }
}
