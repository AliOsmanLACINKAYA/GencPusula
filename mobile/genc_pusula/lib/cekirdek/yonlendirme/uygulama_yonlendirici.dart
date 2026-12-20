import 'package:go_router/go_router.dart';

import '../../ozellikler/yonetim/yonetim_ekrani.dart';
import '../../ozellikler/kimlik/giris_ekrani.dart';
import '../../ozellikler/kimlik/kayit_ekrani.dart';
import '../../ozellikler/kimlik/acilis_ekrani.dart';
import '../../ozellikler/firsatlar/firsat_detay_ekrani.dart';
import '../../ozellikler/firsatlar/firsatlar_ekrani.dart';
import '../../ozellikler/profil/profil_ekrani.dart';
import '../../ozellikler/kaydedilenler/kaydedilenler_ekrani.dart';
import '../durum/uygulama_durumu.dart';
import '../bilesenler/gezinti_kaplamasi.dart';

GoRouter uygulamaYonlendiriciOlustur(UygulamaDurumu durum) => GoRouter(
  initialLocation: '/splash',
  refreshListenable: durum,
  redirect: (context, routeState) {
    final yol = routeState.matchedLocation;

    if (!durum.hazir) return yol == '/splash' ? null : '/splash';
    if (!durum.girisYapildi) {
      return (yol == '/login' || yol == '/register') ? null : '/login';
    }
    if (yol == '/splash' || yol == '/login' || yol == '/register') {
      return '/home';
    }
    return null;
  },
  routes: [
    GoRoute(path: '/splash', builder: (context, state) => const AcilisEkrani()),
    GoRoute(path: '/login', builder: (context, state) => const GirisEkrani()),
    GoRoute(
      path: '/register',
      builder: (context, state) => const KayitEkrani(),
    ),
    GoRoute(
      path: '/firsat/:id',
      builder: (context, state) {
        final id = int.tryParse(state.pathParameters['id'] ?? '');
        return FirsatDetayEkrani(id: id ?? 0);
      },
    ),
    StatefulShellRoute.indexedStack(
      builder: (context, state, shell) =>
          GezintiKaplamasi(navigationShell: shell),
      branches: [
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/home',
              builder: (context, state) => const FirsatlarEkrani(),
            ),
          ],
        ),
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/saved',
              builder: (context, state) => const KaydedilenlerEkrani(),
            ),
          ],
        ),
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/profile',
              builder: (context, state) => const ProfilEkrani(),
            ),
          ],
        ),
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/admin',
              redirect: (context, state) => durum.yoneticiMi ? null : '/home',
              builder: (context, state) => const YonetimEkrani(),
            ),
          ],
        ),
      ],
    ),
  ],
);

final uygulamaYonlendirici = uygulamaYonlendiriciOlustur(uygulamaDurumu);
