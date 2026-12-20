import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';

import '../durum/uygulama_durumu.dart';

class GezintiKaplamasi extends StatelessWidget {
  const GezintiKaplamasi({super.key, required this.navigationShell});

  final StatefulNavigationShell navigationShell;

  @override
  Widget build(BuildContext context) {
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
                const VerticalDivider(width: 1),
                Expanded(child: navigationShell),
              ],
            )
          : navigationShell,
      bottomNavigationBar: genis
          ? null
          : NavigationBar(
              labelBehavior: NavigationDestinationLabelBehavior.alwaysHide,
              selectedIndex: index,
              onDestinationSelected: git,
              destinations: [
                for (final s in sekmeler)
                  NavigationDestination(
                    icon: Icon(s.$1),
                    selectedIcon: Icon(s.$2),
                    label: s.$3,
                  ),
              ],
            ),
    );
  }
}
