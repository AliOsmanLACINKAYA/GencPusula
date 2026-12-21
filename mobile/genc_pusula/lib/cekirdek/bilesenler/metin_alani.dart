import 'package:flutter/material.dart';

import '../tema/renkler.dart';
import '../yardimcilar/metin.dart';

InputDecoration duzDekor(
  BuildContext context,
  String label, {
  IconData? prefixIcon,
  Widget? suffixIcon,
  String? hint,
  bool sik = false,
}) {
  final r = context.renk;
  return InputDecoration(
    labelText: label,
    hintText: hint,
    labelStyle: TextStyle(fontSize: 15.5, color: r.muted),
    floatingLabelStyle: TextStyle(
      fontSize: 15,
      fontWeight: FontWeight.w600,
      color: r.muted,
    ),
    isDense: sik ? true : null,
    contentPadding: sik ? const EdgeInsets.symmetric(vertical: 8) : null,
    filled: false,
    border: InputBorder.none,
    enabledBorder: InputBorder.none,
    focusedBorder: InputBorder.none,
    prefixIcon: prefixIcon == null ? null : Icon(prefixIcon, size: 18),
    suffixIcon: suffixIcon,
  );
}

class UygulamaMetinAlani extends StatelessWidget {
  const UygulamaMetinAlani({
    super.key,
    required this.controller,
    required this.label,
    this.focusNode,
    this.hint,
    this.prefixIcon,
    this.suffixIcon,
    this.obscureText = false,
    this.keyboardType,
    this.textInputAction,
    this.validator,
    this.onFieldSubmitted,
    this.maxLines = 1,
    this.duz = false,
    this.sik = false,
  });

  final TextEditingController controller;
  final FocusNode? focusNode;
  final String label;
  final String? hint;
  final IconData? prefixIcon;
  final Widget? suffixIcon;
  final bool obscureText;
  final TextInputType? keyboardType;
  final TextInputAction? textInputAction;
  final FormFieldValidator<String>? validator;
  final ValueChanged<String>? onFieldSubmitted;
  final int? maxLines;
  final bool duz;
  final bool sik;

  @override
  Widget build(BuildContext context) {
    final dekor = duz
        ? duzDekor(
            context,
            label,
            prefixIcon: prefixIcon,
            suffixIcon: suffixIcon,
            hint: hint,
            sik: sik,
          )
        : InputDecoration(
            labelText: label,
            hintText: hint,
            prefixIcon: prefixIcon == null ? null : Icon(prefixIcon, size: 18),
            suffixIcon: suffixIcon,
          );
    return TextFormField(
      controller: controller,
      focusNode: focusNode,
      obscureText: obscureText,
      keyboardType: keyboardType,
      textInputAction: textInputAction,
      validator: validator,
      onFieldSubmitted: onFieldSubmitted,
      maxLines: maxLines,
      decoration: dekor.copyWith(
        suffixIconConstraints: const BoxConstraints(
          minWidth: 38,
          minHeight: 38,
        ),
      ),
    );
  }
}

class OneriliMetinAlani extends StatelessWidget {
  const OneriliMetinAlani({
    super.key,
    required this.controller,
    required this.label,
    required this.secenekler,
    this.focusNode,
    this.icon,
    this.hint,
    this.validator,
    this.textInputAction,
    this.coklu = false,
    this.sik = false,
  });

  final TextEditingController controller;
  final FocusNode? focusNode;
  final String label;
  final List<String> secenekler;
  final IconData? icon;
  final String? hint;
  final FormFieldValidator<String>? validator;
  final TextInputAction? textInputAction;
  final bool coklu;
  final bool sik;

  @override
  Widget build(BuildContext context) {
    var onceki = controller.text;
    return LayoutBuilder(
      builder: (context, constraints) {
        final r = context.renk;
        return RawAutocomplete<String>(
          textEditingController: controller,
          focusNode: focusNode,
          optionsBuilder: (value) {
            onceki = value.text;
            final i = onceki.lastIndexOf(',');
            final parca = (coklu && i >= 0 ? onceki.substring(i + 1) : onceki)
                .trim();
            final k = trKucuk(parca);
            final secili = coklu
                ? onceki
                      .split(',')
                      .map((e) => trKucuk(e.trim()))
                      .where((e) => e.isNotEmpty)
                      .toSet()
                : <String>{};
            return secenekler.where(
              (s) =>
                  !secili.contains(trKucuk(s)) &&
                  (k.isEmpty || trKucuk(s).contains(k)),
            );
          },
          onSelected: (secenek) {
            if (coklu) {
              final i = onceki.lastIndexOf(',');
              final onek = i >= 0 ? onceki.substring(0, i + 1) : '';
              final yeni = onek.trim().isEmpty
                  ? secenek
                  : '${onek.trimRight()} $secenek';
              controller.value = TextEditingValue(
                text: yeni,
                selection: TextSelection.collapsed(offset: yeni.length),
              );
            }
            FocusManager.instance.primaryFocus?.unfocus();
          },
          fieldViewBuilder: (context, ctrl, odak, onFieldSubmitted) =>
              UygulamaMetinAlani(
                controller: ctrl,
                focusNode: odak,
                duz: true,
                sik: sik,
                label: label,
                hint: hint,
                prefixIcon: icon,
                textInputAction: textInputAction,
                validator: validator,
                onFieldSubmitted: (_) => onFieldSubmitted(),
              ),
          optionsViewBuilder: (context, onSelected, options) {
            final liste = options.toList();
            return Align(
              alignment: Alignment.topLeft,
              child: Material(
                color: r.surface,
                elevation: 4,
                borderRadius: BorderRadius.circular(14),
                clipBehavior: Clip.antiAlias,
                child: Container(
                  width: constraints.maxWidth,
                  constraints: BoxConstraints(maxHeight: sik ? 200 : 240),
                  decoration: BoxDecoration(
                    borderRadius: BorderRadius.circular(14),
                    border: Border.all(color: r.border),
                  ),
                  child: ListView.builder(
                    padding: const EdgeInsets.symmetric(vertical: 4),
                    shrinkWrap: true,
                    itemCount: liste.length,
                    itemBuilder: (context, i) {
                      final secenek = liste[i];
                      return InkWell(
                        onTap: () => onSelected(secenek),
                        child: Padding(
                          padding: EdgeInsets.symmetric(
                            horizontal: sik ? 12 : 14,
                            vertical: sik ? 8 : 9,
                          ),
                          child: Text(
                            secenek,
                            maxLines: 1,
                            overflow: TextOverflow.ellipsis,
                            style: TextStyle(
                              fontSize: 13,
                              fontWeight: FontWeight.w500,
                              color: r.text,
                            ),
                          ),
                        ),
                      );
                    },
                  ),
                ),
              ),
            );
          },
        );
      },
    );
  }
}
