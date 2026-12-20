import 'package:flutter/material.dart';

import '../../cekirdek/tema/renkler.dart';
import '../../cekirdek/bilesenler/uygulama_logosu.dart';

class AcilisEkrani extends StatelessWidget {
  const AcilisEkrani({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Container(
        decoration: const BoxDecoration(
          gradient: LinearGradient(
            begin: Alignment.topLeft,
            end: Alignment.bottomRight,
            colors: [Renkler.primaryDark, Renkler.primary],
          ),
        ),
        child: const Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              UygulamaLogosu(onDark: true),
              SizedBox(height: 28),
              SizedBox(
                width: 24,
                height: 24,
                child: CircularProgressIndicator(
                  strokeWidth: 2.5,
                  color: Renkler.accent,
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
