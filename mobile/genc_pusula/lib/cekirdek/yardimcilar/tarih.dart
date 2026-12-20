String trTarih(DateTime tarih) {
  final yerel = tarih.toLocal();
  final gun = yerel.day.toString().padLeft(2, '0');
  final ay = yerel.month.toString().padLeft(2, '0');
  return '$gun.$ay.${yerel.year}';
}
