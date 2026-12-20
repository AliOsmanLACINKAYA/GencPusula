import 'package:go_router/go_router.dart';

import '../../features/admin/admin_screen.dart';
import '../../features/auth/login_screen.dart';
import '../../features/auth/register_screen.dart';
import '../../features/auth/splash_screen.dart';
import '../../features/detail/firsat_detay_screen.dart';
import '../../features/home/home_screen.dart';
import '../../features/profile/profile_screen.dart';
import '../../features/saved/saved_screen.dart';
import '../app_state.dart';
import '../widgets/navigation_shell.dart';

GoRouter createAppRouter(AppState durum) => GoRouter(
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
    GoRoute(path: '/splash', builder: (context, state) => const SplashScreen()),
    GoRoute(path: '/login', builder: (context, state) => const LoginScreen()),
    GoRoute(
      path: '/register',
      builder: (context, state) => const RegisterScreen(),
    ),
    GoRoute(
      path: '/firsat/:id',
      builder: (context, state) {
        final id = int.tryParse(state.pathParameters['id'] ?? '');
        return FirsatDetayScreen(id: id ?? 0);
      },
    ),
    StatefulShellRoute.indexedStack(
      builder: (context, state, shell) =>
          NavigationShell(navigationShell: shell),
      branches: [
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/home',
              builder: (context, state) => const HomeScreen(),
            ),
          ],
        ),
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/saved',
              builder: (context, state) => const SavedScreen(),
            ),
          ],
        ),
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/profile',
              builder: (context, state) => const ProfileScreen(),
            ),
          ],
        ),
        StatefulShellBranch(
          routes: [
            GoRoute(
              path: '/admin',
              redirect: (context, state) => durum.yoneticiMi ? null : '/home',
              builder: (context, state) => const AdminScreen(),
            ),
          ],
        ),
      ],
    ),
  ],
);

final appRouter = createAppRouter(appState);
