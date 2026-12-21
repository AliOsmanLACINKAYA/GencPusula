import 'dart:async';
import 'dart:convert';

import 'package:dio/dio.dart';
import 'package:flutter/foundation.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';

import '../../paylasilan/modeller/firsat_ozeti.dart';
import '../../paylasilan/modeller/kontrol_maddesi.dart';
import '../../paylasilan/modeller/kayitli_firsat.dart';
import '../../paylasilan/modeller/profil.dart';
import '../yapilandirma/api_yapilandirmasi.dart';

class ApiHatasi implements Exception {
  const ApiHatasi(this.mesaj, {this.kod});

  final String mesaj;

  final String? kod;

  @override
  String toString() => mesaj;
}

String hataMesaji(Object hata, String varsayilan) =>
    hata is ApiHatasi ? hata.mesaj : varsayilan;

class UygulamaDurumu extends ChangeNotifier {
  UygulamaDurumu({Dio? dio, FlutterSecureStorage? storage})
    : _storage = storage ?? const FlutterSecureStorage(),
      _dio =
          dio ??
          Dio(
            BaseOptions(
              baseUrl: ApiYapilandirmasi.apiBaseUrl,
              connectTimeout: const Duration(seconds: 10),
              receiveTimeout: const Duration(seconds: 10),
              contentType: Headers.jsonContentType,
            ),
          ) {
    _dio.interceptors.add(
      InterceptorsWrapper(
        onRequest: (options, handler) {
          if (_token != null) {
            options.headers['Authorization'] = 'Bearer $_token';
          }
          handler.next(options);
        },
        onError: (error, handler) {
          if (error.response?.statusCode == 401 && _token != null) {
            unawaited(cikisYap());
          }
          handler.next(error);
        },
      ),
    );
  }

  static const _tokenAnahtari = 'genc_pusula_jwt';

  final Dio _dio;
  final FlutterSecureStorage _storage;

  String? _token;
  String email = '';
  String? adSoyad;
  List<String> roller = const [];
  bool? profilVar;
  bool hazir = false;

  Profil? _profilOnbellek;
  Profil? get profilOnbellek => _profilOnbellek;

  List<String>? _bolumlerOnbellek;
  List<String>? _sehirlerOnbellek;
  List<String>? _siniflarOnbellek;
  ({List<String> bolumler, List<String> sehirler, List<String> siniflar})?
  get profilSecenekleriOnbellek =>
      _bolumlerOnbellek == null ||
          _sehirlerOnbellek == null ||
          _siniflarOnbellek == null
      ? null
      : (
          bolumler: _bolumlerOnbellek!,
          sehirler: _sehirlerOnbellek!,
          siniflar: _siniflarOnbellek!,
        );

  List<String>? _kategorilerOnbellek;

  final Map<int, FirsatOzeti> _firsatOnbellek = {};
  FirsatOzeti? firsatDetayOnbellek(int id) => _firsatOnbellek[id];

  List<KayitliFirsat> _kayitliFirsatlarOnbellek = const [];
  List<KayitliFirsat> get kayitliFirsatlarOnbellek => _kayitliFirsatlarOnbellek;
  bool kayitliFirsatlarYuklendi = false;

  bool get girisYapildi => _token != null;
  bool get yoneticiMi => roller.contains('Yonetici');

  Future<void> baslat() async {
    try {
      final token = await _storage.read(key: _tokenAnahtari);
      if (token != null) {
        if (_suresiGecerli(token)) {
          _token = token;
          _kimligiCoz(token);
        } else {
          await _storage.delete(key: _tokenAnahtari);
        }
      }
    } catch (_) {
      _token = null;
    } finally {
      hazir = true;
      notifyListeners();
    }
  }

  Future<void> girisYap(String email, String parola) async {
    await _oturumAc(
      await _post('/api/auth/login', {'email': email, 'parola': parola}),
    );
  }

  Future<void> kayitOl(String email, String parola) async {
    await _oturumAc(
      await _post('/api/auth/register', {'email': email, 'parola': parola}),
    );
  }

  Future<void> cikisYap() async {
    _token = null;
    email = '';
    adSoyad = null;
    profilVar = null;
    roller = const [];
    _profilOnbellek = null;
    _bolumlerOnbellek = null;
    _sehirlerOnbellek = null;
    _siniflarOnbellek = null;
    _firsatOnbellek.clear();
    _kategorilerOnbellek = null;
    _kayitliFirsatlarOnbellek = const [];
    kayitliFirsatlarYuklendi = false;
    _kayitliFirsatKayitIdleri.clear();
    notifyListeners();

    try {
      await _storage.delete(key: _tokenAnahtari);
    } catch (_) {}
  }

  Future<FirsatSayfasi> firsatlariAra({
    String? kategori,
    String? sehir,
    String? arama,
    int sayfa = 1,
    int sayfaBoyutu = 10,
  }) async {
    final parametreler = <String, dynamic>{
      'sayfa': sayfa,
      'sayfaBoyutu': sayfaBoyutu,
    };

    if (kategori != null && kategori.isNotEmpty) {
      parametreler['kategori'] = kategori;
    }
    if (sehir != null && sehir.trim().isNotEmpty) {
      parametreler['sehir'] = sehir.trim();
    }
    if (arama != null && arama.trim().isNotEmpty) {
      parametreler['arama'] = arama.trim();
    }

    final veri = await _get(
      '/api/firsatlar/ara',
      queryParameters: parametreler,
    );
    final sonuc = FirsatSayfasi.fromJson(veri as Map<String, dynamic>);
    for (final firsat in sonuc.kayitlar) {
      _firsatOnbellek[firsat.id] = firsat;
    }
    return sonuc;
  }

  Future<FirsatOzeti> firsatDetayGetir(int id) async {
    final veri = await _get('/api/firsatlar/$id');
    final firsat = FirsatOzeti.fromJson(veri as Map<String, dynamic>);
    _firsatOnbellek[id] = firsat;
    return firsat;
  }

  Future<List<FirsatOzeti>> firsatlariGetir() async {
    final veri = await _get('/api/firsatlar');
    if (veri is List) {
      return veri
          .map((e) => FirsatOzeti.fromJson(e as Map<String, dynamic>))
          .toList();
    }
    throw const ApiHatasi('Fırsatlar yüklenemedi.');
  }

  Future<List<String>> kategorileriGetir() async {
    final mevcut = _kategorilerOnbellek;
    if (mevcut != null) return mevcut;
    final veri = await _get('/api/kategoriler');
    if (veri is List) {
      final liste = veri.map((e) => e.toString()).toList();
      _kategorilerOnbellek = liste;
      return liste;
    }
    throw const ApiHatasi('Kategoriler yüklenemedi.');
  }

  Future<List<String>> sehirleriGetir() async {
    final veri = await _get('/api/firsatlar/sehirler');
    if (veri is List) return veri.map((e) => e.toString()).toList();
    throw const ApiHatasi('Bölgeler yüklenemedi.');
  }

  Future<List<KontrolMaddesi>> kontrolListesiGetir(int firsatId) async {
    final veri = await _get('/api/firsatlar/$firsatId/kontrol-listesi');
    if (veri is List) {
      return veri
          .map((e) => KontrolMaddesi.fromJson(e as Map<String, dynamic>))
          .toList();
    }
    throw const ApiHatasi('Kontrol listesi yüklenemedi.');
  }

  Future<KontrolMaddesi> kontrolMaddesiDegistir(
    int firsatId,
    int maddeId,
  ) async {
    final veri = await _patch(
      '/api/firsatlar/$firsatId/kontrol-listesi/$maddeId',
      const {},
    );
    return KontrolMaddesi.fromJson(veri);
  }

  Future<void> kontrolListesiSifirla(int firsatId) =>
      _delete('/api/firsatlar/$firsatId/kontrol-listesi');

  Future<FirsatOzeti> firsatEkle(Map<String, dynamic> govde) async {
    return FirsatOzeti.fromJson(await _post('/api/firsatlar', govde));
  }

  Future<FirsatOzeti> firsatGuncelle(int id, Map<String, dynamic> govde) async {
    return FirsatOzeti.fromJson(await _put('/api/firsatlar/$id', govde));
  }

  Future<void> firsatSil(int id) => _delete('/api/firsatlar/$id');

  Future<FirsatOzeti> firsatOnayla(int id, String onayDurumu) async {
    return FirsatOzeti.fromJson(
      await _patch('/api/firsatlar/$id/onay', {'onayDurumu': onayDurumu}),
    );
  }

  int _kayitliFirsatSurumu = 0;
  int get kayitliFirsatSurumu => _kayitliFirsatSurumu;

  final Map<int, int> _kayitliFirsatKayitIdleri = {};

  bool kayitliMi(int firsatId) =>
      _kayitliFirsatKayitIdleri.containsKey(firsatId);

  int? kayitliKayitId(int firsatId) => _kayitliFirsatKayitIdleri[firsatId];

  Future<Profil> profilGetir() async {
    final veri = await _get('/api/profil');
    if (veri is Map<String, dynamic>) {
      final profil = Profil.fromJson(veri);
      _profilGuncelle(profil);
      return profil;
    }
    throw const ApiHatasi('Sunucudan beklenmeyen bir yanıt geldi.');
  }

  Future<
    ({List<String> bolumler, List<String> sehirler, List<String> siniflar})
  >
  profilSecenekleriGetir() async {
    final mevcut = profilSecenekleriOnbellek;
    if (mevcut != null) return mevcut;
    final veri = await _get('/api/profil/secenekler');
    if (veri is Map<String, dynamic>) {
      List<String> liste(dynamic deger) =>
          deger is List ? deger.map((e) => e.toString()).toList() : <String>[];
      final bolumler = liste(veri['bolumler']);
      final sehirler = liste(veri['sehirler']);
      final siniflar = liste(veri['siniflar']);
      _bolumlerOnbellek = bolumler;
      _sehirlerOnbellek = sehirler;
      _siniflarOnbellek = siniflar;
      return (bolumler: bolumler, sehirler: sehirler, siniflar: siniflar);
    }
    return (bolumler: <String>[], sehirler: <String>[], siniflar: <String>[]);
  }

  Future<Profil> profilKaydet(Profil profil) async {
    final veri = await _put('/api/profil', profil.toJson());
    final kaydedilen = Profil.fromJson(veri);
    _profilGuncelle(kaydedilen);
    return kaydedilen;
  }

  Future<Profil> profilFotografiYukle(String dosyaYolu) async {
    final formData = FormData.fromMap({
      'dosya': await MultipartFile.fromFile(dosyaYolu),
    });
    final veri = await _govde(
      () => _dio.post('/api/profil/fotografi', data: formData),
    );
    final profil = Profil.fromJson(veri);
    _profilGuncelle(profil);
    return profil;
  }

  Future<void> profilTazele() async {
    try {
      await profilGetir();
    } catch (_) {}
  }

  void _profilGuncelle(Profil profil) {
    profilVar = profil.profilVar;
    _profilOnbellek = profil;
    final ad = profil.adSoyad.trim();
    final yeniAdSoyad = ad.isEmpty ? null : ad;
    if (yeniAdSoyad == adSoyad) return;
    adSoyad = yeniAdSoyad;
    notifyListeners();
  }

  Future<List<KayitliFirsat>> kayitliFirsatlariGetir() async {
    final veri = await _get('/api/kayitli-firsatlar');
    if (veri is List) {
      final kayitlar = veri
          .map((e) => KayitliFirsat.fromJson(e as Map<String, dynamic>))
          .toList();
      _kayitliFirsatlarOnbellek = kayitlar;
      kayitliFirsatlarYuklendi = true;
      _kayitliFirsatKayitIdleri
        ..clear()
        ..addEntries(kayitlar.map((k) => MapEntry(k.firsatId, k.id)));
      notifyListeners();
      return kayitlar;
    }
    throw const ApiHatasi('Sunucudan beklenmeyen bir yanıt geldi.');
  }

  Future<void> kayitliFirsatlariTazele() async {
    try {
      await kayitliFirsatlariGetir();
    } catch (_) {
      return;
    }
  }

  Future<KayitliFirsat> firsatKaydet(int firsatId) async {
    final veri = await _post('/api/kayitli-firsatlar', {'firsatId': firsatId});
    final kayit = KayitliFirsat.fromJson(veri);
    _kayitliFirsatKayitIdleri[kayit.firsatId] = kayit.id;
    if (kayitliFirsatlarYuklendi) {
      _kayitliFirsatlarOnbellek = [
        ..._kayitliFirsatlarOnbellek.where((k) => k.id != kayit.id),
        kayit,
      ];
    }
    _kayitliFirsatlarDegisti();
    return kayit;
  }

  Future<void> firsatKaydiniKaldir(int kayitId) async {
    await _delete('/api/kayitli-firsatlar/$kayitId');
    _kayitliFirsatKayitIdleri.removeWhere((_, id) => id == kayitId);
    if (kayitliFirsatlarYuklendi) {
      _kayitliFirsatlarOnbellek = _kayitliFirsatlarOnbellek
          .where((k) => k.id != kayitId)
          .toList();
    }
    _kayitliFirsatlarDegisti();
  }

  Future<KayitliFirsat> kayitGuncelle(
    KayitliFirsat kayit, {
    String? basvuruDurumu,
    String? kisiselNotlar,
  }) async {
    final veri = await _patch('/api/kayitli-firsatlar/${kayit.id}', {
      'basvuruDurumu': basvuruDurumu ?? kayit.basvuruDurumu,
      'kisiselNotlar': kisiselNotlar ?? kayit.kisiselNotlar,
    });
    final guncel = KayitliFirsat.fromJson(veri);
    _kayitliFirsatKayitIdleri[guncel.firsatId] = guncel.id;
    if (kayitliFirsatlarYuklendi) {
      _kayitliFirsatlarOnbellek = [
        for (final k in _kayitliFirsatlarOnbellek)
          if (k.id == guncel.id) guncel else k,
      ];
    }
    _kayitliFirsatlarDegisti();
    return guncel;
  }

  void _kayitliFirsatlarDegisti() {
    _kayitliFirsatSurumu++;
    notifyListeners();
  }

  Future<void> _oturumAc(Map<String, dynamic> cevap) async {
    final token = cevap['token']?.toString() ?? '';
    if (token.isEmpty) {
      throw const ApiHatasi('Giriş yanıtında token bulunamadı.');
    }

    await _storage.write(key: _tokenAnahtari, value: token);

    _token = token;
    email = cevap['email']?.toString() ?? '';
    adSoyad = null;
    roller = (cevap['roller'] as List? ?? const [])
        .map((e) => e.toString())
        .toList();
    notifyListeners();
  }

  Future<Map<String, dynamic>> _post(String yol, Map<String, dynamic> govde) =>
      _govde(() => _dio.post(yol, data: govde));

  Future<Map<String, dynamic>> _put(String yol, Map<String, dynamic> govde) =>
      _govde(() => _dio.put(yol, data: govde));

  Future<Map<String, dynamic>> _patch(String yol, Map<String, dynamic> govde) =>
      _govde(() => _dio.patch(yol, data: govde));

  Future<Map<String, dynamic>> _govde(Future<dynamic> Function() istek) async {
    final veri = await _istek(istek);
    if (veri is Map<String, dynamic>) return veri;
    throw const ApiHatasi('Sunucudan beklenmeyen bir yanıt geldi.');
  }

  Future<void> _delete(String yol) async {
    await _istek(() => _dio.delete(yol));
  }

  Future<dynamic> _get(String yol, {Map<String, dynamic>? queryParameters}) {
    return _istek(() => _dio.get(yol, queryParameters: queryParameters));
  }

  Future<dynamic> _istek(Future<dynamic> Function() istek) async {
    try {
      final cevap = await istek();
      return cevap.data;
    } on DioException catch (e) {
      throw _hata(e);
    } catch (_) {
      throw const ApiHatasi('Sunucudan beklenmeyen bir yanıt geldi.');
    }
  }

  ApiHatasi _hata(DioException e) {
    String? mesaj;
    String? kod;

    final veri = e.response?.data;
    if (veri is Map) {
      final k = veri['kod'];
      if (k is String && k.isNotEmpty) kod = k;

      final m = veri['mesaj'];
      if (m is String && m.isNotEmpty) mesaj = m;

      final hatalar = veri['errors'];
      if (mesaj == null && hatalar is Map && hatalar.isNotEmpty) {
        final ilk = hatalar.values.first;
        if (ilk is List && ilk.isNotEmpty) mesaj = ilk.first.toString();
      }
    }

    mesaj ??= e.response?.statusCode == 403
        ? 'Bu işlem için yetkiniz yok.'
        : e.type == DioExceptionType.connectionError
        ? 'Sunucuya bağlanılamadı. API açık mı?'
        : e.type == DioExceptionType.connectionTimeout ||
              e.type == DioExceptionType.receiveTimeout
        ? 'Sunucu yanıt vermedi. Tekrar dene.'
        : 'Bir hata oluştu. Tekrar dene.';

    return ApiHatasi(mesaj, kod: kod);
  }

  Map<String, dynamic>? _payload(String token) {
    try {
      final parcalar = token.split('.');
      if (parcalar.length != 3) return null;
      return jsonDecode(
        utf8.decode(base64Url.decode(base64Url.normalize(parcalar[1]))),
      ) as Map<String, dynamic>;
    } catch (_) {
      return null;
    }
  }

  bool _suresiGecerli(String token) {
    final exp = _payload(token)?['exp'];
    return exp is num &&
        DateTime.now().millisecondsSinceEpoch < exp.toInt() * 1000;
  }

  void _kimligiCoz(String token) {
    final veri = _payload(token);
    if (veri == null) return;

    email = veri['email']?.toString() ?? '';
    final rol = veri['role'];
    roller = rol is List
        ? rol.map((e) => e.toString()).toList()
        : rol is String
        ? [rol]
        : const [];
  }
}

UygulamaDurumu uygulamaDurumu = UygulamaDurumu();
