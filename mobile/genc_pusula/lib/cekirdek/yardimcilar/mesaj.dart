import 'package:flutter/material.dart';

void mesajGoster(
  BuildContext context,
  String? metin, {
  SnackBarAction? aksiyon,
}) {
  if (metin == null) return;
  ScaffoldMessenger.of(context)
      .showSnackBar(SnackBar(content: Text(metin), action: aksiyon));
}
