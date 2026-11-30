# Lab 7 — Khai thác AI chuyên sâu trong quy trình kiểm thử

Tính năng lựa chọn: **Thêm sản phẩm vào giỏ hàng (Cart) & Thanh toán (Checkout)** trên `https://www.saucedemo.com/`.

---

## Phần A — Prompt 4 thành phần & sinh bộ test case

### 1. Nguyên văn prompt đã dùng (đủ 4 thành phần)
```text
[Vai trò]
Bạn là kỹ sư QA kiểm thử tự động chuyên về web UI với C#, Selenium WebDriver 4.52 và NUnit 4.3.2.

[Ngữ cảnh framework]
Tôi đang xây dựng bộ kiểm thử tự động cho trang thương mại điện tử mẫu https://www.saucedemo.com/ (tài khoản mẫu: standard_user / secret_sauce).
Framework của tôi viết bằng .NET 10 theo mô hình Page Object Model (POM):
- Core/BaseTest.cs tự khởi tạo IWebDriver và mở sẵn LoginPage.
- Pages/BasePage.cs cung cấp hàm Tim(By) có Explicit Wait (không dùng Thread.Sleep, không dùng ImplicitWait).
- Đã có Pages/LoginPage.cs (DangNhap(tk, mk) -> InventoryPage) và Pages/InventoryPage.cs (LayDanhSachSanPham(), SapXep(), LayDanhSachGia()).
- Tất cả assertion dùng cú pháp NUnit 4 (Assert.That(...)).

[Yêu cầu]
Hãy thiết kế bộ 12–15 ca kiểm thử chức năng cho luồng "Thêm sản phẩm vào giỏ hàng (Cart) và Thanh toán (Checkout)" trên SauceDemo.
Bộ ca kiểm thử bắt buộc phải phủ đủ 3 nhóm:
1. Ca thường (Happy path)
2. Ca biên (Boundary)
3. Ca lỗi (Negative / Error)

[Định dạng đầu ra]
Trình bày kết quả dưới dạng một bảng Markdown gồm đúng 6 cột:
| Mã | Nhóm | Tên ca kiểm thử | Các bước tóm tắt | Dữ liệu đầu vào | Kết quả mong đợi |
```

### 2. Nguyên văn bảng test case AI (Claude Sonnet 5.5) trả về
Ảnh chụp hội thoại: [part-a-ai.png](../screenshots/lab7/part-a-ai.png)

| Mã | Nhóm | Tên ca kiểm thử | Các bước tóm tắt | Dữ liệu đầu vào | Kết quả mong đợi |
|---|---|---|---|---|---|
| TC01 | Ca thường | Thêm một sản phẩm vào giỏ | Đăng nhập → Add to cart → mở giỏ | Sauce Labs Backpack | Badge = 1; giỏ có đúng sản phẩm, số lượng 1, giá $29.99 |
| TC02 | Ca thường | Thêm hai sản phẩm | Đăng nhập → thêm 2 sản phẩm → mở giỏ | Backpack, Bike Light | Badge = 2; giỏ hiển thị đúng tên và giá của cả hai |
| TC03 | Ca thường | Xóa một sản phẩm khỏi giỏ | Thêm 2 sản phẩm → mở giỏ → Remove một | Xóa Bike Light | Badge = 1; chỉ còn Backpack |
| TC04 | Ca thường | Hoàn tất đơn hàng | Thêm sản phẩm → Checkout → nhập thông tin → Continue → Finish | John, Doe, 70000 | Hiển thị "Thank you for your order!"; giỏ trống |
| TC05 | Ca thường | Kiểm tra tổng tiền | Thêm 2 sản phẩm → đến trang tổng kết | Backpack $29.99, Bike Light $9.99 | Item total $39.98; Tax $3.20; Total $43.18 |
| TC06 | Ca thường | Hủy ở bước nhập thông tin | Đến Checkout bước 1 → Cancel | 1 sản phẩm | Về /cart.html; sản phẩm còn nguyên |
| TC07 | Ca thường | Hủy ở bước tổng kết | Đến Checkout bước 2 → Cancel | 1 sản phẩm | Về /inventory.html; badge vẫn = 1 |
| TC08 | Ca biên | Thêm toàn bộ sản phẩm | Thêm cả 6 sản phẩm → mở giỏ | 6 sản phẩm | Badge = 6; giỏ có đủ 6 sản phẩm |
| TC09 | Ca biên | Thông tin chỉ một ký tự | Đến bước 1 → nhập → Continue | A, B, 1 | Chuyển sang /checkout-step-two.html |
| TC10 | Ca biên | Postal Code có chữ và dấu gạch | Đến bước 1 → nhập → Continue | John, Doe, HCM-70000 | Chuyển sang /checkout-step-two.html |
| TC11 | Ca lỗi | Thiếu First Name | Đến bước 1 → bỏ trống First Name → Continue | "", Doe, 70000 | "Error: First Name is required" |
| TC12 | Ca lỗi | Thiếu Last Name | Đến bước 1 → bỏ trống Last Name → Continue | John, "", 70000 | "Error: Last Name is required" |
| TC13 | Ca lỗi | Thiếu Postal Code | Đến bước 1 → bỏ trống Postal Code → Continue | John, Doe, "" | "Error: Postal Code is required" |
| TC14 | Ca lỗi | Thanh toán khi giỏ trống | Đăng nhập → mở giỏ → Checkout → nhập thông tin → Finish | Giỏ 0 sản phẩm | Theo nghiệp vụ phải bị chặn; SauceDemo có thể vẫn cho đặt đơn, khi đó ghi nhận là lỗi |

*Ghi chú AI kèm theo:* Các kết quả mong đợi chưa được chạy thử, cần đối chiếu trên trang thật trước khi viết code; framework cần bổ sung `CartPage` và `CheckoutPage`.

---

## Phần B — Chọn lọc & thẩm định test case (`GIỮ / BỎ / SỬA`)

### 1. Bảng phân loại toàn bộ 14 ca
| Mã | Nhóm | Tên ca | Phân loại | Lý do / điều chỉnh đối chiếu trang thật |
|---|---|---|---|---|
| TC01 | Thường | Thêm một sản phẩm vào giỏ | **SỬA** | Bổ sung kiểm tra URL `/cart.html`, badge = `1`, tên & giá `$29.99` |
| TC02 | Thường | Thêm hai sản phẩm | **GIỮ** | Kiểm tra thêm nhiều sản phẩm, đối chiếu đủ tên và giá trong `/cart.html` |
| TC03 | Thường | Xóa một sản phẩm khỏi giỏ | **GIỮ** | Kiểm tra thao tác `Remove` trong `/cart.html`, badge giảm còn `1` |
| TC04 | Thường | Hoàn tất đơn hàng | **SỬA** | Bổ sung Assert URL `/checkout-complete.html` và badge giỏ hàng biến mất (`LaySoLuongBadge() == 0`, không gọi `Tim()` trực tiếp lên badge rỗng) |
| TC05 | Thường | Kiểm tra tổng tiền | **SỬA** | Kiểm tra đúng phần số tiền từ chuỗi thật `Item total: $39.98`, `Tax: $3.20`, `Total: $43.18` (thuế 8%) |
| TC06 | Thường | Hủy ở bước nhập thông tin | **GIỮ** | Bấm `Cancel` ở `/checkout-step-one.html` quay về `/cart.html`, giữ nguyên sản phẩm |
| TC07 | Thường | Hủy ở bước tổng kết | **GIỮ** | Bấm `Cancel` ở `/checkout-step-two.html` quay về `/inventory.html`, giữ nguyên badge |
| TC08 | Biên | Thêm toàn bộ 6 sản phẩm | **BỎ** | Không áp dụng cho SauceDemo (giải thích mục 2) |
| TC09 | Biên | Thông tin chỉ một ký tự | **BỎ** | Không áp dụng cho SauceDemo (giải thích mục 2) |
| TC10 | Biên | Postal Code có chữ & dấu gạch | **BỎ** | Không áp dụng cho SauceDemo (giải thích mục 2) |
| TC11 | Lỗi | Thiếu First Name | **GIỮ** | Thông báo thật: `"Error: First Name is required"`, giữ nguyên `/checkout-step-one.html` |
| TC12 | Lỗi | Thiếu Last Name | **GIỮ** | Thông báo thật: `"Error: Last Name is required"`, giữ nguyên `/checkout-step-one.html` |
| TC13 | Lỗi | Thiếu Postal Code | **GIỮ** | Thông báo thật: `"Error: Postal Code is required"`, giữ nguyên `/checkout-step-one.html` |
| TC14 | Lỗi | Thanh toán khi giỏ trống | **BỎ** | Không áp dụng cho bộ regression trên SauceDemo (giải thích mục 2) |

### 2. Giải thích chi tiết lý do BỎ 4 ca (yêu cầu ≥ 3 ca)
1. **BỎ `TC08` (Thêm toàn bộ 6 sản phẩm):** Danh sách sản phẩm của SauceDemo cố định 6 món, không có phân trang, không có giới hạn sức chứa giỏ hàng (max capacity) hay cơ chế gom trang. Việc bấm Add 6 lần liên tiếp trùng hành vi thêm nhiều sản phẩm với `TC02` và chỉ làm kéo dài thời gian chạy Selenium không cần thiết.
2. **BỎ `TC09` (Thông tin chỉ một ký tự `A`, `B`, `1`):** Form `/checkout-step-one.html` trên SauceDemo chỉ kiểm tra khác rỗng (`required`), **không có ràng buộc độ dài tối thiểu (min-length)**. Vì vậy `A, B, 1` thuộc cùng lớp tương đương hợp lệ với `John, Doe, 70000` (`TC04`), không mang lại độ phủ nhánh mới.
3. **BỎ `TC10` (Postal Code `HCM-70000`):** Ô `#postal-code` trên SauceDemo là ô text tự do, không áp regex hay quy tắc định dạng mã bưu chính (chỉ kiểm rỗng/không rỗng). Ca biên định dạng này không kiểm tra được quy tắc nghiệp vụ nào trên SauceDemo và trùng lớp tương đương hợp lệ với `TC04`.
4. **BỎ `TC14` (Thanh toán khi giỏ trống):** Trên trang thật `saucedemo.com` (web demo không có backend), nút `Checkout` vẫn bấm được khi giỏ rỗng, trang tổng kết hiển thị `$0` và bấm `Finish` vẫn ra `"Thank you for your order!"`. Đây là thiết kế cố định của web demo; nếu viết test Assert "bị chặn" như kỳ vọng nghiệp vụ thì ca test sẽ rớt 100% ở mọi lần chạy hồi quy (regression).

---

## Phần C — Sinh code đúng chuẩn framework & thẩm định 6 điểm

### 1. Nguyên văn prompt sinh code (kèm file mẫu `Pages/LoginPage.cs`)
````text
[Vai trò]
Bạn là kỹ sư phát triển kiểm thử tự động (SDET) C#, Selenium WebDriver 4.52 và NUnit 4.3.2.

[Ngữ cảnh framework & file mẫu]
Framework kiểm thử https://www.saucedemo.com/ của tôi viết bằng .NET 10, POM:
- Core/BaseTest.cs: cung cấp sẵn protected IWebDriver Driver, TestConfig Config, LoginPage LoginPage (đã mở trang đăng nhập).
- Pages/BasePage.cs:
  - protected IWebDriver Driver { get; }
  - protected WebDriverWait Wait { get; }
  - protected int TimeoutSeconds { get; }
  - public string Url => Driver.Url;
  - protected IWebElement Tim(By locator) (Explicit Wait chờ Displayed && Enabled).
- Pages/InventoryPage.cs đã có: DaHienThi(), LayTieuDe(), LayDanhSachSanPham(), SapXep(value), LayDanhSachGia().

File mẫu Pages/LoginPage.cs để bám đúng phong cách đặt tên tiếng Việt không dấu, cấu trúc và namespace:
```csharp
using OpenQA.Selenium;

namespace SauceDemo.Tests.Pages;

public class LoginPage : BasePage
{
    private readonly By username = By.Id("user-name");
    private readonly By password = By.Id("password");
    private readonly By loginButton = By.Id("login-button");
    private readonly By errorMessage = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, int timeoutSeconds = 30) : base(driver, timeoutSeconds)
    {
    }

    public string TieuDeTrang => Driver.Title;

    public void MoTrang(string url)
    {
        Driver.Navigate().GoToUrl(url);
        Tim(username);
    }

    public InventoryPage DangNhap(string tk, string mk)
    {
        var userInput = Tim(username);
        if (!string.IsNullOrEmpty(tk)) userInput.SendKeys(tk);

        var passInput = Tim(password);
        if (!string.IsNullOrEmpty(mk)) passInput.SendKeys(mk);

        Tim(loginButton).Click();
        return new InventoryPage(Driver, TimeoutSeconds);
    }

    public string LayThongBaoLoi() => Tim(errorMessage).Text;
}
```

[Yêu cầu]
Hãy viết code cho tính năng Giỏ hàng & Thanh toán trên SauceDemo gồm:
1. Các phương thức bổ sung cho `Pages/InventoryPage.cs` (thêm sản phẩm theo tên, mở giỏ hàng, lấy số lượng trên badge giỏ hàng).
2. File `Pages/CartPage.cs` (kế thừa `BasePage`): lấy danh sách tên/giá sản phẩm trong giỏ, xóa sản phẩm theo tên, lấy số lượng badge, bấm nút Checkout chuyển sang `CheckoutPage`.
3. File `Pages/CheckoutPage.cs` (kế thừa `BasePage`): điền thông tin bước 1 (FirstName, LastName, PostalCode) và bấm Continue, lấy thông báo lỗi, hủy ở bước 1 hoặc bước 2, đọc Item total / Tax / Total ở bước 2, bấm Finish và lấy tiêu đề hoàn tất đơn hàng.
4. File `Tests/CartAndCheckoutTests.cs` (kế thừa `BaseTest`, gắn `[TestFixture, Category("Checkout")]`): viết các test method cho:
   - Thêm 2 sản phẩm vào giỏ, xóa 1 sản phẩm và kiểm tra giỏ/badge.
   - Kiểm tra tính tổng tiền (Item total, Tax, Total) và hoàn tất đơn hàng thành công (gắn thêm `Category("Smoke")`).
   - Kiểm tra 3 ca lỗi bỏ trống First Name / Last Name / Postal Code ở Checkout bước 1.
   - Kiểm tra Cancel ở bước 1 về `/cart.html` và Cancel ở bước 2 về `/inventory.html`.

[Quy ước bắt buộc]
- Namespace đúng thư mục: `SauceDemo.Tests.Pages` và `SauceDemo.Tests.Tests`.
- Tất cả locator là `private readonly By` trong Page Object; tuyệt đối không có `By` hay `Driver` trong file test.
- Không có `Assert` trong Page Object; không có hàm public trả về `IWebElement`.
- Kế thừa `BasePage` / `BaseTest`, dùng `Tim()` có chờ; KHÔNG tạo driver mới, KHÔNG dùng `Thread.Sleep`, KHÔNG viết cứng URL.
- Dùng `Assert.That(...)` của NUnit 4.
````

Ảnh chụp đoạn code AI trả về: [part-c-ai.png](../screenshots/lab7/part-c-ai.png)

### 2. Checklist thẩm định 6 điểm trước khi commit
- [x] **1. Locator thật:** Toàn bộ locator (`[data-test='inventory-item']`, `[data-test='inventory-item-name']`, `[data-test='inventory-item-price']`, `[data-test='shopping-cart-link']`, `[data-test='shopping-cart-badge']`, `#checkout`, `#first-name`, `#last-name`, `#postal-code`, `#continue`, `#cancel`, `#finish`, `[data-test='error']`, `[data-test='subtotal-label']`, `[data-test='tax-label']`, `[data-test='total-label']`, `[data-test='complete-header']`) đã được chạy kiểm chứng trực tiếp trên trang thật `saucedemo.com` (**7/7 PASS**).
- [x] **2. Assert đúng nghiệp vụ:** Đã bổ sung các Assert mà AI bỏ sót: kiểm tra giá sản phẩm (`$29.99`, `$9.99`), kiểm tra URL `/cart.html`, `/checkout-step-one.html`, `/checkout-step-two.html`, `/checkout-complete.html`, kiểm tra giỏ hàng trống (`LaySoLuongBadge() == 0`) sau khi `HoanTat()`, và kiểm tra badge giữ nguyên `= 2` sau khi `HuyBuocHai()`.
- [x] **3. Dùng wait:** Không có `Thread.Sleep` hay `ImplicitWait`; các thao tác click/nhập đều đi qua `Tim()`, và đã bọc thêm `try/catch (NoSuchElementException / StaleElementReferenceException)` trong các khối `Wait.Until` của `ThemVaoGio()` và `XoaSanPham()`.
- [x] **4. Đúng chuẩn khung:** `CartPage`, `CheckoutPage` kế thừa `BasePage`; `CartAndCheckoutTests` kế thừa `BaseTest`, không tự khởi tạo `IWebDriver`, không có `By`/`Driver` trong file test, không có `Assert` trong `Pages/`, không trả về `IWebElement`, không viết cứng URL.
- [x] **5. Không thừa:** Đã loại bỏ 2 locator trùng lặp (`productCard`, `productCardName`) mà AI thêm dư vào `InventoryPage.cs` (tái dùng `inventoryItems`, `itemName` sẵn có) và sử dụng `CartPage.LayGiaSanPham()` ngay trong test để không để code chết.
- [x] **6. Hiểu từng dòng:** Đã thêm kiểm tra `dollarIndex < 0` trong `CheckoutPage.DocSoTien()` và truyền `CultureInfo.InvariantCulture` cho mọi phép `int.Parse`/`decimal.Parse` để tránh lỗi định dạng theo locale máy chạy.

### 3. Kết quả kiểm chứng chạy thật
- `dotnet build SauceDemo.Tests`: **Build succeeded** (`0 Warning(s)`, `0 Error(s)`).
- `dotnet test SauceDemo.Tests --filter "Category=Checkout"`: **7/7 PASS** (`22s`).
- `dotnet test SauceDemo.Tests` (toàn bộ suite song song 4 luồng): **23/23 PASS** (`1m 7s`, không phá vỡ bất kỳ test nào của Lab 1–6).

---

## Phần D — Debug có AI

### 1. Tái hiện lỗi thật & đọc stack trace
Tạo lỗi thật trong `Pages/CheckoutPage.cs` bằng cách ghi nhầm locator `total` theo tên class CSS `.summary_total_label`:
```csharp
private readonly By total = By.CssSelector("[data-test='summary-total-label']");
```
Chạy `dotnet test SauceDemo.Tests --filter "FullyQualifiedName~HoanTatDonHang_TongTienDung" --logger "console;verbosity=detailed"` thu được log & stack trace thật:
```text
2026-11-30 13:37:08.781 [ERROR] [T17] FAIL HoanTatDonHang_TongTienDung (33605ms) | URL=https://www.saucedemo.com/checkout-step-two.html | Error=OpenQA.Selenium.WebDriverTimeoutException : Timed out after 30 seconds | Screenshot=...\screenshots\HoanTatDonHang_TongTienDung.png

OpenQA.Selenium.WebDriverTimeoutException : Timed out after 30 seconds
   at OpenQA.Selenium.Support.UI.DefaultWait`1.ThrowTimeoutException(String exceptionMessage, Exception lastException)
   at OpenQA.Selenium.Support.UI.DefaultWait`1.Until[TResult](Func`2 condition)
   at SauceDemo.Tests.Pages.BasePage.Tim(By locator) in <PROJECT_DIR>\Pages\BasePage.cs:line 21
   at SauceDemo.Tests.Pages.CheckoutPage.DocSoTien(By locator) in <PROJECT_DIR>\Pages\CheckoutPage.cs:line 80
   at SauceDemo.Tests.Pages.CheckoutPage.LayTotal() in <PROJECT_DIR>\Pages\CheckoutPage.cs:line 55
   at SauceDemo.Tests.Tests.CartAndCheckoutTests.HoanTatDonHang_TongTienDung() in <PROJECT_DIR>\Tests\CartAndCheckoutTests.cs:line 41
```

- Ảnh tự động chụp lúc lỗi (trước khi sửa): [part-d-before-fail.png](../screenshots/lab7/part-d-before-fail.png)

### 2. Tự phán đoán nguyên nhân TRƯỚC khi hỏi AI
- Log ghi nhận URL đã nằm đúng tại `https://www.saucedemo.com/checkout-step-two.html` (trang đã tải hoàn chỉnh, không phải lỗi mạng/đồng bộ).
- Hai Assert phía trên là `LayItemTotal()` (dòng 39) và `LayTax()` (dòng 40) đều đã tìm được phần tử và PASS; chỉ tới dòng 41 (`LayTotal()` → `DocSoTien(total)` → `BasePage.Tim`) mới bị chờ hết 30 giây và ném `WebDriverTimeoutException`.
- **Kết luận phán đoán:** Sai locator của biến `total` (`[data-test='summary-total-label']` bị nhầm từ class `.summary_total_label`, trong khi `data-test` thật là `[data-test='total-label']`).

### 3. Nguyên văn prompt gửi AI (đã che thông tin nhạy cảm & đường dẫn máy)
````text
Tôi đang chạy test tự động C# (NUnit 4.3.2 + Selenium WebDriver 4.52) trên trang https://www.saucedemo.com/ và gặp lỗi timeout ở ca kiểm thử thanh toán. (Thông tin tài khoản, dữ liệu khách hàng và đường dẫn máy đã được che.)

[Code liên quan]
```csharp
// Pages/CheckoutPage.cs
private readonly By itemTotal = By.CssSelector("[data-test='subtotal-label']");
private readonly By tax = By.CssSelector("[data-test='tax-label']");
private readonly By total = By.CssSelector("[data-test='summary-total-label']");

public decimal LayItemTotal() => DocSoTien(itemTotal);
public decimal LayTax() => DocSoTien(tax);
public decimal LayTotal() => DocSoTien(total);

private decimal DocSoTien(By locator)
{
    var text = Tim(locator).Text; // BasePage.Tim chờ Displayed && Enabled tối đa 30s
    var dollarIndex = text.IndexOf('$');
    return decimal.Parse(text[(dollarIndex + 1)..], CultureInfo.InvariantCulture);
}

// Tests/CartAndCheckoutTests.cs
var checkout = LoginPage.DangNhap("<MASKED_USER>", "<MASKED_PASSWORD>")
    .ThemVaoGio("Sauce Labs Backpack")
    .ThemVaoGio("Sauce Labs Bike Light")
    .MoGioHang()
    .Checkout()
    .DienThongTin("<MASKED_FIRST_NAME>", "<MASKED_LAST_NAME>", "<MASKED_POSTAL_CODE>");

Assert.That(checkout.Url, Does.EndWith("/checkout-step-two.html")); // PASS
Assert.That(checkout.LayItemTotal(), Is.EqualTo(39.98m));          // PASS
Assert.That(checkout.LayTax(), Is.EqualTo(3.20m));                 // PASS
Assert.That(checkout.LayTotal(), Is.EqualTo(43.18m));              // FAIL ở đây
```

[Log & Stack Trace nguyên văn]
```text
2026-11-30 13:37:08.781 [ERROR] [T17] FAIL HoanTatDonHang_TongTienDung (33605ms) | URL=https://www.saucedemo.com/checkout-step-two.html | Error=OpenQA.Selenium.WebDriverTimeoutException : Timed out after 30 seconds | Screenshot=<PROJECT_DIR>\screenshots\HoanTatDonHang_TongTienDung.png

OpenQA.Selenium.WebDriverTimeoutException : Timed out after 30 seconds
   at OpenQA.Selenium.Support.UI.DefaultWait`1.ThrowTimeoutException(String exceptionMessage, Exception lastException)
   at OpenQA.Selenium.Support.UI.DefaultWait`1.Until[TResult](Func`2 condition)
   at SauceDemo.Tests.Pages.BasePage.Tim(By locator) in <PROJECT_DIR>\Pages\BasePage.cs:line 21
   at SauceDemo.Tests.Pages.CheckoutPage.DocSoTien(By locator) in <PROJECT_DIR>\Pages\CheckoutPage.cs:line 80
   at SauceDemo.Tests.Pages.CheckoutPage.LayTotal() in <PROJECT_DIR>\Pages\CheckoutPage.cs:line 55
   at SauceDemo.Tests.Tests.CartAndCheckoutTests.HoanTatDonHang_TongTienDung() in <PROJECT_DIR>\Tests\CartAndCheckoutTests.cs:line 41
```

Hãy chẩn đoán nguyên nhân lỗi từ log & stack trace trên và đề xuất cách sửa ngắn gọn, đúng chuẩn Selenium 4 (không dùng Thread.Sleep).
````

### 4. Chẩn đoán AI trả về & kết quả sau khi sửa
Ảnh chụp chẩn đoán AI: [part-d-ai.png](../screenshots/lab7/part-d-ai.png)

- AI chẩn đoán khớp hoàn toàn với phán đoán ban đầu: trang `/checkout-step-two.html` đã tải đúng (hai assert trước PASS), lỗi chỉ xảy ra ở `LayTotal()` vì nhầm tên class `summary_total_label` sang `data-test`; giá trị đúng là `[data-test='total-label']` (không phải lỗi đồng bộ nên không tăng timeout).
- Áp sửa `By.CssSelector("[data-test='total-label']")` trong `Pages/CheckoutPage.cs` và chạy lại lệnh kiểm chứng:
  ```powershell
  dotnet test SauceDemo.Tests --filter "Name=HoanTatDonHang_TongTienDung" --logger "console;verbosity=detailed"
  ```
- Log chạy lại xanh:
  ```text
  2026-11-30 13:56:02.551 [INFO] [T17] START HoanTatDonHang_TongTienDung | Browser=Chrome | BaseUrl=https://www.saucedemo.com/
  2026-11-30 13:56:05.278 [INFO] [T17] PASS HoanTatDonHang_TongTienDung (2742ms) | URL=https://www.saucedemo.com/checkout-complete.html
  Test summary: total: 1, failed: 0, succeeded: 1, skipped: 0, duration: 4.0s
  ```
- Ảnh terminal chạy xanh (sau khi sửa): [part-d-after-pass.png](../screenshots/lab7/part-d-after-pass.png)

---

## Phần E — Thẩm định & bắt các chỗ AI làm sai / thiếu sót

Trong quá trình thực hiện Phần A–C với Claude Sonnet 5.5, đã phát hiện và khắc phục **4 lỗi / thiếu sót thực tế** từ đầu ra của AI:

1. **Khai báo trùng locator dư thừa trong `Pages/InventoryPage.cs` (Phần C — ảnh [part-c-ai.png](../screenshots/lab7/part-c-ai.png)):**
   - *AI trả về:* Thêm mới `productCard = By.CssSelector("[data-test='inventory-item']")` và `productCardName = By.CssSelector("[data-test='inventory-item-name']")`.
   - *Vì sao sai:* `InventoryPage.cs` hiện có đã khai báo sẵn `inventoryItems` và `itemName` trỏ chính xác hai selector này. Nếu dán thẳng sẽ sinh hai bộ locator song song cho cùng phần tử, gây khó bảo trì khi giao diện thay đổi.
   - *Cách phát hiện:* Đọc đối chiếu từng trường của `InventoryPage.cs` trước khi dán code AI.

2. **Dùng `Wait.Until(...)` chưa xử lý `StaleElementReferenceException` / `NoSuchElementException` (Phần C — ảnh [part-c-ai.png](../screenshots/lab7/part-c-ai.png)):**
   - *AI trả về:* Trong `InventoryPage.ThemVaoGio` và `CartPage.XoaSanPham`, AI viết trực tiếp:
     `Wait.Until(d => d.FindElements(cartItem).All(e => e.FindElement(itemName).Text != tenSanPham))`.
   - *Vì sao sai:* `BasePage.Wait` không đăng ký `IgnoreExceptionTypes(typeof(StaleElementReferenceException))` (chỉ `BasePage.Tim()` tự bọc `try/catch`). Khi React đang cập nhật DOM sau cú bấm `Remove`, `e.FindElement(itemName)` có thể ném `StaleElementReferenceException` làm ngắt vòng chờ và khiến test rớt chập chờn (flaky).
   - *Cách phát hiện:* Đối chiếu cách gọi `Wait.Until` của AI với cài đặt thực tế trong `Pages/BasePage.cs` và bọc `try/catch` an toàn.

3. **Sinh phương thức không sử dụng & bỏ sót Assert nghiệp vụ quan trọng (Phần C):**
   - *AI trả về:* Viết `CartPage.LayGiaSanPham()` nhưng không gọi ở bất kỳ test method nào; đồng thời trong `HoanTatDonHang_TongTienDung()` AI không kiểm tra URL `/checkout-complete.html` và không kiểm tra giỏ hàng đã trống (`LaySoLuongBadge() == 0`); trong `CancelBuocHai_VeTrangSanPham()` AI quên kiểm tra badge vẫn giữ nguyên `= 2`.
   - *Vì sao sai:* Vi phạm 2 tiêu chí của checklist 6 điểm ("Assert đúng nghiệp vụ" và "không thừa") — nếu SauceDemo không xóa giỏ sau khi đặt hàng hoặc mất giỏ khi Cancel bước 2, test của AI vẫn báo xanh giả.
   - *Cách phát hiện:* So từng kịch bản trong `CartAndCheckoutTests.cs` với bảng yêu cầu Phần B và bổ sung đầy đủ Assert + gọi `LayGiaSanPham()`.

4. **Đề xuất kỳ vọng sai hành vi thực tế của SauceDemo ở `TC14` (Phần A — ảnh [part-a-ai.png](../screenshots/lab7/part-a-ai.png)):**
   - *AI trả về:* Liệt kê `TC14` (thanh toán khi giỏ trống) với kỳ vọng "theo nghiệp vụ phải bị chặn".
   - *Vì sao sai:* Trên trang thật `saucedemo.com`, ứng dụng vẫn cho bấm `Checkout` và `Finish` thành công với tổng tiền `$0`. Nếu giữ ca này trong bộ regression với Assert "bị chặn" sẽ luôn FAIL 100%.
   - *Cách phát hiện:* Đối chiếu từng ca với hành vi thực tế của trang ở Phần B và loại khỏi bộ tự động.
