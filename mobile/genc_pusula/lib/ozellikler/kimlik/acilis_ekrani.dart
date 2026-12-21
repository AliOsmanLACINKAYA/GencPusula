import 'package:flutter/material.dart';

import '../../cekirdek/bilesenler/uygulama_logosu.dart';
import '../../cekirdek/tema/renkler.dart';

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
            colors: [Renkler.koyuBaslangic, Renkler.koyuBitis],
          ),
        ),
        child: const Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              UygulamaLogosu(onDark: true),
              SizedBox(height: 26),
              SizedBox(
                width: 22,
                height: 22,
                child: CircularProgressIndicator(
                  strokeWidth: 2.4,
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
