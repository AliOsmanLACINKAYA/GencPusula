String trTarih(DateTime tarih) {
  final yerel = tarih.toLocal();
  final gun = yerel.day.toString().padLeft(2, '0');
  final ay = yerel.month.toString().padLeft(2, '0');
  return '$gun.$ay.${yerel.year}';
}

String trSaat(DateTime tarih) {
  final yerel = tarih.toLocal();
  final saat = yerel.hour.toString().padLeft(2, '0');
  final dakika = yerel.minute.toString().padLeft(2, '0');
  return '$saat:$dakika';
}

String trTarihSaat(DateTime tarih) {
  final yerel = tarih.toLocal();
  return '${trTarih(yerel)} ${trSaat(yerel)}';
}

int kalanGunHesapla(DateTime tarih) {
  final bugun = DateTime.now();
  final simdi = DateTime(bugun.year, bugun.month, bugun.day);
  final son = tarih.toLocal();
  return DateTime(son.year, son.month, son.day).difference(simdi).inDays;
}

String kalanGunMetni(int gun) => gun < 0
    ? 'Süresi Doldu'
    : gun == 0
    ? 'Son Gün'
    : '$gun gün kaldı';
