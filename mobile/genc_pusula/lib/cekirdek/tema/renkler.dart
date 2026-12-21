import 'package:flutter/material.dart';

class UygulamaRenkleri extends ThemeExtension<UygulamaRenkleri> {
  const UygulamaRenkleri({
    required this.bg,
    required this.surface,
    required this.surface2,
    required this.border,
    required this.heading,
    required this.text,
    required this.muted,
    required this.primary,
    required this.onPrimary,
    required this.accent,
    required this.success,
    required this.error,
    required this.warning,
    required this.bursBg,
    required this.bursFg,
    required this.stajBg,
    required this.stajFg,
    required this.etkinlikBg,
    required this.etkinlikFg,
    required this.yarismaBg,
    required this.yarismaFg,
    required this.digerBg,
    required this.digerFg,
    required this.snackBg,
    required this.snackFg,
  });

  final Color bg;
  final Color surface;
  final Color surface2;
  final Color border;
  final Color heading;
  final Color text;
  final Color muted;
  final Color primary;
  final Color onPrimary;
  final Color accent;
  final Color success;
  final Color error;
  final Color warning;
  final Color bursBg;
  final Color bursFg;
  final Color stajBg;
  final Color stajFg;
  final Color etkinlikBg;
  final Color etkinlikFg;
  final Color yarismaBg;
  final Color yarismaFg;
  final Color digerBg;
  final Color digerFg;
  final Color snackBg;
  final Color snackFg;

  static const light = UygulamaRenkleri(
    bg: Color(0xFFF2F1EC),
    surface: Color(0xFFFBFAF7),
    surface2: Color(0xFFECEAE4),
    border: Color(0x1A212931),
    heading: Color(0xFF1D2329),
    text: Color(0xFF2C333A),
    muted: Color(0xFF68727D),
    primary: Color(0xFF212529),
    onPrimary: Color(0xFFFFFFFF),
    accent: Color(0xFFF2A33A),
    success: Color(0xFF2E8B68),
    error: Color(0xFFCC4B45),
    warning: Color(0xFFAD7A1C),
    bursBg: Color(0xFFEEF2FF),
    bursFg: Color(0xFF4338CA),
    stajBg: Color(0xFFECFEFF),
    stajFg: Color(0xFF0E7490),
    etkinlikBg: Color(0xFFFFF7ED),
    etkinlikFg: Color(0xFFC2410C),
    yarismaBg: Color(0xFFFEFCE8),
    yarismaFg: Color(0xFFA16207),
    digerBg: Color(0xFFF1F5F9),
    digerFg: Color(0xFF475569),
    snackBg: Color(0xFF212529),
    snackFg: Color(0xFFFFFFFF),
  );

  static const dark = UygulamaRenkleri(
    bg: Color(0xFF0E1216),
    surface: Color(0xFF161C22),
    surface2: Color(0xFF1E262F),
    border: Color(0x17FFFFFF),
    heading: Color(0xFFEEF2F6),
    text: Color(0xFFD5DCE3),
    muted: Color(0xFF919DAA),
    primary: Color(0xFFE2E8F0),
    onPrimary: Color(0xFF0E1216),
    accent: Color(0xFFF2A33A),
    success: Color(0xFF7BD8AB),
    error: Color(0xFFF2A1AA),
    warning: Color(0xFFFFD76D),
    bursBg: Color(0x296364F1),
    bursFg: Color(0xFFA5B4FC),
    stajBg: Color(0x2406B6D4),
    stajFg: Color(0xFF67E8F9),
    etkinlikBg: Color(0x24F97316),
    etkinlikFg: Color(0xFFFDBA74),
    yarismaBg: Color(0x24EAB308),
    yarismaFg: Color(0xFFFDE047),
    digerBg: Color(0x241094B8),
    digerFg: Color(0xFFCBD5E1),
    snackBg: Color(0xFFE2E8F0),
    snackFg: Color(0xFF0E1216),
  );

  @override
  UygulamaRenkleri copyWith({
    Color? bg,
    Color? surface,
    Color? surface2,
    Color? border,
    Color? heading,
    Color? text,
    Color? muted,
    Color? primary,
    Color? onPrimary,
    Color? accent,
    Color? success,
    Color? error,
    Color? warning,
    Color? snackBg,
    Color? snackFg,
  }) => UygulamaRenkleri(
    bg: bg ?? this.bg,
    surface: surface ?? this.surface,
    surface2: surface2 ?? this.surface2,
    border: border ?? this.border,
    heading: heading ?? this.heading,
    text: text ?? this.text,
    muted: muted ?? this.muted,
    primary: primary ?? this.primary,
    onPrimary: onPrimary ?? this.onPrimary,
    accent: accent ?? this.accent,
    success: success ?? this.success,
    error: error ?? this.error,
    warning: warning ?? this.warning,
    bursBg: bursBg,
    bursFg: bursFg,
    stajBg: stajBg,
    stajFg: stajFg,
    etkinlikBg: etkinlikBg,
    etkinlikFg: etkinlikFg,
    yarismaBg: yarismaBg,
    yarismaFg: yarismaFg,
    digerBg: digerBg,
    digerFg: digerFg,
    snackBg: snackBg ?? this.snackBg,
    snackFg: snackFg ?? this.snackFg,
  );

  @override
  UygulamaRenkleri lerp(UygulamaRenkleri? other, double t) =>
      other == null ? this : (t < 0.5 ? this : other);
}

extension RenkErisimi on BuildContext {
  UygulamaRenkleri get renk =>
      Theme.of(this).extension<UygulamaRenkleri>() ?? UygulamaRenkleri.light;
}

abstract final class Renkler {
  static const accent = Color(0xFFF2A33A);
  static const koyuBaslangic = Color(0xFF14181C);
  static const koyuBitis = Color(0xFF212529);
}
