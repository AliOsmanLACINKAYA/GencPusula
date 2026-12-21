import 'package:flutter/material.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';

class TemaDurumu extends ChangeNotifier {
  TemaDurumu({FlutterSecureStorage? storage})
    : _storage = storage ?? const FlutterSecureStorage();

  static const _anahtar = 'genc_pusula_tema';

  final FlutterSecureStorage _storage;
  ThemeMode _mod = ThemeMode.light;

  ThemeMode get mod => _mod;
  bool get koyu => _mod == ThemeMode.dark;

  Future<void> baslat() async {
    try {
      final deger = await _storage.read(key: _anahtar);
      if (deger == 'dark' && _mod != ThemeMode.dark) {
        _mod = ThemeMode.dark;
        notifyListeners();
      }
    } catch (_) {}
  }

  Future<void> degistir() async {
    _mod = _mod == ThemeMode.dark ? ThemeMode.light : ThemeMode.dark;
    notifyListeners();
    try {
      await _storage.write(
        key: _anahtar,
        value: _mod == ThemeMode.dark ? 'dark' : 'light',
      );
    } catch (_) {}
  }
}

TemaDurumu temaDurumu = TemaDurumu();
