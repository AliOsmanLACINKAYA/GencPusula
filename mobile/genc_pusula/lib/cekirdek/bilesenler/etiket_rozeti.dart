import 'package:flutter/material.dart';

IconData onayIkonu(String durum) => switch (durum) {
  'Onaylı' => Icons.verified_outlined,
  'Reddedildi' => Icons.block_outlined,
  _ => Icons.schedule_outlined,
};

class EtiketRozeti extends StatelessWidget {
  const EtiketRozeti({
    super.key,
    required this.text,
    required this.color,
    this.buyuk = false,
    this.icon,
  });

  final String text;
  final Color color;
  final bool buyuk;
  final IconData? icon;

  @override
  Widget build(BuildContext context) {
    final boyut = buyuk ? 12.5 : 11.5;
    return Container(
      padding: EdgeInsets.symmetric(
        horizontal: buyuk ? 8 : 7,
        vertical: buyuk ? 3.5 : 2.5,
      ),
      decoration: BoxDecoration(
        color: color.withValues(alpha: 0.12),
        borderRadius: BorderRadius.circular(999),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          if (icon != null) ...[
            Icon(icon, size: boyut + 1, color: color),
            const SizedBox(width: 3),
          ],
          Text(
            text,
            style: TextStyle(
              fontSize: boyut,
              fontWeight: FontWeight.w700,
              color: color,
            ),
          ),
        ],
      ),
    );
  }
}
