using GencPusula.Web.Models;

namespace GencPusula.Web.Tests;

public class OnayDurumlariTests
{
    [Theory]
    [InlineData("Onaylı", true)]
    [InlineData("Onay Bekliyor", true)]
    [InlineData("Reddedildi", true)]
    [InlineData("onayli", false)]
    [InlineData("Onaylı ", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void GecerliMi_Dogru_Durumlari_Kabul_Eder(string? durum, bool beklenen)
    {
        Assert.Equal(beklenen, OnayDurumlari.GecerliMi(durum));
    }

    [Theory]
    [InlineData("Onaylı", "bg-success")]
    [InlineData("Reddedildi", "bg-danger")]
    [InlineData("Onay Bekliyor", "bg-warning text-dark")]
    [InlineData(null, "bg-warning text-dark")]
    public void RozetSinifiGetir_Duruma_Gore_Sinif_Doner(string? durum, string beklenen)
    {
        Assert.Equal(beklenen, OnayDurumlari.RozetSinifiGetir(durum));
    }
}
