using NUnit.Framework;
using SauceDemo.Tests.Core;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    [Test]
    public void MoTrangChu_HienThiTieuDeSwagLabs()
    {
        TestContext.Out.WriteLine(LoginPage.TieuDeTrang);
        Assert.That(LoginPage.TieuDeTrang, Is.EqualTo("Swag Labs"));
        Assert.That(LoginPage.Url, Does.StartWith(Config.BaseUrl.TrimEnd('/')));
    }

    [Test]
    public void DangNhapThanhCong_VaoTrangSanPham()
    {
        var inventoryPage = LoginPage.DangNhap("standard_user", "secret_sauce");

        Assert.That(inventoryPage.DaHienThi(), Is.True);
        Assert.That(inventoryPage.Url, Does.EndWith("/inventory.html"));
        Assert.That(inventoryPage.LayTieuDe(), Is.EqualTo("Products"));
    }

    [Test]
    public void DangNhapSaiMatKhau_HienThiThongBaoLoi()
    {
        LoginPage.DangNhap("standard_user", "wrong_password");

        Assert.That(
            LoginPage.LayThongBaoLoi(),
            Is.EqualTo("Epic sadface: Username and password do not match any user in this service"));
    }

    [Test]
    public void DangNhapTaiKhoanBiKhoa_HienThiThongBaoLoi()
    {
        LoginPage.DangNhap("locked_out_user", "secret_sauce");

        Assert.That(
            LoginPage.LayThongBaoLoi(),
            Is.EqualTo("Epic sadface: Sorry, this user has been locked out."));
    }

    [Test]
    public void DangNhapBoTrongUsername_HienThiThongBaoLoi()
    {
        LoginPage.DangNhap("", "secret_sauce");

        Assert.That(
            LoginPage.LayThongBaoLoi(),
            Is.EqualTo("Epic sadface: Username is required"));
    }
}
