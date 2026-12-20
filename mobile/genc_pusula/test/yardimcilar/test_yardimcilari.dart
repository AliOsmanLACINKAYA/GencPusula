import 'dart:convert';
import 'dart:typed_data';

import 'package:dio/dio.dart';
import 'package:genc_pusula/cekirdek/durum/uygulama_durumu.dart';

class SahteApi implements HttpClientAdapter {
  SahteApi(this.yanitla);

  final Future<ResponseBody> Function(RequestOptions) yanitla;
  final List<RequestOptions> istekler = [];

  @override
  Future<ResponseBody> fetch(
    RequestOptions options,
    Stream<Uint8List>? requestStream,
    Future<void>? cancelFuture,
  ) {
    istekler.add(options);
    return yanitla(options);
  }

  @override
  void close({bool force = false}) {}
}

ResponseBody jsonYanit(Object? govde, int durum) => ResponseBody.fromString(
  govde == null ? '' : jsonEncode(govde),
  durum,
  headers: {
    Headers.contentTypeHeader: [Headers.jsonContentType],
  },
);

UygulamaDurumu testUygulamaDurumu(SahteApi api) {
  final dio = Dio(BaseOptions(baseUrl: 'http://test'));
  dio.httpClientAdapter = api;
  return UygulamaDurumu(dio: dio);
}

Map<String, dynamic> firsatJson({
  int id = 1,
  String baslik = 'Burs',
  String sehir = 'Ankara',
}) => {
  'id': id,
  'baslik': baslik,
  'aciklama': 'Örnek açıklama',
  'firsatTuru': 'Burs',
  'sehir': sehir,
  'sonBasvuruTarihi': '2026-12-15T00:00:00',
  'kaynakBaglantisi': 'https://ornek.com',
};

Map<String, dynamic> sayfaYaniti(List<Map<String, dynamic>> kayitlar) => {
  'toplamKayit': kayitlar.length,
  'sayfa': 1,
  'toplamSayfa': 1,
  'kayitlar': kayitlar,
};

String testToken({List<String> roller = const ['Kullanici']}) {
  final yuk = base64Url
      .encode(
        utf8.encode(
          jsonEncode({
            'email': 'ayse@uni.edu.tr',
            'role': roller,
            'exp':
                DateTime.now()
                    .add(const Duration(hours: 1))
                    .millisecondsSinceEpoch ~/
                1000,
          }),
        ),
      )
      .replaceAll('=', '');
  return 'e30.$yuk.imza';
}
