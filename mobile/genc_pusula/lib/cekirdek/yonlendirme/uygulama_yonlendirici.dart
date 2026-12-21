import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../../ozellikler/firsatlar/firsat_detay_ekrani.dart';
import '../../ozellikler/firsatlar/firsatlar_ekrani.dart';
import '../../ozellikler/gizlilik/gizlilik_ekrani.dart';
import '../../ozellikler/kaydedilenler/kaydedilenler_ekrani.dart';
import '../../ozellikler/kimlik/acilis_ekrani.dart';
import '../../ozellikler/kimlik/giris_ekrani.dart';
import '../../ozellikler/kimlik/kayit_ekrani.dart';
import '../../ozellikler/profil/profil_ekrani.dart';
import '../../ozellikler/yonetim/firsat_form_ekrani.dart';
import '../../ozellikler/yonetim/yonetim_ekrani.dart';
import '../../paylasilan/modeller/firsat_ozeti.dart';
import '../bilesenler/gezinti_kaplamasi.dart';
import '../durum/uygulama_durumu.dart';

Page<void> _gecisliSayfa(GoRouterState state, Widget child) =>
    CustomTransitionPage<void>(
      key: state.pageKey,
      child: child,
      transitionDuration: const Duration(milliseconds: 150),
      reverseTransitionDuration: const Duration(milliseconds: 120),
      transitionsBuilder: (context, animation, secondaryAnimation, child) {
        final egri = CurvedAnimation(
          parent: animation,
          curve: Curves.easeOutCubic,
          reverseCurve: Curves.easeInCubic,
        );
        return FadeTransition(
          opacity: egri,
          child: SlideTransition(
            position: Tween<Offset>(
              begin: const Offset(0.03, 0),
              end: Offset.zero,
            ).animate(egri),
            child: child,
          ),
        );
      },
    );

Page<void> _sekmeSayfasi(GoRouterState state, Widget child) =>
    NoTransitionPage<void>(key: state.pageKey, child: child);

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
    GoRoute(
      path: '/splash',
      pageBuilder: (context, state) =>
          _gecisliSayfa(state, const AcilisEkrani()),
    ),
    GoRoute(
      path: '/login',
      pageBuilder: (context, state) =>
          _gecisliSayfa(state, const GirisEkrani()),
    ),
    GoRoute(
      path: '/register',
      pageBuilder: (context, state) =>
          _gecisliSayfa(state, const KayitEkrani()),
    ),
    GoRoute(
      path: '/gizlilik',
      pageBuilder: (context, state) =>
          _gecisliSayfa(state, const GizlilikEkrani()),
    ),
    GoRoute(
      path: '/firsat/:id',
      pageBuilder: (context, state) {
        final id = int.tryParse(state.pathParameters['id'] ?? '');
        return _gecisliSayfa(state, FirsatDetayEkrani(id: id ?? 0));
      },
    ),
    GoRoute(
      path: '/admin/firsat',
      redirect: (context, state) => durum.yoneticiMi ? null : '/home',
      pageBuilder: (context, state) {
        final id = int.tryParse(state.uri.queryParameters['duzenle'] ?? '');
        final firsat = state.extra is FirsatOzeti
            ? state.extra as FirsatOzeti
            : null;
        return _gecisliSayfa(
          state,
          FirsatFormEkrani(duzenleId: id, firsat: firsat),
        );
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
              pageBuilder: (context, state) =>
                  _sekmeSayfasi(state, const FirsatlarEkrani()),
            ),
          ],
        ),
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/saved',
              pageBuilder: (context, state) =>
                  _sekmeSayfasi(state, const KaydedilenlerEkrani()),
            ),
          ],
        ),
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/profile',
              pageBuilder: (context, state) =>
                  _sekmeSayfasi(state, const ProfilEkrani()),
            ),
          ],
        ),
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/admin',
              redirect: (context, state) => durum.yoneticiMi ? null : '/home',
              pageBuilder: (context, state) =>
                  _sekmeSayfasi(state, const YonetimEkrani()),
            ),
          ],
        ),
      ],
    ),
  ],
);

final uygulamaYonlendirici = uygulamaYonlendiriciOlustur(uygulamaDurumu);
