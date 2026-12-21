import 'package:flutter/material.dart';

import '../tema/renkler.dart';

class UygulamaLogosu extends StatelessWidget {
  const UygulamaLogosu({super.key, this.onDark = false});

  final bool onDark;

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    final foreground = onDark ? Colors.white : r.heading;

    return Row(
      mainAxisAlignment: MainAxisAlignment.center,
      children: [
        Container(
          width: 42,
          height: 42,
          decoration: BoxDecoration(
            color: Renkler.accent,
            borderRadius: BorderRadius.circular(13),
          ),
          child: const Icon(
            Icons.explore_rounded,
            color: Renkler.koyuBaslangic,
            size: 26,
          ),
        ),
        const SizedBox(width: 10),
        Flexible(
          child: FittedBox(
            fit: BoxFit.scaleDown,
            child: Text(
              'Genç Pusula',
              style: Theme.of(context).textTheme.titleLarge?.copyWith(
                color: foreground,
                fontWeight: FontWeight.w800,
                letterSpacing: -0.3,
              ),
            ),
          ),
        ),
      ],
    );
  }
}
