using NUnit.Framework;
using SauceDemo.Tests.Core;
using SauceDemo.Tests.Pages;

namespace SauceDemo.Tests.Tests;

[TestFixture, Category("Checkout")]
public class CartAndCheckoutTests : BaseTest
{
    private const string Backpack = "Sauce Labs Backpack";
    private const string BikeLight = "Sauce Labs Bike Light";

    [Test]
    public void ThemHaiSanPham_XoaMot_GioVaBadgeDung()
    {
        var cart = DangNhapVaThemHaiSanPham().MoGioHang();

        Assert.That(cart.Url, Does.EndWith("/cart.html"));
        Assert.That(cart.LayTenSanPham(), Is.EquivalentTo(new[] { Backpack, BikeLight }));
        Assert.That(cart.LayGiaSanPham(), Is.EquivalentTo(new[] { "$29.99", "$9.99" }));
        Assert.That(cart.LaySoLuongBadge(), Is.EqualTo(2));

        cart.XoaSanPham(BikeLight);

        Assert.That(cart.LayTenSanPham(), Is.EqualTo(new[] { Backpack }));
        Assert.That(cart.LayGiaSanPham(), Is.EqualTo(new[] { "$29.99" }));
        Assert.That(cart.LaySoLuongBadge(), Is.EqualTo(1));
    }

    [Test, Category("Smoke")]
    public void HoanTatDonHang_TongTienDung()
    {
        var checkout = DangNhapVaThemHaiSanPham()
            .MoGioHang()
            .Checkout()
            .DienThongTin("John", "Doe", "70000");

        Assert.That(checkout.Url, Does.EndWith("/checkout-step-two.html"));
        Assert.That(checkout.LayItemTotal(), Is.EqualTo(39.98m));
        Assert.That(checkout.LayTax(), Is.EqualTo(3.20m));
        Assert.That(checkout.LayTotal(), Is.EqualTo(43.18m));

        checkout.HoanTat();

        Assert.That(checkout.LayTieuDeHoanTat(), Is.EqualTo("Thank you for your order!"));
        Assert.That(checkout.Url, Does.EndWith("/checkout-complete.html"));
        Assert.That(checkout.LaySoLuongBadge(), Is.EqualTo(0));
    }

    [TestCase("", "Doe", "70000", "Error: First Name is required")]
    [TestCase("John", "", "70000", "Error: Last Name is required")]
    [TestCase("John", "Doe", "", "Error: Postal Code is required")]
    public void BoTrongThongTin_HienThiLoi(string ten, string ho, string maBuuChinh, string loi)
    {
        var checkout = DangNhapVaThemHaiSanPham()
            .MoGioHang()
            .Checkout()
            .DienThongTin(ten, ho, maBuuChinh);

        Assert.That(checkout.LayThongBaoLoi(), Is.EqualTo(loi));
        Assert.That(checkout.Url, Does.EndWith("/checkout-step-one.html"));
    }

    [Test]
    public void CancelBuocMot_VeGioHang()
    {
        var cart = DangNhapVaThemHaiSanPham()
            .MoGioHang()
            .Checkout()
            .HuyBuocMot();

        Assert.That(cart.LayTenSanPham(), Has.Count.EqualTo(2));
        Assert.That(cart.LaySoLuongBadge(), Is.EqualTo(2));
        Assert.That(cart.Url, Does.EndWith("/cart.html"));
    }

    [Test]
    public void CancelBuocHai_VeTrangSanPham()
    {
        var inventory = DangNhapVaThemHaiSanPham()
            .MoGioHang()
            .Checkout()
            .DienThongTin("John", "Doe", "70000")
            .HuyBuocHai();

        Assert.That(inventory.DaHienThi(), Is.True);
        Assert.That(inventory.Url, Does.EndWith("/inventory.html"));
        Assert.That(inventory.LaySoLuongBadge(), Is.EqualTo(2));
    }

    private InventoryPage DangNhapVaThemHaiSanPham() =>
        LoginPage.DangNhap("standard_user", "secret_sauce")
            .ThemVaoGio(Backpack)
            .ThemVaoGio(BikeLight);
}
