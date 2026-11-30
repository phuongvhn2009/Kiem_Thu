using NUnit.Framework;
using SauceDemo.Tests.Core;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture, Category("Lab")]
public class DynamicLoadingTests : BaseTest
{
    [Test, Explicit("Co y khong cho de chung minh loi NoSuchElementException (Lab 3 Phan A)"), Category("Slow")]
    public void DynamicLoading_KhongCho_BiLoiNoSuchElementException()
    {
        var page = new TheInternetPage(Driver, Config.TimeoutSeconds, Config.LabBaseUrl);
        page.MoTrang("dynamic_loading/2");
        page.BatDauTaiDong();

        var text = page.LayKetQuaTaiDongKhongCho();
        Assert.That(text, Is.EqualTo("Hello World!"));
    }

    [Test, Category("Slow")]
    public void DynamicLoading_CoExplicitWait_HienThiHelloWorld()
    {
        var page = new TheInternetPage(Driver, Config.TimeoutSeconds, Config.LabBaseUrl);
        page.MoTrang("dynamic_loading/2");
        page.BatDauTaiDong();

        Assert.That(page.LayKetQuaTaiDongCoCho(), Is.EqualTo("Hello World!"));
    }
}
