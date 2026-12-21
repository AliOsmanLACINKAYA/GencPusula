import 'package:flutter/material.dart';

import '../tema/renkler.dart';

class BolumBasligi extends StatelessWidget {
  const BolumBasligi(this.icon, this.baslik, {super.key, this.trailing});

  final IconData icon;
  final String baslik;
  final Widget? trailing;

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    return Row(
      children: [
        Container(
          width: 26,
          height: 26,
          decoration: BoxDecoration(
            color: r.surface2,
            borderRadius: BorderRadius.circular(8),
          ),
          child: Icon(icon, size: 15, color: r.heading),
        ),
        const SizedBox(width: 8),
        Expanded(
          child: Text(
            baslik,
            style: Theme.of(context).textTheme.titleMedium
                ?.copyWith(fontSize: 14.5),
          ),
        ),
        ?trailing,
      ],
    );
  }
}
