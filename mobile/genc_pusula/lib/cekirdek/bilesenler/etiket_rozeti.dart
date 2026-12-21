import 'package:flutter/material.dart';

class EtiketRozeti extends StatelessWidget {
  const EtiketRozeti({
    super.key,
    required this.text,
    required this.color,
    this.buyuk = false,
  });

  final String text;
  final Color color;
  final bool buyuk;

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: EdgeInsets.symmetric(
        horizontal: buyuk ? 12 : 10,
        vertical: buyuk ? 6 : 5,
      ),
      decoration: BoxDecoration(
        color: color.withValues(alpha: 0.10),
        borderRadius: BorderRadius.circular(999),
      ),
      child: Text(
        text,
        style: TextStyle(
          fontSize: buyuk ? 13 : 12,
          fontWeight: FontWeight.w700,
          color: color,
        ),
      ),
    );
  }
}
