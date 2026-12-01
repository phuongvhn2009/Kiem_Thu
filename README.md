# SauceDemo.Tests — Kiểm thử tự động (C#, Selenium, NUnit)

Dự án kiểm thử tự động cho bài thực hành môn Kiểm thử tự động với .NET 10, NUnit 4.3.2 và Selenium WebDriver 4.52.0.

## Yêu cầu môi trường
- .NET 10 SDK
- Google Chrome (hoặc Chrome for Testing qua Selenium Manager)
- Microsoft Edge (cho phần đa trình duyệt ở Lab 5)

## Cài đặt và chạy kiểm thử
```powershell
dotnet restore SauceDemo.Tests
dotnet build SauceDemo.Tests
dotnet test SauceDemo.Tests
```

## Tóm tắt các Lab
- **Lab 1 (Nền):** Khởi tạo project `SauceDemo.Tests`, mở `https://www.saucedemo.com/`, kiểm tra tiêu đề `Swag Labs` và đóng trình duyệt sạch.
- **Lab 2 (Nền):** Kiểm thử đăng nhập thuận/nghịch (hợp lệ, sai mật khẩu, tài khoản bị khóa, bỏ trống username) và kiểm tra danh sách 6 sản phẩm trên trang Inventory (viết trực tiếp theo kịch bản, chưa dùng Page Object).
- **Lab 3:** Xử lý tình huống phức tạp (`dynamic_loading/2` với `WebDriverWait`, sắp xếp giá bằng `SelectElement`, 3 loại JavaScript Alert/Confirm/Prompt, `iframe`, chụp ảnh tự động khi test Failed, và chẩn đoán flaky test cùng AI).
- **Lab 4:** Refactor toàn bộ test Lab 2–3 sang Page Object Model (`Pages/` với `BasePage`, `LoginPage`, `InventoryPage`, `TheInternetPage` và `Tests/`), giữ nguyên hành vi (12/12 PASS trước & sau), áp dụng chaining `DangNhap(...).SapXep("lohi").LayDanhSachGia()` với `Is.Ordered`, và thẩm định kết quả refactor từ AI.
- **Lab 5:** Tách tầng cấu hình (`Config/`), `DriverFactory` đa trình duyệt (`Chrome`, `Firefox`, `Edge`), `BaseTest` & `ScreenshotHelper`, Data-Driven Testing bằng `Data/users.json` + `[TestCaseSource]`, và thẩm định dữ liệu AI sinh ([docs/lab5.md](docs/lab5.md)).
- **Lab 6:** Phân nhóm `[Category]` (`Smoke`, `Login`, `Inventory`, `Lab`, `Slow`), ghi log vòng đời qua `Utilities/Log.cs` trong `BaseTest`, xuất báo cáo `.trx` → HTML (`trxlog2html`) kèm bộ báo cáo HTML/Excel/PDF trong `Utilities/`, chạy song song theo Fixture (`LevelOfParallelism(4)`), và thẩm định ca test ô Password từ AI ([docs/lab6.md](docs/lab6.md)).
- **Lab 7:** Khai thác AI chuyên sâu cho tính năng Giỏ hàng & Thanh toán (`CartPage`, `CheckoutPage`, `CartAndCheckoutTests`) — prompt 4 thành phần (Phần A), bảng lọc `GIỮ/BỎ/SỬA` loại 4 ca không phù hợp (Phần B), sinh code theo mẫu + checklist 6 điểm (Phần C), debug stack trace có che dữ liệu nhạy cảm (Phần D), và bắt 4 lỗi/thiếu sót thật của AI (Phần E) ([docs/lab7.md](docs/lab7.md)).

## Lab 3 — Xử lý các tình huống phức tạp

### Phần A — Giải thích vấn đề đồng bộ trên `/dynamic_loading/2`
Mặc định của Selenium (`pageLoadStrategy = normal`) chỉ chờ tài liệu HTML ban đầu tải xong khi điều hướng trang, không chờ các phần tử được JavaScript tạo thêm sau khi bấm nút `Start`. Vì vậy, lệnh `driver.FindElement(By.Id("finish"))` gọi ngay sau `Click()` sẽ tìm khi `#finish` chưa tồn tại trong DOM và ném `NoSuchElementException`. Khi thay bằng Explicit Wait (`WebDriverWait.Until`), Selenium chủ động lặp lại việc tìm phần tử tới khi `#finish` hiển thị và có chữ nên test PASS ổn định (đã kiểm chứng chạy lặp **10/10 PASS** trong `113.93s`, không dùng `Thread.Sleep` hay `ImplicitWait`).

- Ảnh ca không chờ (RỚT với `NoSuchElementException`): [part-a-fail.png](screenshots/lab3/part-a-fail.png)
- Ảnh ca có Explicit Wait (PASS): [part-a-pass.png](screenshots/lab3/part-a-pass.png)

### Phần D — Chụp ảnh tự động khi test Failed
`[TearDown]` kiểm tra `Outcome.Status == TestStatus.Failed` trong khối `try/finally` để chụp ảnh theo tên ca test và đính kèm qua `TestContext.AddTestAttachment(filePath)`, đảm bảo vẫn gọi `Quit()`/`Dispose()` trình duyệt.

- Ảnh tự động chụp từ ca cố ý rớt `[Explicit]`: [DynamicLoading_KhongCho_BiLoiNoSuchElementException.png](screenshots/lab3/DynamicLoading_KhongCho_BiLoiNoSuchElementException.png)

### Phần E — Chẩn đoán flaky test cùng AI

**1. Prompt đã dùng:**
```text
Tôi đang viết test tự động bằng C#, NUnit 4.3.2 và Selenium.WebDriver 4.52.0 trên .NET 10, chạy với Chrome 158.0.8127.88 (--headless=new, không dùng ImplicitWait và không dùng Thread.Sleep).

Khi chạy test kiểm tra trang https://the-internet.herokuapp.com/dynamic_loading/2, phần tử #finish được JavaScript tạo ra sau khi thanh loading chạy xong vài giây.

Code test bị lỗi:
[Test]
public void DynamicLoading_KhongCho_BiLoiNoSuchElementException()
{
    driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dynamic_loading/2");
    driver.FindElement(By.CssSelector("#start button")).Click();

    var text = driver.FindElement(By.Id("finish")).Text;
    Assert.That(text, Is.EqualTo("Hello World!"));
}

Lỗi nguyên văn khi chạy:
OpenQA.Selenium.NoSuchElementException : no such element: Unable to locate element: {"method":"css selector","selector":"#finish"}
  (Session info: chrome=158.0.8127.88); For documentation on this error, please visit: https://www.selenium.dev/documentation/webdriver/troubleshooting/errors#nosuchelementexception
   at OpenQA.Selenium.WebDriver.FindElement(By by)
   at SauceDemo.Tests.DynamicLoadingTests.DynamicLoading_KhongCho_BiLoiNoSuchElementException() in D:\KIEMTHUMOI\KiemThu\SauceDemo.Tests\DynamicLoadingTests.cs:line 65

Tần suất và điều kiện:
- Với đoạn code trên: rớt 100% các lần chạy ngay tại dòng driver.FindElement(By.Id("finish")) (hoặc chập chờn nếu mạng/JS chạy kịp rất hiếm khi xảy ra).
- Tôi chưa cấu hình bất kỳ cơ chế chờ nào ngoài mặc định pageLoadStrategy = normal.

Hãy liệt kê các nguyên nhân có thể gây ra lỗi này / tình trạng test chập chờn (flaky) và đề xuất cách khắc phục đúng chuẩn Selenium 4 (không dùng Thread.Sleep).
```

**2. Kết quả AI (Claude Sonnet 5.5) trả về** ([ảnh 1](screenshots/lab3/part-e-ai-1.png), [ảnh 2](screenshots/lab3/part-e-ai-2.png)):
- **Nguyên nhân:**
  1. **Chưa chờ phần tử được tạo (nguyên nhân chính):** Sau khi bấm Start, JavaScript hiện thanh loading rồi vài giây sau mới thêm `#finish` vào DOM. `FindElement` chạy ngay sau `Click()`, khi phần tử chưa tồn tại, nên ném `NoSuchElementException`.
  2. **`pageLoadStrategy = normal` không giải quyết được:** Chiến lược này chỉ chờ tài liệu và tài nguyên tải xong khi chuyển trang, không chờ nội dung do JavaScript tạo ra sau đó.
  3. **Không có cơ chế chờ nào cho `FindElement`:** Implicit wait mặc định bằng 0, nên Selenium tìm một lần, không thấy là báo lỗi ngay.
  4. **Yếu tố làm thời gian dao động:** Mạng chậm, máy tải nặng hoặc máy chủ phản hồi chậm làm thời điểm trang sẵn sàng thay đổi; test sẽ chập chờn nếu thời gian chờ đặt sát với thời gian loading.
- **Cách khắc phục AI đề xuất:** Dùng Explicit Wait (`WebDriverWait(driver, TimeSpan.FromSeconds(10))` với `using OpenQA.Selenium.Support.UI;` và gói `Selenium.Support`), chờ `element.Displayed ? element : null`, không dùng `Thread.Sleep`, không trộn implicit wait với explicit wait, và chạy lại 10–20 lần đều xanh trước khi kết luận ổn định.

**3. Tự kiểm chứng & nhận xét:**
Các nguyên nhân 1, 2 và 3 mà AI chỉ ra hoàn toàn chính xác vì `pageLoadStrategy = normal` không chờ DOM sinh động sau `Click()` và không có cơ chế chờ nào khiến `FindElement` ném `NoSuchElementException` ngay lập tức. Nguyên nhân 4 (*mạng chậm, máy tải nặng*) chỉ là yếu tố phụ khi timeout đặt quá sát ngưỡng, không phải nguyên nhân gốc của ca rớt 100% này vì `/dynamic_loading/2` chủ động tạo trễ JavaScript vài giây nên mạng nhanh vẫn rớt nếu thiếu Explicit Wait. Đoạn code AI gợi ý dùng đúng chuẩn `WebDriverWait.Until(...)` của Selenium 4 (không dùng `Thread.Sleep`), nhưng tạo `new WebDriverWait(..., 10s)` ngay trong từng hàm test sẽ gây lặp code; trong bài làm thực tế mình đưa `wait` lên cấp class trong `[SetUp]` với ngưỡng 15 giây và kiểm tra thêm `!string.IsNullOrWhiteSpace(el.Text)`. Chạy lặp 10 lần liên tiếp test `DynamicLoading_CoExplicitWait_HienThiHelloWorld` cho kết quả **10/10 PASS** (`113.93s`), xác nhận đã xử lý dứt điểm tình trạng flaky.

## Lab 4 — Page Object Model (POM)

### Phần C & D — Đối chiếu trước/sau refactor & chaining
- **Trước refactor (`lab3`):** `12/12 PASS` (`47.40s`) — [before-refactor.png](screenshots/lab4/before-refactor.png)
- **Sau refactor (`feat/lab4`):** `12/12 PASS` (`48.16s`) — [after-refactor.png](screenshots/lab4/after-refactor.png)
- **3 phép thử POM:** không còn `By` trong `Tests/*.cs` (`0`), không có `Assert` trong `Pages/*.cs` (`0`), không có phương thức `public` nào trong `Pages/*.cs` trả về `IWebElement` (`0`).
- **Chaining (Phần D):** `loginPage.DangNhap("standard_user", "secret_sauce").SapXep("lohi").LayDanhSachGia()` kiểm chứng bằng `Assert.That(prices, Is.Ordered)`.

### Phần E — Thẩm định AI refactor sang POM

**1. Prompt đã dùng:**
````text
Hãy refactor file test C# (NUnit + Selenium) dưới đây sang mô hình Page Object Model (POM) bằng cách tách thành:
1. BasePage (abstract) chứa Driver, WebDriverWait và hàm Tim(By) tìm phần tử kèm chờ.
2. LoginPage kế thừa BasePage, chứa locator private readonly By, có DangNhap(string tk, string mk) trả về InventoryPage và LayThongBaoLoi().
3. LoginTests (kế thừa hoặc sử dụng LoginPage) không còn bất kỳ chữ "By" nào trong file test.

Quy ước bắt buộc:
- Namespace khớp thư mục: SauceDemo.Tests.Pages và SauceDemo.Tests.Tests.
- Tất cả locator phải để private readonly By trong Page class.
- Không đặt Assert bên trong Page Object.
- Không có Page Object nào trả về IWebElement.
- Giữ nguyên hành vi kiểm thử ban đầu, không dùng Thread.Sleep.

Code gốc cần refactor:
```csharp
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemo.Tests;

[TestFixture]
public class LoginTests
{
    private IWebDriver driver = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArguments(
            "--headless=new",
            "--window-size=1440,1000",
            "--no-sandbox",
            "--disable-dev-shm-usage",
            "--incognito",
            "--disable-features=PasswordLeakDetection");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        driver = new ChromeDriver(options);
        driver.Navigate().GoToUrl("https://www.saucedemo.com/");
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed &&
                driver is ITakesScreenshot camera)
            {
                var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
                Directory.CreateDirectory(dir);
                var invalidChars = Path.GetInvalidFileNameChars();
                var safeName = string.Concat(TestContext.CurrentContext.Test.Name
                    .Select(c => invalidChars.Contains(c) ? '_' : c));
                var filePath = Path.Combine(dir, $"{safeName}.png");
                camera.GetScreenshot().SaveAsFile(filePath);
                TestContext.AddTestAttachment(filePath);
            }
        }
        finally
        {
            driver?.Quit();
            driver?.Dispose();
        }
    }

    [Test]
    public void MoTrangChu_HienThiTieuDeSwagLabs()
    {
        TestContext.Out.WriteLine(driver.Title);
        Assert.That(driver.Title, Is.EqualTo("Swag Labs"));
        Assert.That(driver.Url, Does.StartWith("https://www.saucedemo.com"));
    }

    [Test]
    public void DangNhapThanhCong_VaoTrangSanPham()
    {
        driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        driver.FindElement(By.Id("login-button")).Click();

        Assert.That(driver.Url, Does.EndWith("/inventory.html"));
        Assert.That(driver.FindElement(By.CssSelector("[data-test='title']")).Text, Is.EqualTo("Products"));
    }

    [Test]
    public void DangNhapSaiMatKhau_HienThiThongBaoLoi()
    {
        driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        driver.FindElement(By.Id("password")).SendKeys("wrong_password");
        driver.FindElement(By.Id("login-button")).Click();

        var loi = driver.FindElement(By.CssSelector("[data-test='error']")).Text;
        Assert.That(loi, Is.EqualTo("Epic sadface: Username and password do not match any user in this service"));
    }

    [Test]
    public void DangNhapTaiKhoanBiKhoa_HienThiThongBaoLoi()
    {
        driver.FindElement(By.Id("user-name")).SendKeys("locked_out_user");
        driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        driver.FindElement(By.Id("login-button")).Click();

        var loi = driver.FindElement(By.CssSelector("[data-test='error']")).Text;
        Assert.That(loi, Is.EqualTo("Epic sadface: Sorry, this user has been locked out."));
    }

    [Test]
    public void DangNhapBoTrongUsername_HienThiThongBaoLoi()
    {
        driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        driver.FindElement(By.Id("login-button")).Click();

        var loi = driver.FindElement(By.CssSelector("[data-test='error']")).Text;
        Assert.That(loi, Is.EqualTo("Epic sadface: Username is required"));
    }
}
```
````

**2. Kết quả AI (Claude Sonnet 5.5) trả về** ([ảnh 1](screenshots/lab4/part-e-ai-1.png), [ảnh 2](screenshots/lab4/part-e-ai-2.png)):
AI tách 4 file (`Pages/BasePage.cs`, `Pages/LoginPage.cs`, `Pages/InventoryPage.cs`, `Tests/LoginTests.cs`):
```csharp
// Pages/BasePage.cs (trích phần chính do AI sinh)
public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    protected WebDriverWait Wait { get; }

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        Wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    public string Url => Driver.Url;

    protected IWebElement Tim(By locator)
    {
        return Wait.Until(d =>
        {
            var element = d.FindElement(locator);
            return element.Displayed ? element : null;
        })!;
    }
}

// Tests/LoginTests.cs (trích hàm bị sai quy ước)
[SetUp]
public void SetUp()
{
    // ... khởi tạo driver ...
    driver.Navigate().GoToUrl("https://www.saucedemo.com/");
    loginPage = new LoginPage(driver);
}

[Test]
public void MoTrangChu_HienThiTieuDeSwagLabs()
{
    TestContext.Out.WriteLine(driver.Title);
    Assert.That(driver.Title, Is.EqualTo("Swag Labs"));
    Assert.That(loginPage.Url, Does.StartWith("https://www.saucedemo.com"));
}
```
*(Bản nguyên văn đầy đủ của `Pages/BasePage.cs`, `Pages/LoginPage.cs`, `Pages/InventoryPage.cs` và `Tests/LoginTests.cs` từ AI đã lưu kèm ảnh đối chiếu.)*

**3. Chỉ ra chỗ AI sai / chưa đúng quy ước & các tiêu chí đã kiểm:**
1. **Rò rỉ `driver` trực tiếp trong test (`MoTrangChu_HienThiTieuDeSwagLabs`):** AI đã bọc `BasePage.Url` để test gọi `loginPage.Url`, nhưng lại không bọc `Title` mà gọi thẳng `driver.Title` trong test — vi phạm đóng gói POM và thiếu nhất quán.
2. **Chưa đóng gói điều hướng mở trang vào Page Object:** `SetUp()` của AI vẫn gọi `driver.Navigate().GoToUrl(...)` thay vì đưa vào phương thức `loginPage.MoTrang(...)` (kèm chờ ô đăng nhập sẵn sàng).
3. **`BasePage.Tim(By)` thiếu kiểm tra `element.Enabled` và hardcode timeout 10s:** Chỉ kiểm `element.Displayed` (chưa kiểm trạng thái `Enabled` trước khi click/nhập) và không cho truyền `timeoutSeconds` qua constructor để mở rộng ở Lab 5.
- **Các tiêu chí đã kiểm và AI làm đúng:** namespace khớp thư mục (`SauceDemo.Tests.Pages` / `SauceDemo.Tests.Tests`), `BasePage` `abstract`, locator `private readonly By`, không còn `By` trong `Tests/LoginTests.cs`, không `Assert` trong Page, không trả `IWebElement`, không dùng `Thread.Sleep`.

## Lab 5 — Framework, Config & Data-Driven Testing
- Chi tiết cấu hình, đa trình duyệt, `BaseTest`, Data-Driven và nguyên văn prompt + JSON AI sinh ở Phần E xem tại [docs/lab5.md](docs/lab5.md).
- Minh chứng chạy Chrome (`16/16 PASS`): [browser-chrome.png](screenshots/lab5/browser-chrome.png).
- Minh chứng hội thoại AI Phần E: [part-e-ai.png](screenshots/lab5/part-e-ai.png).
- **Tóm tắt thẩm định Phần E (10 bộ JSON từ AI):** Loại bỏ/không dùng trực tiếp bộ #2 (`performance_glitch_user` bị timeout `3s` của `DaHienThi()` làm rớt giả dù `ThanhCong: true`) và bộ #8 (`""`/`""` kiểm trùng nhánh `"Username is required"` với bộ #6, dễ trùng tên ca test nếu thiếu chỉ số `i:00`, đồng thời bổ sung ca biên ký tự đặc biệt và mật khẩu 256 ký tự vào `Data/users.json`).

## Lab 6 — Chạy chọn lọc, Ghi log, Báo cáo & Chạy song song
- Chi tiết kết quả lọc `[Category]`, trích xuất log thực tế (PASS & FAIL), hướng dẫn xuất báo cáo `.trx` + HTML/Excel/PDF, bảng so sánh tuần tự vs song song và toàn bộ Phần E xem tại [docs/lab6.md](docs/lab6.md).
- **Chạy song song & Thread-safety:** `ParallelScope.Fixtures` + `LevelOfParallelism(4)` trong `Tests/AssemblyInfo.cs` rút tổng thời gian chạy 16 test từ **`~82.04s`** (tuần tự, 1 luồng) xuống **`47.31s`** (song song 4 luồng, nhanh hơn ~42%, `16/16 PASS`). An toàn đa luồng nhờ `Driver`/`Config`/`LoginPage` là instance field riêng cho từng fixture trong `BaseTest` (không có `static IWebDriver`), cấu hình/dữ liệu JSON chỉ đọc, và `TestReportCollector` dùng `ConcurrentBag` + khóa `ExportLock`.
- Minh chứng hội thoại AI Phần E: [part-e-ai.png](screenshots/lab6/part-e-ai.png).
- **Tóm tắt thẩm định Phần E (12 ca `PW01`–`PW12` từ AI):** Loại `PW11` (SQL injection không phù hợp vì SauceDemo xác thực tĩnh phía client, chỉ lặp nhánh sai mật khẩu), loại nhóm trùng lớp tương đương `PW07`/`PW08`/`PW09` (không có quy tắc độ dài mật khẩu), và chỉ ra thiếu sót của AI khi bỏ quên `Assert.That(inventory.DaHienThi(), Is.False)` trên các ca lỗi `PW02`–`PW12`.

## Lab 7 — Khai thác AI chuyên sâu trong quy trình kiểm thử
- Chi tiết nguyên văn prompt, bảng đầu ra AI, bảng phân loại `GIỮ / BỎ / SỬA` (Phần B), checklist thẩm định 6 điểm (Phần C), quy trình debug có che dữ liệu nhạy cảm (Phần D) và phân tích 4 lỗi/thiếu sót thật của AI (Phần E) xem tại [docs/lab7.md](docs/lab7.md).
- Minh chứng hội thoại AI: [part-a-ai.png](screenshots/lab7/part-a-ai.png), [part-c-ai.png](screenshots/lab7/part-c-ai.png), [part-d-ai.png](screenshots/lab7/part-d-ai.png).
- Minh chứng Debug Phần D (trước & sau khi sửa): [part-d-before-fail.png](screenshots/lab7/part-d-before-fail.png), [part-d-after-pass.png](screenshots/lab7/part-d-after-pass.png).
- **Kết quả kiểm chứng sau hoàn thiện Lab 7:** `dotnet build` (`0` cảnh báo, `0` lỗi), `CartAndCheckoutTests` **7/7 PASS** (`22s`), toàn bộ suite song song **23/23 PASS** (`1m 7s`).
