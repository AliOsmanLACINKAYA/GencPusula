import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../cekirdek/durum/uygulama_durumu.dart';
import '../../cekirdek/yardimcilar/dogrulayicilar.dart';
import '../../cekirdek/yardimcilar/mesaj.dart';
import '../../cekirdek/bilesenler/uygulama_butonu.dart';
import '../../cekirdek/bilesenler/kimlik_iskeleti.dart';
import '../../cekirdek/bilesenler/metin_alani.dart';

class KayitEkrani extends StatefulWidget {
  const KayitEkrani({super.key});

  @override
  State<KayitEkrani> createState() => _KayitEkraniState();
}

class _KayitEkraniState extends State<KayitEkrani> {
  final _formKey = GlobalKey<FormState>();
  final _email = TextEditingController();
  final _parola = TextEditingController();
  final _parolaTekrar = TextEditingController();
  bool _gizliParola = true;
  bool _yukleniyor = false;

  @override
  void dispose() {
    _email.dispose();
    _parola.dispose();
    _parolaTekrar.dispose();
    super.dispose();
  }

  Future<void> _kayitOl() async {
    if (_yukleniyor || !_formKey.currentState!.validate()) return;

    setState(() => _yukleniyor = true);
    try {
      await uygulamaDurumu.kayitOl(_email.text.trim(), _parola.text);
    } catch (e) {
      if (mounted) {
        mesajGoster(context, hataMesaji(e, 'Kayıt yapılamadı. Tekrar dene.'));
      }
    } finally {
      if (mounted) setState(() => _yukleniyor = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return KimlikIskeleti(
      showBack: true,
      title: 'Aramıza katıl',
      subtitle: 'Sana uygun fırsatları tek yerden takip et.',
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
              textInputAction: TextInputAction.next,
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
            const SizedBox(height: 10),
            UygulamaMetinAlani(
              controller: _parolaTekrar,
              label: 'Parola tekrar',
              prefixIcon: Icons.lock_reset_outlined,
              obscureText: _gizliParola,
              textInputAction: TextInputAction.done,
              onFieldSubmitted: (_) => _kayitOl(),
              validator: (value) {
                if (value == null || value.isEmpty) {
                  return 'Parola tekrarı gerekli';
                }
                if (value != _parola.text) return 'Parolalar eşleşmiyor';
                return null;
              },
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
              label: 'Kayıt ol',
              icon: Icons.how_to_reg_outlined,
              isLoading: _yukleniyor,
              onPressed: _kayitOl,
            ),
            TextButton.icon(
              onPressed: () {
                if (context.canPop()) {
                  context.pop();
                } else {
                  context.go('/login');
                }
              },
              icon: const Icon(Icons.login_outlined, size: 16),
              label: const Text('Hesabın var mı? Giriş yap'),
            ),
          ],
        ),
      ),
    );
  }
}
