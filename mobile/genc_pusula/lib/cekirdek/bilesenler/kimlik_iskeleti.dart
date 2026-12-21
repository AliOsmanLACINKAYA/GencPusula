import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../tema/renkler.dart';
import 'kategori_ikonu.dart';
import 'uygulama_logosu.dart';

class KimlikIskeleti extends StatelessWidget {
  const KimlikIskeleti({
    super.key,
    required this.title,
    required this.subtitle,
    required this.child,
    this.showBack = false,
  });

  final String title;
  final String subtitle;
  final Widget child;
  final bool showBack;

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;

    return Scaffold(
      body: SafeArea(
        child: Stack(
          children: [
            Positioned(
              top: -80,
              right: -70,
              child: Container(
                width: 220,
                height: 220,
                decoration: BoxDecoration(
                  color: r.primary.withValues(alpha: 0.05),
                  shape: BoxShape.circle,
                ),
              ),
            ),
            Positioned(
              bottom: -90,
              left: -60,
              child: Container(
                width: 200,
                height: 200,
                decoration: BoxDecoration(
                  color: Renkler.accent.withValues(alpha: 0.10),
                  shape: BoxShape.circle,
                ),
              ),
            ),
            if (showBack)
              Positioned(
                top: 4,
                left: 4,
                child: IconButton(
                  onPressed: () {
                    if (context.canPop()) {
                      context.pop();
                    } else {
                      context.go('/login');
                    }
                  },
                  icon: const Icon(Icons.arrow_back),
                ),
              ),
            Center(
              child: SingleChildScrollView(
                padding: const EdgeInsets.fromLTRB(16, 32, 16, 18),
                child: ConstrainedBox(
                  constraints: const BoxConstraints(maxWidth: 410),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.stretch,
                    children: [
                      const UygulamaLogosu(),
                      const SizedBox(height: 16),
                      Card(
                        elevation: 0,
                        shape: RoundedRectangleBorder(
                          borderRadius: BorderRadius.circular(22),
                          side: BorderSide(color: r.border),
                        ),
                        child: Padding(
                          padding: const EdgeInsets.all(18),
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.stretch,
                            children: [
                              Text(title, style: textTheme.headlineSmall),
                              const SizedBox(height: 4),
                              Text(
                                subtitle,
                                style: textTheme.bodyMedium?.copyWith(
                                  color: r.muted,
                                ),
                              ),
                              const SizedBox(height: 12),
                              Row(
                                mainAxisAlignment: MainAxisAlignment.center,
                                children: [
                                  for (final kategori in const [
                                    'Burs',
                                    'Staj',
                                    'Etkinlik',
                                    'Yarisma',
                                  ]) ...[
                                    KategoriIkonu(
                                      kategori: kategori,
                                      boyut: 30,
                                    ),
                                    if (kategori != 'Yarisma')
                                      const SizedBox(width: 8),
                                  ],
                                ],
                              ),
                              const SizedBox(height: 14),
                              child,
                            ],
                          ),
                        ),
                      ),
                      const SizedBox(height: 14),
                      Text(
                        'Genç Pusula • Fırsatları kaçırma',
                        textAlign: TextAlign.center,
                        style: textTheme.bodySmall?.copyWith(color: r.muted),
                      ),
                    ],
                  ),
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
