import 'dart:async';

import 'package:flutter/material.dart';

import 'uygulama.dart';
import 'cekirdek/durum/uygulama_durumu.dart';
import 'cekirdek/tema/tema_durumu.dart';

void main() {
  WidgetsFlutterBinding.ensureInitialized();
  unawaited(temaDurumu.baslat());
  unawaited(uygulamaDurumu.baslat());
  runApp(const GencPusulaUygulamasi());
}
