import 'package:flutter/material.dart';

class DuyarliGovde extends StatelessWidget {
  const DuyarliGovde({super.key, required this.child, required this.maxWidth});

  final Widget child;
  final double maxWidth;

  @override
  Widget build(BuildContext context) => LayoutBuilder(
    builder: (context, c) => Align(
      alignment: Alignment.topCenter,
      child: SizedBox(
        width: c.maxWidth > maxWidth ? maxWidth : c.maxWidth,
        child: child,
      ),
    ),
  );
}

int duyarliKolonSayisi(double g) => g >= 1000
    ? 3
    : g >= 640
    ? 2
    : 1;
