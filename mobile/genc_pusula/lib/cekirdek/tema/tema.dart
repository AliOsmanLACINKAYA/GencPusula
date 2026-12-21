import 'package:flutter/material.dart';

import 'renkler.dart';

abstract final class Tema {
  static ThemeData get light => _tema(UygulamaRenkleri.light, Brightness.light);

  static ThemeData get dark => _tema(UygulamaRenkleri.dark, Brightness.dark);

  static ThemeData _tema(UygulamaRenkleri r, Brightness parlaklik) {
    final scheme =
        ColorScheme.fromSeed(
          seedColor: const Color(0xFF212529),
          brightness: parlaklik,
        ).copyWith(
          primary: r.primary,
          onPrimary: r.onPrimary,
          secondary: r.accent,
          onSecondary: r.heading,
          error: r.error,
          onError: r.surface,
          surface: r.surface,
          onSurface: r.heading,
          onSurfaceVariant: r.muted,
          outline: r.border,
          outlineVariant: r.border,
          surfaceContainerLowest: r.surface,
          surfaceContainerLow: r.surface,
          surfaceContainer: r.surface,
          surfaceContainerHigh: r.surface2,
          surfaceContainerHighest: r.surface2,
        );

    OutlineInputBorder sinir([Color? renk, double kalinlik = 1.3]) =>
        OutlineInputBorder(
          borderRadius: BorderRadius.circular(14),
          borderSide: renk == null
              ? BorderSide.none
              : BorderSide(color: renk, width: kalinlik),
        );

    final base = ThemeData(
      useMaterial3: true,
      brightness: parlaklik,
      colorScheme: scheme,
      visualDensity: VisualDensity.compact,
      extensions: [r],
    );

    final textTheme = base.textTheme
        .apply(bodyColor: r.text, displayColor: r.heading)
        .copyWith(
          headlineSmall: base.textTheme.headlineSmall?.copyWith(
            fontSize: 20,
            fontWeight: FontWeight.w700,
            letterSpacing: -0.3,
            height: 1.2,
            color: r.heading,
          ),
          titleLarge: base.textTheme.titleLarge?.copyWith(
            fontSize: 18,
            fontWeight: FontWeight.w700,
            letterSpacing: -0.2,
            color: r.heading,
          ),
          titleMedium: base.textTheme.titleMedium?.copyWith(
            fontSize: 15,
            fontWeight: FontWeight.w700,
            color: r.heading,
          ),
          titleSmall: base.textTheme.titleSmall?.copyWith(
            fontSize: 13.5,
            fontWeight: FontWeight.w700,
            color: r.heading,
          ),
          bodyLarge: base.textTheme.bodyLarge?.copyWith(
            fontSize: 14.5,
            height: 1.45,
            color: r.text,
          ),
          bodyMedium: base.textTheme.bodyMedium?.copyWith(
            fontSize: 13.5,
            height: 1.45,
            color: r.text,
          ),
          bodySmall: base.textTheme.bodySmall?.copyWith(
            fontSize: 12,
            height: 1.35,
            color: r.muted,
          ),
          labelLarge: base.textTheme.labelLarge?.copyWith(
            fontSize: 13.5,
            fontWeight: FontWeight.w600,
            color: r.text,
          ),
        );

    return base.copyWith(
      scaffoldBackgroundColor: r.bg,
      textTheme: textTheme,
      splashFactory: InkSparkle.splashFactory,
      appBarTheme: AppBarTheme(
        elevation: 0,
        scrolledUnderElevation: 0,
        surfaceTintColor: Colors.transparent,
        backgroundColor: r.bg,
        foregroundColor: r.heading,
        toolbarHeight: 54,
        centerTitle: false,
        titleTextStyle: TextStyle(
          fontSize: 17,
          fontWeight: FontWeight.w700,
          color: r.heading,
        ),
        iconTheme: IconThemeData(size: 22, color: r.heading),
        actionsIconTheme: IconThemeData(size: 22, color: r.heading),
      ),
      inputDecorationTheme: InputDecorationThemeData(
        isDense: true,
        filled: true,
        fillColor: r.surface2,
        contentPadding: const EdgeInsets.symmetric(
          horizontal: 13,
          vertical: 12,
        ),
        prefixIconConstraints: const BoxConstraints(
          minWidth: 38,
          minHeight: 38,
        ),
        prefixIconColor: r.muted,
        suffixIconColor: r.muted,
        hintStyle: TextStyle(color: r.muted, fontSize: 13.5),
        labelStyle: TextStyle(color: r.muted, fontSize: 13.5),
        floatingLabelStyle: TextStyle(color: r.heading, fontSize: 13),
        errorStyle: TextStyle(fontSize: 11.5, color: r.error),
        border: sinir(),
        enabledBorder: sinir(),
        focusedBorder: sinir(r.primary.withValues(alpha: 0.55)),
        errorBorder: sinir(r.error, 1.2),
        focusedErrorBorder: sinir(r.error),
      ),
      filledButtonTheme: FilledButtonThemeData(
        style: FilledButton.styleFrom(
          backgroundColor: r.primary,
          foregroundColor: r.onPrimary,
          disabledBackgroundColor: r.primary.withValues(alpha: 0.4),
          disabledForegroundColor: r.onPrimary.withValues(alpha: 0.8),
          minimumSize: const Size(0, 42),
          padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 10),
          shape: const StadiumBorder(),
          textStyle: const TextStyle(fontSize: 14, fontWeight: FontWeight.w700),
        ),
      ),
      outlinedButtonTheme: OutlinedButtonThemeData(
        style: OutlinedButton.styleFrom(
          foregroundColor: r.heading,
          side: BorderSide(color: r.border),
          minimumSize: const Size(0, 40),
          padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 8),
          shape: const StadiumBorder(),
          textStyle: const TextStyle(
            fontSize: 13.5,
            fontWeight: FontWeight.w600,
          ),
        ),
      ),
      textButtonTheme: TextButtonThemeData(
        style: TextButton.styleFrom(
          foregroundColor: r.heading,
          visualDensity: VisualDensity.compact,
          padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 6),
          shape: const StadiumBorder(),
          textStyle: const TextStyle(fontSize: 13, fontWeight: FontWeight.w600),
        ),
      ),
      iconButtonTheme: IconButtonThemeData(
        style: IconButton.styleFrom(
          foregroundColor: r.heading,
          visualDensity: VisualDensity.compact,
          tapTargetSize: MaterialTapTargetSize.shrinkWrap,
        ),
      ),
      chipTheme: ChipThemeData(
        backgroundColor: r.surface2,
        selectedColor: r.primary,
        disabledColor: r.surface2,
        side: BorderSide.none,
        padding: const EdgeInsets.symmetric(horizontal: 6, vertical: 0),
        labelStyle: TextStyle(
          fontSize: 12.5,
          fontWeight: FontWeight.w600,
          color: r.text,
        ),
        secondaryLabelStyle: TextStyle(
          fontSize: 12.5,
          fontWeight: FontWeight.w600,
          color: r.onPrimary,
        ),
        shape: const StadiumBorder(),
      ),
      cardTheme: CardThemeData(
        elevation: 0,
        color: r.surface,
        surfaceTintColor: Colors.transparent,
        margin: EdgeInsets.zero,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(16),
          side: BorderSide(color: r.border),
        ),
      ),
      dividerTheme: DividerThemeData(color: r.border, thickness: 1, space: 1),
      navigationBarTheme: NavigationBarThemeData(
        height: 64,
        backgroundColor: r.surface,
        surfaceTintColor: Colors.transparent,
        elevation: 0,
        indicatorColor: r.surface2,
        labelBehavior: NavigationDestinationLabelBehavior.alwaysShow,
        labelTextStyle: WidgetStateProperty.resolveWith(
          (states) => TextStyle(
            fontSize: 10.5,
            fontWeight: states.contains(WidgetState.selected)
                ? FontWeight.w700
                : FontWeight.w600,
            color: states.contains(WidgetState.selected) ? r.heading : r.muted,
          ),
        ),
        iconTheme: WidgetStateProperty.resolveWith(
          (states) => IconThemeData(
            size: 22,
            color: states.contains(WidgetState.selected) ? r.heading : r.muted,
          ),
        ),
      ),
      snackBarTheme: SnackBarThemeData(
        behavior: SnackBarBehavior.floating,
        backgroundColor: r.snackBg,
        elevation: 3,
        insetPadding: const EdgeInsets.fromLTRB(12, 0, 12, 12),
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(14)),
        showCloseIcon: true,
        closeIconColor: r.snackFg.withValues(alpha: 0.7),
        contentTextStyle: TextStyle(
          color: r.snackFg,
          fontSize: 13,
          fontWeight: FontWeight.w500,
        ),
        actionTextColor: r.accent,
      ),
      dialogTheme: DialogThemeData(
        backgroundColor: r.surface,
        surfaceTintColor: Colors.transparent,
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(20)),
        titleTextStyle: textTheme.titleMedium?.copyWith(fontSize: 16),
      ),
      bottomSheetTheme: BottomSheetThemeData(
        backgroundColor: r.surface,
        surfaceTintColor: Colors.transparent,
        modalBackgroundColor: r.surface,
        shape: const RoundedRectangleBorder(
          borderRadius: BorderRadius.vertical(top: Radius.circular(22)),
        ),
      ),
      popupMenuTheme: PopupMenuThemeData(
        color: r.surface,
        surfaceTintColor: Colors.transparent,
        elevation: 6,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(14),
          side: BorderSide(color: r.border),
        ),
        textStyle: TextStyle(fontSize: 13.5, color: r.text),
      ),
      checkboxTheme: CheckboxThemeData(
        materialTapTargetSize: MaterialTapTargetSize.shrinkWrap,
        visualDensity: VisualDensity.compact,
        side: BorderSide(color: r.muted.withValues(alpha: 0.6), width: 1.5),
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(4)),
        fillColor: WidgetStateProperty.resolveWith(
          (states) => states.contains(WidgetState.selected) ? r.success : null,
        ),
        checkColor: WidgetStateProperty.all(r.surface),
      ),
      switchTheme: SwitchThemeData(
        thumbColor: WidgetStateProperty.resolveWith(
          (states) =>
              states.contains(WidgetState.selected) ? r.onPrimary : r.muted,
        ),
        trackColor: WidgetStateProperty.resolveWith(
          (states) =>
              states.contains(WidgetState.selected) ? r.primary : r.surface2,
        ),
        trackOutlineColor: WidgetStateProperty.all(r.border),
        materialTapTargetSize: MaterialTapTargetSize.shrinkWrap,
      ),
      expansionTileTheme: ExpansionTileThemeData(
        iconColor: r.heading,
        collapsedIconColor: r.muted,
        textColor: r.heading,
        collapsedTextColor: r.heading,
        shape: const Border(),
        collapsedShape: const Border(),
      ),
      progressIndicatorTheme: ProgressIndicatorThemeData(
        color: r.primary,
        linearTrackColor: r.surface2,
      ),
    );
  }
}
