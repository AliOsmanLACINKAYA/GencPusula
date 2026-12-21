import 'package:flutter/material.dart';
import 'package:flutter_localizations/flutter_localizations.dart';

import 'cekirdek/yonlendirme/uygulama_yonlendirici.dart';
import 'cekirdek/tema/tema.dart';
import 'cekirdek/tema/tema_durumu.dart';

class GencPusulaUygulamasi extends StatelessWidget {
  const GencPusulaUygulamasi({super.key});

  @override
  Widget build(BuildContext context) {
    return ListenableBuilder(
      listenable: temaDurumu,
      builder: (context, _) => MaterialApp.router(
        title: 'Genç Pusula',
        debugShowCheckedModeBanner: false,
        locale: const Locale('tr', 'TR'),
        supportedLocales: const [Locale('tr', 'TR')],
        localizationsDelegates: const [
          GlobalMaterialLocalizations.delegate,
          GlobalWidgetsLocalizations.delegate,
          GlobalCupertinoLocalizations.delegate,
        ],
        theme: Tema.light,
        darkTheme: Tema.dark,
        themeMode: temaDurumu.mod,
        routerConfig: uygulamaYonlendirici,
      ),
    );
  }
}
