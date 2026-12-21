import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../durum/uygulama_durumu.dart';
import '../tema/renkler.dart';

class GezintiKaplamasi extends StatelessWidget {
  const GezintiKaplamasi({super.key, required this.navigationShell});

  final StatefulNavigationShell navigationShell;

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    final sekmeler = [
      (Icons.explore_outlined, Icons.explore, 'Fırsatlar'),
      (Icons.bookmark_border, Icons.bookmark, 'Kaydedilenler'),
      (Icons.person_outline, Icons.person, 'Profil'),
      if (uygulamaDurumu.yoneticiMi)
        (
          Icons.admin_panel_settings_outlined,
          Icons.admin_panel_settings,
          'Yönetim',
        ),
    ];
    final boyut = MediaQuery.sizeOf(context);
    final genis = boyut.width >= 700 && boyut.height >= 600;
    final index = navigationShell.currentIndex;

    void git(int i) => navigationShell.goBranch(i, initialLocation: i == index);

    return Scaffold(
      body: genis
          ? Row(
              children: [
                SafeArea(
                  right: false,
                  child: NavigationRail(
                    selectedIndex: index,
                    onDestinationSelected: git,
                    labelType: NavigationRailLabelType.all,
                    minWidth: 64,
                    backgroundColor: r.surface,
                    indicatorColor: r.surface2,
                    selectedIconTheme: IconThemeData(
                      color: r.heading,
                      size: 22,
                    ),
                    unselectedIconTheme: IconThemeData(
                      color: r.muted,
                      size: 22,
                    ),
                    selectedLabelTextStyle: TextStyle(
                      fontSize: 11,
                      fontWeight: FontWeight.w700,
                      color: r.heading,
                    ),
                    unselectedLabelTextStyle: TextStyle(
                      fontSize: 11,
                      fontWeight: FontWeight.w600,
                      color: r.muted,
                    ),
                    destinations: [
                      for (final s in sekmeler)
                        NavigationRailDestination(
                          icon: Icon(s.$1),
                          selectedIcon: Icon(s.$2),
                          label: Text(s.$3),
                        ),
                    ],
                  ),
                ),
                VerticalDivider(width: 1, color: r.border),
                Expanded(child: navigationShell),
              ],
            )
          : navigationShell,
      bottomNavigationBar: genis
          ? null
          : DecoratedBox(
              decoration: BoxDecoration(
                color: r.surface,
                border: Border(top: BorderSide(color: r.border)),
              ),
              child: NavigationBar(
                selectedIndex: index,
                onDestinationSelected: git,
                destinations: [
                  for (final s in sekmeler)
                    NavigationDestination(
                      icon: Icon(s.$1),
                      selectedIcon: Icon(s.$2),
                      label: s.$3,
                      tooltip: s.$3,
                    ),
                ],
              ),
            ),
    );
  }
}
