import 'dart:async';

import 'package:flutter/material.dart';

import '../tema/renkler.dart';
import '../yardimcilar/metin.dart';

const _araOneki = '__ara__';

class BolgeSecici extends StatefulWidget {
  const BolgeSecici({
    super.key,
    required this.sehir,
    required this.sehirler,
    required this.onSecim,
  });

  final String sehir;
  final List<String> sehirler;
  final ValueChanged<String> onSecim;

  @override
  State<BolgeSecici> createState() => _BolgeSeciciState();
}

class _BolgeSeciciState extends State<BolgeSecici> {
  late final TextEditingController _kontrol;
  final _odak = FocusNode();
  Timer? _zamanlayici;
  late String _uygulanan;

  @override
  void initState() {
    super.initState();
    _uygulanan = widget.sehir;
    _kontrol = TextEditingController(text: _uygulanan);
    _kontrol.addListener(_metinDegisti);
    _odak.addListener(_odakDegisti);
  }

  @override
  void didUpdateWidget(covariant BolgeSecici oldWidget) {
    super.didUpdateWidget(oldWidget);
    final yeni = widget.sehir;
    if (yeni != oldWidget.sehir) {
      _uygulanan = yeni;
      if (yeni != _kontrol.text.trim()) {
        _zamanlayici?.cancel();
        _kontrol.removeListener(_metinDegisti);
        _kontrol.value = TextEditingValue(
          text: yeni,
          selection: TextSelection.collapsed(offset: yeni.length),
        );
        _kontrol.addListener(_metinDegisti);
      }
    }
  }

  @override
  void dispose() {
    _zamanlayici?.cancel();
    _kontrol.removeListener(_metinDegisti);
    _odak.removeListener(_odakDegisti);
    _kontrol.dispose();
    _odak.dispose();
    super.dispose();
  }

  void _odakDegisti() {
    if (_odak.hasFocus) return;
    _zamanlayici?.cancel();
    if (_kontrol.text.trim() == _uygulanan) return;
    _kontrol.removeListener(_metinDegisti);
    _kontrol.value = TextEditingValue(
      text: _uygulanan,
      selection: TextSelection.collapsed(offset: _uygulanan.length),
    );
    _kontrol.addListener(_metinDegisti);
    if (mounted) setState(() {});
  }

  void _metinDegisti() {
    if (mounted) setState(() {});
    _zamanlayici?.cancel();
    final metin = _kontrol.text.trim();
    _zamanlayici = Timer(const Duration(seconds: 1), () {
      if (!mounted) return;
      _uygulanan = metin;
      if (metin != widget.sehir) widget.onSecim(metin);
    });
  }

  void _uygula(String deger) {
    _zamanlayici?.cancel();
    final metin = deger.trim();
    _uygulanan = metin;
    if (metin != widget.sehir) widget.onSecim(metin);
    _odak.unfocus();
  }

  String _secenekDegeri(String secenek) => secenek.startsWith(_araOneki)
      ? secenek.substring(_araOneki.length)
      : secenek;

  Iterable<String> _secenekler(TextEditingValue value) {
    final metin = value.text.trim();
    final k = trKucuk(metin);
    final eslesen = widget.sehirler
        .where((sehir) => k.isEmpty || trKucuk(sehir).contains(k))
        .toList();
    if (metin.isNotEmpty && !eslesen.any((sehir) => trKucuk(sehir) == k)) {
      return ['$_araOneki$metin', ...eslesen];
    }
    return eslesen;
  }

  void _temizle() {
    _zamanlayici?.cancel();
    _uygulanan = '';
    _kontrol.removeListener(_metinDegisti);
    _kontrol.clear();
    _kontrol.addListener(_metinDegisti);
    if (widget.sehir.isNotEmpty) widget.onSecim('');
    if (mounted) setState(() {});
  }

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    OutlineInputBorder sinir([Color? renk]) => OutlineInputBorder(
      borderRadius: BorderRadius.circular(999),
      borderSide: renk == null
          ? BorderSide.none
          : BorderSide(color: renk, width: 1.2),
    );

    return RawAutocomplete<String>(
      textEditingController: _kontrol,
      focusNode: _odak,
      optionsBuilder: _secenekler,
      displayStringForOption: _secenekDegeri,
      onSelected: (secenek) => _uygula(_secenekDegeri(secenek)),
      fieldViewBuilder: (context, controller, focusNode, onFieldSubmitted) {
        return TextField(
          controller: controller,
          focusNode: focusNode,
          textInputAction: TextInputAction.search,
          style: TextStyle(
            fontSize: 12.5,
            fontWeight: FontWeight.w600,
            color: r.heading,
          ),
          onSubmitted: _uygula,
          decoration: InputDecoration(
            hintText: 'Bölge',
            hintStyle: TextStyle(
              fontSize: 12.5,
              fontWeight: FontWeight.w600,
              color: r.muted,
            ),
            prefixIcon: Icon(Icons.place_outlined, size: 16, color: r.muted),
            prefixIconConstraints: const BoxConstraints(
              minWidth: 30,
              minHeight: 38,
            ),
            suffixIconConstraints: const BoxConstraints(
              minWidth: 32,
              minHeight: 36,
            ),
            suffixIcon: _kontrol.text.isEmpty
                ? const Padding(
                    padding: EdgeInsets.only(right: 6),
                    child: Icon(Icons.expand_more_rounded, size: 16),
                  )
                : IconButton(
                    onPressed: _temizle,
                    tooltip: 'Bölgeyi temizle',
                    padding: EdgeInsets.zero,
                    constraints: const BoxConstraints.tightFor(
                      width: 32,
                      height: 36,
                    ),
                    iconSize: 19,
                    icon: const Icon(Icons.close_rounded),
                  ),
            isDense: true,
            filled: true,
            fillColor: r.surface2,
            contentPadding: const EdgeInsets.symmetric(
              horizontal: 8,
              vertical: 10,
            ),
            border: sinir(),
            enabledBorder: sinir(),
            focusedBorder: sinir(r.primary.withValues(alpha: 0.45)),
          ),
        );
      },
      optionsViewBuilder: (context, onSelected, options) {
        final secenekListesi = options.toList();
        if (secenekListesi.isEmpty) return const SizedBox.shrink();
        final ekran = MediaQuery.sizeOf(context).width;
        final genislik = (ekran * 0.55).clamp(190.0, 260.0);

        return Align(
          alignment: Alignment.topLeft,
          child: Material(
            color: r.surface,
            elevation: 6,
            borderRadius: BorderRadius.circular(14),
            clipBehavior: Clip.antiAlias,
            child: SizedBox(
              width: genislik,
              child: ConstrainedBox(
                constraints: const BoxConstraints(maxHeight: 240),
                child: ListView.builder(
                  padding: const EdgeInsets.symmetric(vertical: 4),
                  shrinkWrap: true,
                  itemCount: secenekListesi.length,
                  itemBuilder: (context, i) {
                    final secenek = secenekListesi[i];
                    final aramaMi = secenek.startsWith(_araOneki);
                    final deger = _secenekDegeri(secenek);
                    final secili = !aramaMi && deger == widget.sehir;

                    return InkWell(
                      onTap: () => onSelected(secenek),
                      child: Container(
                        padding: const EdgeInsets.symmetric(
                          horizontal: 10,
                          vertical: 9,
                        ),
                        color: secili ? r.surface2 : Colors.transparent,
                        child: Row(
                          children: [
                            Icon(
                              aramaMi
                                  ? Icons.search_rounded
                                  : Icons.place_outlined,
                              size: 16,
                              color: secili ? r.heading : r.muted,
                            ),
                            const SizedBox(width: 8),
                            Expanded(
                              child: Text(
                                aramaMi ? '“$deger” için ara' : deger,
                                maxLines: 1,
                                overflow: TextOverflow.ellipsis,
                                style: TextStyle(
                                  fontSize: 13,
                                  fontWeight: secili
                                      ? FontWeight.w700
                                      : FontWeight.w500,
                                  color: r.heading,
                                ),
                              ),
                            ),
                            if (secili)
                              Icon(
                                Icons.check_rounded,
                                size: 17,
                                color: r.heading,
                              ),
                          ],
                        ),
                      ),
                    );
                  },
                ),
              ),
            ),
          ),
        );
      },
    );
  }
}
