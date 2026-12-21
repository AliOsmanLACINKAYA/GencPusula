import 'package:flutter/material.dart';

import '../../cekirdek/bilesenler/duyarli_govde.dart';
import '../../cekirdek/bilesenler/yukari_cik_butonu.dart';
import '../../cekirdek/tema/renkler.dart';

class GizlilikEkrani extends StatefulWidget {
  const GizlilikEkrani({super.key});

  @override
  State<GizlilikEkrani> createState() => _GizlilikEkraniState();
}

class _GizlilikEkraniState extends State<GizlilikEkrani> {
  final _kaydirma = ScrollController();

  @override
  void dispose() {
    _kaydirma.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final r = context.renk;
    final textTheme = Theme.of(context).textTheme;
    final bolumler = [
      (
        Icons.info_outline_rounded,
        'Kısa Özet',
        [
          'Genç Pusula’daki verileriniz reklam amacıyla kullanılmaz ve üçüncü taraflarla paylaşılmaz.',
          'Bilgileriniz yalnızca hesabınızı yönetmek, size uygun fırsatları göstermek ve başvuru sürecinizi takip etmenizi sağlamak için işlenir.',
        ],
      ),
      (
        Icons.person_outline_rounded,
        'Toplanan Bilgiler',
        [
          'Hesap bilgileri: e-posta adresi, parola özeti ve oturum belirteçleri.',
          'Profil bilgileri: ad, soyad, bölüm, sınıf, not ortalaması, yabancı dil, şehir, ilgi alanları, tercih edilen türler ve isteğe bağlı profil fotoğrafı.',
          'Fırsat verileri: kaydettiğiniz ilanlar, başvuru durumunuz, kişisel notlarınız ve kontrol listesi ilerlemeniz.',
        ],
      ),
      (
        Icons.track_changes_rounded,
        'Kullanım Amacı',
        [
          'İlan şartlarıyla profilinizi karşılaştırarak uygunluk durumunuzu hesaplamak.',
          'Kaydettiğiniz fırsatları, başvuru durumunuzu ve kontrol listenizi kişiselleştirmek.',
          'Hesabınızın güvenliğini sağlamak ve oturumunuzu yönetmek.',
        ],
      ),
      (
        Icons.lock_outline_rounded,
        'Veri Güvenliği ve Haklarınız',
        [
          'Web oturumları ASP.NET Core Identity çerezi, mobil oturumlar JWT ile korunur.',
          'Parolalar düz metin olarak saklanmaz; güvenli biçimde karma hâle getirilir.',
          'Profil bilgilerinizi güncelleyebilir, kayıtlı fırsatları kaldırabilir ve kontrol listesi işaretlerinizi sıfırlayabilirsiniz.',
          'Uygunluk sonuçları bilgilendirme amaçlıdır; nihai değerlendirme ilgili kurumun başvuru sürecinde yapılır.',
        ],
      ),
      (
        Icons.open_in_new_rounded,
        'Dış Kaynak Bağlantıları',
        [
          'Fırsat ilanlarındaki kaynak bağlantıları, ilanın alındığı kurumun sayfasına yönlendirir.',
          'Başvuru işlemleri ilgili kaynağın kendi sitesi üzerinden yürütülür; dış sitelerin gizlilik politikaları Genç Pusula’dan bağımsızdır.',
        ],
      ),
    ];

    return Scaffold(
      appBar: AppBar(
        title: const Row(
          children: [
            Icon(Icons.shield_outlined, size: 20),
            SizedBox(width: 7),
            Text('Gizlilik Politikası'),
          ],
        ),
      ),
      body: DuyarliGovde(
        maxWidth: 720,
        child: ListView(
          controller: _kaydirma,
          padding: const EdgeInsets.fromLTRB(14, 8, 14, 76),
          children: [
            Text(
              'Genç Pusula üzerinde paylaştığınız verilerin nasıl işlendiğine ve korunduğuna dair özet bilgiler.',
              style: textTheme.bodyMedium?.copyWith(color: r.muted),
            ),
            const SizedBox(height: 12),
            for (final (ikon, baslik, maddeler) in bolumler) ...[
              Card(
                child: Padding(
                  padding: const EdgeInsets.all(12),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Row(
                        children: [
                          Container(
                            width: 28,
                            height: 28,
                            decoration: BoxDecoration(
                              color: r.surface2,
                              borderRadius: BorderRadius.circular(9),
                            ),
                            child: Icon(ikon, size: 16, color: r.heading),
                          ),
                          const SizedBox(width: 8),
                          Expanded(
                            child: Text(
                              baslik,
                              style: textTheme.titleSmall?.copyWith(
                                fontSize: 13.5,
                              ),
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 7),
                      for (final madde in maddeler)
                        Padding(
                          padding: const EdgeInsets.only(bottom: 4),
                          child: Row(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Padding(
                                padding: const EdgeInsets.only(top: 6),
                                child: Container(
                                  width: 4,
                                  height: 4,
                                  decoration: BoxDecoration(
                                    color: r.muted,
                                    shape: BoxShape.circle,
                                  ),
                                ),
                              ),
                              const SizedBox(width: 7),
                              Expanded(
                                child: Text(
                                  madde,
                                  style: textTheme.bodySmall?.copyWith(
                                    fontSize: 12.5,
                                    height: 1.5,
                                    color: r.muted,
                                  ),
                                ),
                              ),
                            ],
                          ),
                        ),
                    ],
                  ),
                ),
              ),
              const SizedBox(height: 8),
            ],
          ],
        ),
      ),
      floatingActionButton: YukariCikButonu(controller: _kaydirma),
    );
  }
}
