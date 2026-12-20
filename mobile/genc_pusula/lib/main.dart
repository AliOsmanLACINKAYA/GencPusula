import 'dart:async';

import 'package:flutter/material.dart';

import 'uygulama.dart';
import 'cekirdek/durum/uygulama_durumu.dart';

void main() {
  WidgetsFlutterBinding.ensureInitialized();
  unawaited(uygulamaDurumu.baslat());
  runApp(const GencPusulaUygulamasi());
}
