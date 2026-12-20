import 'package:flutter/material.dart';

import '../tema/renkler.dart';

class KategoriIkonu extends StatelessWidget {
  const KategoriIkonu({super.key, required this.kategori});

  final String kategori;

  @override
  Widget build(BuildContext context) {
    return CircleAvatar(
      backgroundColor: Colors.transparent,
      child: Icon(_kategoriIkonu(kategori), color: Renkler.primary),
    );
  }

  IconData _kategoriIkonu(String kategori) {
    return switch (kategori) {
      'Burs' => Icons.school_outlined,
      'Staj' => Icons.work_outline,
      'Etkinlik' => Icons.event_outlined,
      'Yarisma' || 'Yarışma' => Icons.emoji_events_outlined,
      _ => Icons.work_outline,
    };
  }
}
