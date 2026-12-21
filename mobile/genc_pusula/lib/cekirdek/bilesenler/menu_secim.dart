import 'package:flutter/material.dart';

import '../tema/renkler.dart';

class MenuOgesi {
  const MenuOgesi({
    required this.deger,
    required this.etiket,
    this.ikon,
    this.renk,
  });

  final String deger;
  final String etiket;
  final IconData? ikon;
  final Color? renk;
}

class MenuSecim extends StatelessWidget {
  const MenuSecim({
    super.key,
    required this.deger,
    required this.etiket,
    required this.ikon,
    required this.secenekler,
    required this.onSecim,
    this.ikonRengi,
    this.arac,
    this.onAcildi,
  });

  final String deger;
  final String etiket;
  final IconData ikon;
  final List<MenuOgesi> secenekler;
  final ValueChanged<String> onSecim;
  final Color? ikonRengi;
  final String? arac;
  final VoidCallback? onAcildi;

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    return PopupMenuButton<String>(
      tooltip: arac ?? etiket,
      initialValue: deger,
      position: PopupMenuPosition.under,
      requestFocus: false,
      onOpened: onAcildi,
      onSelected: onSecim,
      itemBuilder: (context) => [
        for (final secenek in secenekler)
          PopupMenuItem<String>(
            value: secenek.deger,
            height: 40,
            child: Row(
              children: [
                if (secenek.ikon != null) ...[
                  Icon(secenek.ikon, size: 17, color: secenek.renk ?? r.muted),
                  const SizedBox(width: 8),
                ],
                Expanded(
                  child: Text(
                    secenek.etiket,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                    style: TextStyle(
                      fontSize: 13,
                      fontWeight: secenek.deger == deger
                          ? FontWeight.w700
                          : FontWeight.w500,
                      color: r.text,
                    ),
                  ),
                ),
                if (secenek.deger == deger)
                  Icon(Icons.check_rounded, size: 17, color: r.heading),
              ],
            ),
          ),
      ],
      child: Container(
        height: 38,
        padding: const EdgeInsets.symmetric(horizontal: 10),
        decoration: BoxDecoration(
          color: r.surface2,
          borderRadius: BorderRadius.circular(999),
        ),
        child: Row(
          children: [
            Icon(ikon, size: 16, color: ikonRengi ?? r.muted),
            const SizedBox(width: 5),
            Flexible(
              child: Text(
                etiket,
                maxLines: 1,
                overflow: TextOverflow.ellipsis,
                style: TextStyle(
                  fontSize: 12.5,
                  fontWeight: FontWeight.w600,
                  color: r.heading,
                ),
              ),
            ),
            const SizedBox(width: 2),
            Icon(Icons.expand_more_rounded, size: 16, color: r.muted),
          ],
        ),
      ),
    );
  }
}
