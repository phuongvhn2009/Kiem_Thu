using NUnit.Framework;
using SauceDemo.Tests.Core;

namespace SauceDemo.Tests.Tests;

[TestFixture, Category("Inventory")]
public class InventoryTests : BaseTest
{
    [Test, Category("Smoke")]
    public void TrangSanPham_HienThiDu6SanPhamCoTenVaGia()
    {
        var inventoryPage = LoginPage.DangNhap("standard_user", "secret_sauce");

        Assert.That(inventoryPage.DaHienThi(), Is.True);
        Assert.That(inventoryPage.Url, Does.EndWith("/inventory.html"));

        var danhSach = inventoryPage.LayDanhSachSanPham();
        Assert.That(danhSach, Has.Count.EqualTo(6));

        foreach (var sp in danhSach)
        {
            TestContext.Out.WriteLine($"{sp.Ten}: {sp.Gia}");
            Assert.That(sp.Ten, Is.Not.Empty);
            Assert.That(sp.Gia, Does.StartWith("$"));
        }

        Assert.That(danhSach.Select(p => p.Ten), Does.Contain("Sauce Labs Backpack"));
    }

    [Test]
    public void SapXepGiaTangDan_DanhSachGiaThucSuTangDan()
    {
        var prices = LoginPage.DangNhap("standard_user", "secret_sauce")
            .SapXep("lohi")
            .LayDanhSachGia();

        Assert.That(prices, Has.Count.EqualTo(6));
        Assert.That(prices, Is.Ordered);
    }
}
