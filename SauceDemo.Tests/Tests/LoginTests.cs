using NUnit.Framework;
using SauceDemo.Tests.Core;
using SauceDemo.Tests.Data;

namespace SauceDemo.Tests.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    public static IEnumerable<TestCaseData> DanhSachTaiKhoan() =>
        UserDataReader.LoadAll().Select((u, i) =>
        {
            var nhan = string.IsNullOrEmpty(u.Username) ? "empty" : u.Username;
            return new TestCaseData(u.Username, u.Password, u.ThanhCong, u.GhiChu)
                .SetName($"DangNhap_{i:00}_{nhan}");
        });

    [Test]
    public void MoTrangChu_HienThiTieuDeSwagLabs()
    {
        TestContext.Out.WriteLine(LoginPage.TieuDeTrang);
        Assert.That(LoginPage.TieuDeTrang, Is.EqualTo("Swag Labs"));
        Assert.That(LoginPage.Url, Does.StartWith(Config.BaseUrl.TrimEnd('/')));
    }

    [TestCaseSource(nameof(DanhSachTaiKhoan))]
    public void DangNhap_TheoDuLieuJson(string username, string password, bool thanhCong, string ghiChu)
    {
        var inventoryPage = LoginPage.DangNhap(username, password);
        Assert.That(inventoryPage.DaHienThi(), Is.EqualTo(thanhCong), ghiChu);

        if (thanhCong)
        {
            Assert.That(inventoryPage.Url, Does.EndWith("/inventory.html"));
            Assert.That(inventoryPage.LayTieuDe(), Is.EqualTo("Products"));
        }
        else
        {
            Assert.That(LoginPage.LayThongBaoLoi(), Does.StartWith("Epic sadface:"));
        }
    }
}
