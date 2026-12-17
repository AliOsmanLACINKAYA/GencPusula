using System;
using System.Reflection;
using GencPusula.Web.Models;
using GencPusula.Web.Pages;
using GencPusula.Web.Pages.Yonetim;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GencPusula.Web.Tests;

public class YonetimYetkiTests
{
    [Theory]
    [InlineData(typeof(GencPusula.Web.Pages.Yonetim.FirsatlarModel))]
    [InlineData(typeof(FirsatEkleModel))]
    [InlineData(typeof(FirsatDuzenleModel))]
    [InlineData(typeof(FirsatOnayModel))]
    public void YonetimSayfalari_YoneticiRoluIster(Type sayfaTuru)
    {
        var yetki = sayfaTuru.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(yetki);
        Assert.Contains(Roller.Yonetici, yetki.Roles!.Split(','));
    }

    [Fact]
    public void ErisimReddedildi_Sayfasi_403DurumKoduDoner()
    {
        var sayfa = new ErisimReddedildiModel
        {
            PageContext = new PageContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        sayfa.OnGet();

        Assert.Equal(StatusCodes.Status403Forbidden, sayfa.Response.StatusCode);
    }
}