import 'package:flutter/material.dart';

import '../tema/renkler.dart';

class YukariCikButonu extends StatefulWidget {
  const YukariCikButonu({super.key, required this.controller});

  final ScrollController controller;

  @override
  State<YukariCikButonu> createState() => _YukariCikButonuState();
}

class _YukariCikButonuState extends State<YukariCikButonu> {
  bool _gorunur = false;

  @override
  void initState() {
    super.initState();
    widget.controller.addListener(_dinle);
  }

  @override
  void didUpdateWidget(covariant YukariCikButonu oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.controller != widget.controller) {
      oldWidget.controller.removeListener(_dinle);
      widget.controller.addListener(_dinle);
    }
  }

  @override
  void dispose() {
    widget.controller.removeListener(_dinle);
    super.dispose();
  }

  void _dinle() {
    final gorunur =
        widget.controller.hasClients && widget.controller.offset > 280;
    if (gorunur != _gorunur && mounted) {
      setState(() => _gorunur = gorunur);
    }
  }

  void _cik() {
    final controller = widget.controller;
    if (!controller.hasClients) return;
    controller.animateTo(
      0,
      duration: const Duration(milliseconds: 280),
      curve: Curves.easeOutCubic,
    );
  }

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    final gorunur = _gorunur && widget.controller.hasClients;

    return AnimatedSwitcher(
      duration: const Duration(milliseconds: 160),
      transitionBuilder: (child, animation) => ScaleTransition(
        scale: animation,
        child: FadeTransition(opacity: animation, child: child),
      ),
      child: gorunur
          ? FloatingActionButton.small(
              key: const ValueKey('yukari'),
              heroTag: null,
              tooltip: 'Üste ışınlan',
              onPressed: _cik,
              backgroundColor: r.primary,
              foregroundColor: r.onPrimary,
              elevation: 2,
              child: const Icon(Icons.vertical_align_top_rounded, size: 20),
            )
          : const SizedBox.shrink(key: ValueKey('bos')),
    );
  }
}
