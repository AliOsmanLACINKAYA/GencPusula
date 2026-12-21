import 'package:flutter/material.dart';

import '../tema/renkler.dart';

class AramaAlani extends StatelessWidget {
  const AramaAlani({
    super.key,
    required this.controller,
    required this.hint,
    this.onSubmitted,
    this.onTemizle,
  });

  final TextEditingController controller;
  final String hint;
  final ValueChanged<String>? onSubmitted;
  final VoidCallback? onTemizle;

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    return TextField(
      controller: controller,
      textInputAction: TextInputAction.search,
      onSubmitted: onSubmitted,
      decoration: InputDecoration(
        hintText: hint,
        prefixIcon: Icon(Icons.search_rounded, size: 19, color: r.muted),
        border: OutlineInputBorder(
          borderRadius: BorderRadius.circular(999),
          borderSide: BorderSide.none,
        ),
        enabledBorder: OutlineInputBorder(
          borderRadius: BorderRadius.circular(999),
          borderSide: BorderSide.none,
        ),
        focusedBorder: OutlineInputBorder(
          borderRadius: BorderRadius.circular(999),
          borderSide: BorderSide(
            color: r.primary.withValues(alpha: 0.45),
            width: 1.2,
          ),
        ),
        suffixIconConstraints: const BoxConstraints(
          minWidth: 40,
          minHeight: 40,
        ),
        suffixIcon: IconButton(
          onPressed: onTemizle,
          tooltip: 'Filtreleri temizle',
          padding: EdgeInsets.zero,
          constraints: const BoxConstraints.tightFor(width: 40, height: 40),
          iconSize: 21,
          color: r.muted,
          disabledColor: r.muted.withValues(alpha: 0.28),
          icon: const Icon(Icons.close_rounded),
        ),
      ),
    );
  }
}
