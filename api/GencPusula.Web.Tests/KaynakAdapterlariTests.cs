using GencPusula.Web.Services;
using GencPusula.Web.Services.Kaynaklar;

namespace GencPusula.Web.Tests;

public class KaynakAdapterlariTests
{
    private static string OrnekRss()
    {
        string Tarih(int gunOnce) =>
            DateTimeOffset.UtcNow.AddDays(-gunOnce).ToString("ddd, dd MMM yyyy HH:mm:ss +0000",
                System.Globalization.CultureInfo.InvariantCulture);

        return $"""
            <?xml version="1.0" encoding="utf-8"?>
            <rss version="2.0"><channel>
            <item>
              <title>2210-E Yurt İçi Doğrudan Yüksek Lisans Burs Programı</title>
              <link>https://tubitak.gov.tr/tr/burslar/2210-e/</link>
              <pubDate>{Tarih(2)}</pubDate>
              <description><p>Burs <b>programı</b> duyurusu &amp; çağrısı</p></description>
            </item>
            <item>
              <title>Bilim Merkezi Açılışı</title>
              <link>https://tubitak.gov.tr/tr/haber/acilis</link>
              <pubDate>{Tarih(0)}</pubDate>
              <description>Açılış <br/> haberi</description>
            </item>
            <item>
              <title>Bayat Duyuru</title>
              <link>https://tubitak.gov.tr/tr/duyuru/eski</link>
              <pubDate>{Tarih(40)}</pubDate>
              <description>Eski duyuru metni</description>
            </item>
            </channel></rss>
            """;
    }

    [Fact]
    public void TubitakRss_BaslikLinkTarihVeTur_Cozumler()
    {
        var liste = TubitakRssAdaptor.MetindenAyristir(OrnekRss());

        Assert.Equal(2, liste.Count);
        Assert.Equal("Burs", liste[0].FirsatTuru);
        Assert.Equal(DateTimeOffset.UtcNow.AddDays(-2).UtcDateTime.Date, liste[0].SonBasvuruTarihi);
        Assert.Equal("Burs programı duyurusu & çağrısı", liste[0].Aciklama);
        Assert.Equal("Etkinlik", liste[1].FirsatTuru);
        Assert.All(liste, f => Assert.False(f.Aciklama.Contains('<')));
    }

    private const string OrnekListeHtml = """
        <a href="/tr/yarismalar/robot-yarismasi/">Robot Yarışması</a>
        <a href="/tr/yarismalar/robot-yarismasi">tekrar</a>
        <a href="/tr/yarismalar/finalist-takimlar/">Finalist Takımlar</a>
        <a href="/tr/yarismalar/insansiz-deniz-araci-yarismasi-2/">İnsansız Deniz Aracı</a>
        """;

    [Fact]
    public void TeknofestListe_TekrarVeGezinmeBaglantilari_Atlanir()
    {
        var baglantilar = TeknofestHtmlAdaptor.BaglantilariCikar(OrnekListeHtml);

        Assert.Equal(
            ["https://www.teknofest.org/tr/yarismalar/robot-yarismasi/",
             "https://www.teknofest.org/tr/yarismalar/insansiz-deniz-araci-yarismasi-2/"],
            baglantilar);
    }

    private static string DetayHtml(string tarih) => $"""
        <html><head>
        <title>Robot Yarışması | TEKNOFEST</title>
        <meta name="description" content="Robot yarışması detayları">
        </head><body>
        <table><tr><td>Yarışma Son Başvuru Tarihi</td><td>{tarih}</td></tr></table>
        </body></html>
        """;

    [Fact]
    public void TeknofestDetay_GelecekTarihte_Firsat_Olusturur()
    {
        var firsat = TeknofestHtmlAdaptor.DetaydanAyristir(
            DetayHtml("10.01.2099"), "https://www.teknofest.org/tr/yarismalar/robot-yarismasi/");

        Assert.NotNull(firsat);
        Assert.Equal("Robot Yarışması", firsat.Baslik);
        Assert.Equal("Yarisma", firsat.FirsatTuru);
        Assert.Equal(new DateTime(2099, 1, 10), firsat.SonBasvuruTarihi);
        Assert.Equal(DateTimeKind.Utc, firsat.SonBasvuruTarihi.Kind);
    }

    [Fact]
    public void TeknofestDetay_GecmisTarihte_Null_Doner()
    {
        var firsat = TeknofestHtmlAdaptor.DetaydanAyristir(
            DetayHtml("01.01.2020"), "https://www.teknofest.org/tr/yarismalar/robot-yarismasi/");

        Assert.Null(firsat);
    }

    [Theory]
    [InlineData("2210-A Yurt İçi Genel Yüksek Lisans Burs Programı", "Yüksek Lisans")]
    [InlineData("2211 Yurt İçi Doktora Burs Programı", "Doktora")]
    [InlineData("2205 Lisans Burs Programı", "Lisans")]
    public void SartlariDoldur_Basliktan_SinifCikarir(string baslik, string beklenenSinif)
    {
        var f = new GencPusula.Web.Models.Firsat { Baslik = baslik };

        TubitakRssAdaptor.SartlariDoldur(f, "Başvuru koşulları metni.");

        Assert.Equal(beklenenSinif, f.GerekliSinif);
    }

    [Fact]
    public void SartlariDoldur_DoktoraSonrasi_SinifBirakirBos()
    {
        var f = new GencPusula.Web.Models.Firsat { Baslik = "2218 Yurt İçi Doktora Sonrası Araştırma Burs Programı" };

        TubitakRssAdaptor.SartlariDoldur(f, "Başvuru koşulları metni.");

        Assert.Null(f.GerekliSinif);
    }

    [Fact]
    public void SartlariDoldur_KosulMetninden_NotVeDilCikarir()
    {
        var f = new GencPusula.Web.Models.Firsat { Baslik = "Lisans Burs Programı" };

        TubitakRssAdaptor.SartlariDoldur(f,
            "Genel not ortalaması en az 3,00 olan öğrenciler ile YDS dil seviyesi B2 ve üzeri adaylar başvurabilir.");

        Assert.Equal(3.00m, f.MinNotOrtalamasi);
        Assert.Equal("B2", f.GerekliDilSeviyesi);
    }

    [Fact]
    public void SartlariDoldur_BilgiYoksa_AlanlariBosBirakir()
    {
        var f = new GencPusula.Web.Models.Firsat { Baslik = "Burs Programı" };

        TubitakRssAdaptor.SartlariDoldur(f, "Bu duyuruda şart bilgisi yer almamaktadır.");

        Assert.Null(f.GerekliBolum);
        Assert.Null(f.GerekliSinif);
        Assert.Null(f.MinNotOrtalamasi);
        Assert.Null(f.GerekliDilSeviyesi);
    }

    [Theory]
    [InlineData(" https://ornek.com/a/ ", "https://ornek.com/a")]
    [InlineData("https://ornek.com/a", "https://ornek.com/a")]
    [InlineData(null, "")]
    public void UrlNormalizeEt_BoslukVeSondaEgil_Cikarir(string? giris, string beklenen)
    {
        Assert.Equal(beklenen, KaynakImportServisi.UrlNormalizeEt(giris));
    }
}
