import 'package:flutter/material.dart';

import '../tema/renkler.dart';

String _kategoriAnahtari(String kategori) {
  final anahtar = kategori.trim().toLowerCase();
  return anahtar == 'yarışma' ? 'yarisma' : anahtar;
}

String kategoriGorunenAd(String kategori) {
  return switch (_kategoriAnahtari(kategori)) {
    'burs' => 'Burs',
    'staj' => 'Staj',
    'etkinlik' => 'Etkinlik',
    'yarisma' => 'Yarışma',
    _ => kategori.trim(),
  };
}

class KategoriIkonu extends StatelessWidget {
  const KategoriIkonu({super.key, required this.kategori});

  final String kategori;

  @override
  Widget build(BuildContext context) {
    final ad = kategoriGorunenAd(kategori);
    return Tooltip(
      message: ad,
      child: CircleAvatar(
        backgroundColor: Colors.transparent,
        child: Icon(_kategoriIkonu(kategori), color: Renkler.primary),
      ),
    );
  }

  IconData _kategoriIkonu(String kategori) {
    return switch (_kategoriAnahtari(kategori)) {
      'burs' => Icons.school_outlined,
      'staj' => Icons.work_outline,
      'etkinlik' => Icons.event_outlined,
      'yarisma' => Icons.emoji_events_outlined,
      _ => Icons.work_outline,
    };
  }
}
