using GencPusula.Web.Services.Kaynaklar;

namespace GencPusula.Web.Tests;

public class KaynakAdaptorlariDetayTestleri
{
    [Fact]
    public void ElemanDetay_JobPostingden_FirsatUretir()
    {
        const string html = """
            <script type="application/ld+json">{"@context":"https://schema.org","@type":"JobPosting",
            "title":"Yeni Mezun Staj Programı","validThrough":"2099-12-27","employmentType":"Staj",
            "jobLocation":{"@type":"Place","address":[{"@type":"PostalAddress","addressLocality":"İstanbul","addressRegion":"İstanbul"}]},
            "description":"<p>Operasyon <b>stajyeri</b> aranıyor &amp; detaylar &lt;br /&gt; ikinci satir</p>"}</script>
            """;

        var f = JsonLdAdaptor.DetaydanAyristir(html, "https://www.eleman.net/is-ilani/yeni-mezun-staj-programi-i4816061",
            ["JobPosting"], "Staj");

        Assert.NotNull(f);
        Assert.Equal("Yeni Mezun Staj Programı", f.Baslik);
        Assert.Equal("Staj", f.FirsatTuru);
        Assert.Equal("İstanbul", f.Sehir);
        Assert.Equal(new DateTime(2099, 12, 27), f.SonBasvuruTarihi);
        Assert.DoesNotContain('<', f.Aciklama);
    }

    [Fact]
    public void YenibirisDetay_EgitimSeviyesini_SinifaCikarir()
    {
        const string html = """
            <script type="application/ld+json">{"@type":"JobPosting","title":"Stajyer - Dönemsel",
            "validThrough":"2099-12-29","educationRequirements":"Lisans öğrencisi",
            "jobLocation":{"@type":"Place","address":{"@type":"PostalAddress","addressLocality":"İzmir"}},
            "description":"Dönemsel staj açıklaması"}</script>
            """;

        var f = JsonLdAdaptor.DetaydanAyristir(html, "https://www.yenibiris.com/is-ilani/stajyer-donemsel/1223073",
            ["JobPosting"], "Staj");

        Assert.NotNull(f);
        Assert.Equal("İzmir", f.Sehir);
        Assert.Equal("Lisans", f.GerekliSinif);
    }

    [Fact]
    public void JsonLd_EgitimSeviyesiOnlisansDoner()
    {
        const string html = """
            <script type="application/ld+json">{"@type":"JobPosting","title":"Stajyer",
            "validThrough":"2099-12-29","educationRequirements":"Önlisans öğrencisi",
            "description":"Staj açıklaması"}</script>
            """;

        var f = JsonLdAdaptor.DetaydanAyristir(html, "https://ornek.com/ilan/1",
            ["JobPosting"], "Staj");

        Assert.Equal("Önlisans", f?.GerekliSinif);
    }

    [Fact]
    public void Devpost_GecmisBitisliyi_A_tlar_GelecekBitisliyi_A_lir()
    {
        const string json = """
            {"hackathons":[
              {"title":"Codegeist 2026","url":"https://codegeist2026.devpost.com/",
               "submission_period_dates":"Oct 27 - Dec 22, 2099",
               "displayed_location":{"location":"Online"},"organization_name":"Atlassian","themes":["AI"]},
              {"title":"Gecmis Yarisma","url":"https://eski.devpost.com/",
               "submission_period_dates":"Jan 01 - Jan 31, 2020","displayed_location":{"location":"Online"}}
            ]}
            """;

        var liste = DevpostAdaptor.MetindenAyristir(json);

        Assert.Single(liste);
        Assert.Equal(new DateTime(2099, 12, 22), liste[0].SonBasvuruTarihi);
        Assert.Equal("Online", liste[0].Sehir);
        Assert.Equal("Yarisma", liste[0].FirsatTuru);
    }

    [Fact]
    public void DevletTiyatrolari_EnYakinGelecekGosterimiSecer()
    {
        const string html = """
            <script type="application/ld+json">[{"@type":"TheaterEvent","name":"KONTRABAS",
            "startDate":"2020-01-01T18:30:00+03:00","description":"<p>Tek kişilik oyun</p>",
            "location":{"@type":"PerformingArtsTheater","address":{"@type":"PostalAddress","addressLocality":"Ankara"}}},
            {"@type":"TheaterEvent","name":"KONTRABAS","startDate":"2099-01-15T18:30:00+03:00",
            "description":"<p>Tek kişilik oyun</p>",
            "location":{"@type":"PerformingArtsTheater","address":{"@type":"PostalAddress","addressLocality":"Ankara"}}}]</script>
            """;

        var f = JsonLdAdaptor.DetaydanAyristir(html, "https://devtiyatro.gov.tr/oyunlar/kontrabas",
            ["TheaterEvent", "Event"], "Etkinlik");

        Assert.NotNull(f);
        Assert.Equal(new DateTime(2099, 1, 15), f.SonBasvuruTarihi);
        Assert.Equal("Ankara", f.Sehir);
        Assert.Equal("Etkinlik", f.FirsatTuru);
    }

    [Fact]
    public void EtkinlikIo_GecmisBaslangicliyi_Elenir()
    {
        const string gecmis = """
            <script type="application/ld+json">{"@type":"Event","name":"Eski Sergi",
            "startDate":"2025-12-11T09:00:00+03:00","description":"Sergi açıklaması",
            "location":{"@type":"Place","address":{"@type":"PostalAddress","addressLocality":"İzmir"}}}</script>
            """;

        Assert.Null(JsonLdAdaptor.DetaydanAyristir(gecmis, "https://etkinlik.io/etkinlik/1/ornek",
            ["Event"], "Etkinlik"));
    }

    [Fact]
    public void Tev_BitisTarihiniMetindenCikarir()
    {
        Assert.Equal(new DateTime(2026, 10, 8),
            TevBursAdaptor.BitisTarihiParse("Başvuru Tarihi: 14 Eylül-8 Ekim 2026"));
        Assert.Equal(new DateTime(2027, 1, 31),
            TevBursAdaptor.BitisTarihiParse("1 Ocak - 31 Ocak 2027"));
        Assert.Equal(new DateTime(2026, 10, 8),
            TevBursAdaptor.BitisTarihiParse("Başvuru Tarihi: 8 Ekim 2026"));
        Assert.Null(TevBursAdaptor.BitisTarihiParse("tarih bilgisi yok"));
    }

    [Fact]
    public void TevSinif_MetindekiSiniflariCikarir()
    {
        Assert.Equal("Hazırlık, 1. Sınıf, 2. Sınıf",
            TevBursAdaptor.SinifCikar("TEV Üstün Başarı Bursu",
                "hazırlık, 1. sınıf veya 2. sınıf öğrencilerinin başvurularına açıktır"));
        Assert.Equal("Lisans", TevBursAdaptor.SinifCikar("TEV Üniversite Eğitim Bursu", "metin"));
        Assert.Null(TevBursAdaptor.SinifCikar("Yüksek Lisans ve Doktora Bursu", "metin"));
    }

    [Fact]
    public void TevDetay_GelecekTarihliDuyuruda_FirsatUretir()
    {
        const string html = """
            <html><head><title>TEV - Üniversite Eğitim Bursu Başvuruları Açıldı</title></head>
            <body><p>Başvuru Tarihi: 10 Aralık-31 Aralık 2099</p></body></html>
            """;

        var f = TevBursAdaptor.DetaydanAyristir(html, "https://www.tev.org.tr/duyuru/tr/99/ornek");

        Assert.NotNull(f);
        Assert.Equal("Üniversite Eğitim Bursu Başvuruları Açıldı", f.Baslik);
        Assert.Equal("Lisans", f.GerekliSinif);
        Assert.Equal(new DateTime(2099, 12, 31), f.SonBasvuruTarihi);
    }

    [Fact]
    public void YouthallFiltre_YalnizStajIlanlariniAlir()
    {
        const string internHtml = """
            <script type="application/ld+json">{"@type":"JobPosting","title":"Sefine Uzun Dönem Staj Programı",
            "employmentType":"INTERN","validThrough":"2099-01-01T23:59:59+03:00","description":"Staj açıklaması"}</script>
            """;
        const string tamZamanliHtml = """
            <script type="application/ld+json">{"@type":"JobPosting","title":"Muhasebe Uzmanı",
            "employmentType":"FULL_TIME","validThrough":"2099-01-01T23:59:59+03:00","description":"İlan açıklaması"}</script>
            """;
        var kabul = new[] { "JobPosting" };

        Assert.NotNull(JsonLdAdaptor.DetaydanAyristir(internHtml, "https://www.youthall.com/tr/x/y_1/", kabul, "Staj",
            JsonLdAdaptor.StajKabulMu));
        Assert.Null(JsonLdAdaptor.DetaydanAyristir(tamZamanliHtml, "https://www.youthall.com/tr/x/y_2/", kabul, "Staj",
            JsonLdAdaptor.StajKabulMu));
    }

    [Fact]
    public void Devfolio_NextDatadan_HackathonCikarir()
    {
        const string html = """
            <script id="__NEXT_DATA__" type="application/json">{"props":{"pageProps":{"hackathons":[
            {"name":"HackNorth","slug":"hacknorth","starts_at":"2099-12-20T09:00:00Z","is_online":true,
             "settings":{"reg_ends_at":"2100-01-14T18:29:00Z"}},
            {"name":"Eski","slug":"eski","starts_at":"2020-01-01T09:00:00Z","is_online":false,
             "settings":{"reg_ends_at":"2020-01-31T18:29:00Z"}}
            ]}}}</script>
            """;

        var liste = DevfolioAdaptor.MetindenAyristir(html);

        Assert.Single(liste);
        Assert.Equal("https://hacknorth.devfolio.co", liste[0].KaynakBaglantisi);
        Assert.Equal(new DateTime(2100, 1, 14), liste[0].SonBasvuruTarihi);
        Assert.Equal("Online", liste[0].Sehir);
    }

    [Fact]
    public void KulturBaglantilari_WpJsondanCikar()
    {
        Assert.Equal(["https://kultur.istanbul/etkinlik/deniz-tekin/"],
            KulturIstanbulAdaptor.BaglantilariCikar(
                "[{\"link\":\"https:\\/\\/kultur.istanbul\\/etkinlik\\/deniz-tekin\\/\"}]"));
    }

    [Fact]
    public void JsonLd_GraphIcindekiEventiBulur()
    {
        const string html = """
            <script type="application/ld+json">{"@context":"https://schema.org","@graph":[
            {"@type":"WebSite","name":"Kultur Istanbul"},
            {"@type":"Event","name":"Deniz Tekin","startDate":"2099-12-12 20:00:00",
             "description":"<p>Konser</p>"}]}</script>
            """;

        var f = JsonLdAdaptor.DetaydanAyristir(html, "https://kultur.istanbul/etkinlik/deniz-tekin/",
            ["Event"], "Etkinlik");

        Assert.NotNull(f);
        Assert.Equal("Deniz Tekin", f.Baslik);
        Assert.Equal(new DateTime(2099, 12, 12), f.SonBasvuruTarihi);
    }

    [Fact]
    public void BursaDetay_BaslikVeTarihAraligiCikarir()
    {
        const string html = """
            <html><head><title>Arabesk Gecesi - Bursa Büyükşehir Belediyesi</title></head>
            <body><div>Arabesk Gecesi Konser 11.12.2099 - 15.12.2099 Tayyare Kültür Merkezi</div></body></html>
            """;

        var f = BursaBelediyeAdaptor.DetaydanAyristir(html, "https://www.bursa.bel.tr/etkinlik/arabesk-gecesi");

        Assert.Equal("Arabesk Gecesi", f?.Baslik);
        Assert.Equal(new DateTime(2099, 12, 11), f?.SonBasvuruTarihi);
        Assert.Equal("Bursa", f?.Sehir);
    }

    [Fact]
    public void Biletix_SitemapSlugundan_BaslikTarihSehirCikarir()
    {
        const string sitemap = """
            <url><loc>https://www.biletix.com/etkinlik/2AAB0/TURKIYE/tr/family-emaar-akvaryum-30-12-2099-istanbul</loc></url>
            <url><loc>https://www.biletix.com/etkinlik/0E007/TURKIYE/tr/other-thing-upsell-31-12-2099-istanbul</loc></url>
            """;

        var liste = BiletixAdaptor.MetindenAyristir(sitemap);

        Assert.Single(liste);
        Assert.Equal("Family Emaar Akvaryum", liste[0].Baslik);
        Assert.Equal("İstanbul", liste[0].Sehir);
        Assert.Equal(new DateTime(2099, 12, 30), liste[0].SonBasvuruTarihi);
    }

    [Fact]
    public void EtkinlikUni_Detaydan_BaslikVeIlkGelecekTarihiAlir()
    {
        const string html = """
            <html><head><title>Bilim Günleri Etkinliği | Marmara Üniversitesi</title></head>
            <body><div>Bilim Günleri 16.12.2099 tarihinde başlayacaktır. Detaylar için tıklayın.</div></body></html>
            """;

        var f = UniversiteEtkinlikAdaptor.DetaydanAyristir(html, "https://www.marmara.edu.tr/event/bilim-gunleri", "İstanbul");

        Assert.Equal("Bilim Günleri Etkinliği", f?.Baslik);
        Assert.Equal(new DateTime(2099, 12, 16), f?.SonBasvuruTarihi);
        Assert.Equal("İstanbul", f?.Sehir);
    }

    [Fact]
    public void Lever_YalnizInternIlanlariniAlir()
    {
        const string json = """
            [{"text":"Product Intern","hostedUrl":"https://jobs.lever.co/peakgames/abc",
              "createdAt":4097779200000,"categories":{"location":"Part-time"},
              "descriptionPlain":"Intern aciklamasi"},
             {"text":"International Accounting Professionals","hostedUrl":"https://jobs.lever.co/trendyol/xyz",
              "createdAt":4097779200000,"categories":{"location":"Istanbul / Maslak"},"descriptionPlain":"Muhasebe"}]
            """;

        var liste = LeverAdaptor.MetindenAyristir(json);

        Assert.Single(liste);
        Assert.Equal("Product Intern", liste[0].Baslik);
        Assert.Equal("Türkiye Geneli", liste[0].Sehir);
        Assert.Equal(new DateTime(2099, 12, 23), liste[0].SonBasvuruTarihi);
    }

    [Fact]
    public void Greenhouse_YalnizInternIlanlariniAlir()
    {
        const string json = """
            {"jobs":[
              {"title":"AI Engineer, Performance Marketing","absolute_url":"https://job-boards.greenhouse.io/dreamgames/jobs/1",
               "first_published":"2099-12-01T09:00:00-05:00","location":{"name":"Istanbul"},"content":"&lt;p&gt;Is aciklamasi&lt;/p&gt;"},
              {"title":"Stajyer Yazilim Gelistirici","absolute_url":"https://job-boards.greenhouse.io/dreamgames/jobs/2",
               "application_deadline":null,"first_published":"2099-12-01T09:00:00-05:00","location":{"name":"Istanbul"},
               "content":"&lt;p&gt;Staj aciklamasi&lt;/p&gt;"}
            ]}
            """;

        var liste = GreenhouseAdaptor.MetindenAyristir(json);

        Assert.Single(liste);
        Assert.Equal("Stajyer Yazilim Gelistirici", liste[0].Baslik);
        Assert.Equal("Istanbul", liste[0].Sehir);
        Assert.Equal(new DateTime(2100, 1, 15), liste[0].SonBasvuruTarihi);
        Assert.DoesNotContain("&lt;", liste[0].Aciklama);
    }

    [Fact]
    public void EtkinlikUni_BaslikDiviniKullanir()
    {
        const string html = """
            <html><head><title>Hacettepe Üniversitesi Etkinlikler</title></head>
            <body><div class="baslik">“Doğadan Bilime” İllüstrasyon Sergisi</div>
            <div class="icerik_alt">20.12.2099 <span>/</span> Sergi</div></body></html>
            """;

        var f = UniversiteEtkinlikAdaptor.DetaydanAyristir(html, "https://etkinlikler.hacettepe.edu.tr/tr/ornek-1", "Ankara");

        Assert.Equal("“Doğadan Bilime” İllüstrasyon Sergisi", f?.Baslik);
        Assert.Equal(new DateTime(2099, 12, 20), f?.SonBasvuruTarihi);
    }

    [Fact]
    public void BaglantiCikaricilar_CanliFormatiYakalar()
    {
        Assert.Equal(["https://www.eleman.net/is-ilani/staj-i123"],
            JsonLdAdaptor.Eleman.BaglantilariCikar("<a href=\"https://www.eleman.net/is-ilani/staj-i123\">x</a>"));
        Assert.Equal(["https://www.yenibiris.com/is-ilani/stajyer/1223073"],
            JsonLdAdaptor.Yenibiris.BaglantilariCikar("<a href=\"https://www.yenibiris.com/is-ilani/stajyer/1223073\">x</a>"));
        Assert.Equal(["https://devtiyatro.gov.tr/oyunlar/kontrabas"],
            JsonLdAdaptor.DevletTiyatrolari.BaglantilariCikar(
                "<loc>https://devtiyatro.gov.tr/oyunlar/kontrabas</loc>"));
        Assert.Contains("https://etkinlik.io/etkinlik/232808/emaar-skyview",
            JsonLdAdaptor.EtkinlikIo.BaglantilariCikar("https://etkinlik.io/etkinlik/232808/emaar-skyview"));
    }
}
