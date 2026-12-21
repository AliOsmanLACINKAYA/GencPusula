import 'package:flutter/material.dart';

import '../../paylasilan/modeller/kayitli_firsat.dart';
import 'menu_secim.dart';

const basvuruDurumuSecenekleri = [
  MenuOgesi(
    deger: 'İlgileniyorum',
    etiket: 'İlgileniyorum',
    ikon: Icons.bookmark_outline,
  ),
  MenuOgesi(
    deger: 'Hazırlanıyorum',
    etiket: 'Hazırlanıyorum',
    ikon: Icons.edit_note_outlined,
  ),
  MenuOgesi(deger: 'Başvurdum', etiket: 'Başvurdum', ikon: Icons.send_outlined),
];

IconData basvuruDurumuIkonu(String? durum) => switch (durum) {
  'İlgileniyorum' => Icons.bookmark_outline,
  'Hazırlanıyorum' => Icons.edit_note_outlined,
  'Başvurdum' => Icons.send_outlined,
  _ => Icons.flag_outlined,
};

class BasvuruAlani extends StatelessWidget {
  const BasvuruAlani({
    super.key,
    required this.kayit,
    required this.onDurumSec,
  });

  final KayitliFirsat kayit;
  final ValueChanged<String> onDurumSec;

  @override
  Widget build(BuildContext context) {
    final durum = kayit.basvuruDurumu;
    return MenuSecim(
      deger: durum,
      etiket: durum.isEmpty ? 'Durum seç' : durum,
      ikon: basvuruDurumuIkonu(durum),
      arac: 'Başvuru durumu',
      secenekler: basvuruDurumuSecenekleri,
      onSecim: onDurumSec,
    );
  }
}
