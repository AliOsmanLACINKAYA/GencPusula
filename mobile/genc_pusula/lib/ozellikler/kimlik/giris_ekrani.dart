import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/yardimcilar/dogrulayicilar.dart';
import '../../cekirdek/yardimcilar/mesaj.dart';
import '../../cekirdek/bilesenler/uygulama_butonu.dart';
import '../../cekirdek/bilesenler/kimlik_iskeleti.dart';
import '../../cekirdek/bilesenler/metin_alani.dart';

class GirisEkrani extends StatefulWidget {
  const GirisEkrani({super.key});

  @override
  State<GirisEkrani> createState() => _GirisEkraniState();
}

class _GirisEkraniState extends State<GirisEkrani> {
  final _formKey = GlobalKey<FormState>();
  final _email = TextEditingController();
  final _parola = TextEditingController();
  bool _gizliParola = true;
  bool _yukleniyor = false;

  @override
  void dispose() {
    _email.dispose();
    _parola.dispose();
    super.dispose();
  }

  Future<void> _girisYap() async {
    if (_yukleniyor || !_formKey.currentState!.validate()) return;

    setState(() => _yukleniyor = true);
    try {
      await uygulamaDurumu.girisYap(_email.text.trim(), _parola.text);
    } catch (e) {
      if (mounted) {
        mesajGoster(context, hataMesaji(e, 'Giriş yapılamadı. Tekrar dene.'));
      }
    } finally {
      if (mounted) setState(() => _yukleniyor = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return KimlikIskeleti(
      title: 'Tekrar hoş geldin',
      subtitle: 'Fırsatları kaçırmamak için hesabına giriş yap.',
      child: Form(
        key: _formKey,
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            UygulamaMetinAlani(
              controller: _email,
              label: 'E-posta',
              hint: 'ornek@universite.edu.tr',
              prefixIcon: Icons.mail_outline,
              keyboardType: TextInputType.emailAddress,
              textInputAction: TextInputAction.next,
              validator: epostaDogrula,
            ),
            const SizedBox(height: 10),
            UygulamaMetinAlani(
              controller: _parola,
              label: 'Parola',
              prefixIcon: Icons.lock_outline,
              obscureText: _gizliParola,
              textInputAction: TextInputAction.done,
              onFieldSubmitted: (_) => _girisYap(),
              validator: parolaDogrula,
              suffixIcon: IconButton(
                onPressed: () {
                  setState(() => _gizliParola = !_gizliParola);
                },
                icon: Icon(
                  _gizliParola
                      ? Icons.visibility_outlined
                      : Icons.visibility_off_outlined,
                ),
              ),
            ),
            const SizedBox(height: 14),
            UygulamaButonu(
              label: 'Giriş yap',
              icon: Icons.login_rounded,
              isLoading: _yukleniyor,
              onPressed: _girisYap,
            ),
            TextButton.icon(
              onPressed: () => context.push('/register'),
              icon: const Icon(Icons.person_add_alt_1_outlined, size: 16),
              label: const Text('Hesabın yok mu? Kayıt ol'),
            ),
          ],
        ),
      ),
    );
  }
}
