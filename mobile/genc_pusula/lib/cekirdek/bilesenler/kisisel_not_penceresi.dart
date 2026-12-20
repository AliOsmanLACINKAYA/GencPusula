import 'package:flutter/material.dart';

Future<String?> kisiselNotSor(BuildContext context, String? mevcutNot) async {
  final kontrol = TextEditingController(text: mevcutNot ?? '');
  final not = await showDialog<String>(
    context: context,
    builder: (context) => AlertDialog(
      title: const Text('Kişisel Not'),
      content: TextField(
        controller: kontrol,
        maxLines: 4,
        maxLength: 1000,
        decoration: const InputDecoration(
          hintText: 'Bu fırsatla ilgili notun...',
        ),
      ),
      actions: [
        TextButton(
          onPressed: () => Navigator.pop(context),
          child: const Text('Vazgeç'),
        ),
        FilledButton(
          onPressed: () => Navigator.pop(context, kontrol.text.trim()),
          child: const Text('Kaydet'),
        ),
      ],
    ),
  );
  Future<void>.delayed(const Duration(milliseconds: 300), kontrol.dispose);
  return not;
}
