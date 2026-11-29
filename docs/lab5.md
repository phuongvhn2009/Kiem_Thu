# Lab 5 — Xây dựng framework: Cấu trúc, Cấu hình & Data-Driven Testing

## Phần A — Tầng Config
- Thư mục `SauceDemo.Tests/Config/` gồm:
  - `appsettings.json` (7 tham số: `BaseUrl`, `LabBaseUrl`, `Browser`, `TimeoutSeconds`, `Headless`, `WindowWidth`, `WindowHeight`).
  - `TestConfig.cs` (khớp tên khóa JSON).
  - `ConfigReader.cs` (dùng `AppContext.BaseDirectory`, `Microsoft.Extensions.Configuration.Json` + `Binder`, kiểm tra hợp lệ cấu hình).
- Đã khai báo `CopyToOutputDirectory="Always"` trong `SauceDemo.Tests.csproj` và loại bỏ toàn bộ URL viết cứng khỏi mã nguồn `.cs` (`0` kết quả).

## Phần B — DriverFactory đa trình duyệt
- `Core/DriverFactory.cs` có `Create(TestConfig)` trả về `IWebDriver`, hỗ trợ **Chrome**, **Firefox**, **Edge**; đọc `Headless` và kích thước cửa sổ từ cấu hình cho mọi trình duyệt; ném `ArgumentException` nêu rõ tên trình duyệt sai nếu không hỗ trợ.
- Kết quả chạy kiểm chứng từ cùng một mã nguồn C# (chỉ đổi `"Browser"` trong `appsettings.json`):
  - **Chrome (`158.0.8127.88` headless):** `16/16 PASS` (`1.39 min`) — ảnh chụp: [browser-chrome.png](../screenshots/lab5/browser-chrome.png).
  - **Firefox (`160.0` headless):** `16/16 PASS` (`3.43 min`) trong lần chạy kiểm chứng.

## Phần C — BaseTest & ScreenshotHelper
- `Core/BaseTest.cs` (`abstract`) gom `[SetUp]` (đọc config → tạo driver → mở `BaseUrl`) và `[TearDown]` bọc `try/finally` (chụp ảnh lỗi qua `Utilities/ScreenshotHelper.cs` không ngăn `Quit()`/`Dispose()`).
- Tất cả test fixture trong `Tests/` kế thừa `BaseTest`; không còn `[SetUp]`, `[TearDown]`, `new ChromeDriver()` trong file test.

## Phần D — Data-Driven Testing
- `Data/users.json` gồm 8 bộ dữ liệu theo schema `Username`, `Password`, `ThanhCong`, `GhiChu` (gồm ca hợp lệ, tài khoản khóa, sai mật khẩu và 5 ca biên: rỗng user, rỗng password, khoảng trắng thừa, `' OR 1=1 --`, mật khẩu 256 ký tự).
- `Tests/LoginTests.cs` dùng `[TestCaseSource(nameof(DanhSachTaiKhoan))]` với nguồn `static IEnumerable<TestCaseData>` và `.SetName($"DangNhap_{i:00}_{nhan}")` duy nhất.
- `InventoryPage.DaHienThi()` đã sửa dùng `FindElements` với timeout tối đa `3s` và bắt `WebDriverTimeoutException` trả về `false` cho ca nghịch.

## Phần E — Thẩm định dữ liệu AI sinh

### 1. Prompt đã dùng
```text
Tôi đang làm kiểm thử Data-Driven cho form đăng nhập trang https://www.saucedemo.com/ bằng C# + NUnit + Selenium.
File SauceDemo.Tests/Data/users.json của tôi dùng chính xác schema sau:
[
  {
    "Username": "string",
    "Password": "string",
    "ThanhCong": true/false,
    "GhiChu": "string"
  }
]

Hãy sinh đúng 10 bộ dữ liệu test (bao gồm ca hợp lệ, ca lỗi, ca biên) cho form đăng nhập SauceDemo dưới dạng mảng JSON khớp chính xác 4 khóa: Username, Password, ThanhCong, GhiChu.
```

### 2. Toàn bộ kết quả AI (Claude) trả về
Ảnh chụp: [part-e-ai.png](../screenshots/lab5/part-e-ai.png)

```json
[
  {
    "Username": "standard_user",
    "Password": "secret_sauce",
    "ThanhCong": true,
    "GhiChu": "Hợp lệ: tài khoản chuẩn"
  },
  {
    "Username": "performance_glitch_user",
    "Password": "secret_sauce",
    "ThanhCong": true,
    "GhiChu": "Hợp lệ: tài khoản tải trang chậm"
  },
  {
    "Username": "locked_out_user",
    "Password": "secret_sauce",
    "ThanhCong": false,
    "GhiChu": "Lỗi: tài khoản bị khóa"
  },
  {
    "Username": "standard_user",
    "Password": "wrong_password",
    "ThanhCong": false,
    "GhiChu": "Lỗi: sai mật khẩu"
  },
  {
    "Username": "unknown_user",
    "Password": "secret_sauce",
    "ThanhCong": false,
    "GhiChu": "Lỗi: tài khoản không tồn tại"
  },
  {
    "Username": "",
    "Password": "secret_sauce",
    "ThanhCong": false,
    "GhiChu": "Biên: bỏ trống Username"
  },
  {
    "Username": "standard_user",
    "Password": "",
    "ThanhCong": false,
    "GhiChu": "Biên: bỏ trống Password"
  },
  {
    "Username": "",
    "Password": "",
    "ThanhCong": false,
    "GhiChu": "Biên: bỏ trống cả hai ô"
  },
  {
    "Username": " standard_user ",
    "Password": "secret_sauce",
    "ThanhCong": false,
    "GhiChu": "Biên: Username có khoảng trắng đầu và cuối"
  },
  {
    "Username": "standard_user",
    "Password": "SECRET_SAUCE",
    "ThanhCong": false,
    "GhiChu": "Biên: mật khẩu viết hoa toàn bộ"
  }
]
```

### 3. Thẩm định — 2 bộ dữ liệu có vấn đề / không dùng trực tiếp được
1. **Bộ #2 (`performance_glitch_user` / `secret_sauce` / `ThanhCong: true`):** Theo hướng dẫn Lab 5, `InventoryPage.DaHienThi()` hạ timeout xuống `3s` để các ca nghịch không chờ quá lâu. Tài khoản `performance_glitch_user` cố tình trì hoãn `~5s` sau khi bấm Login mới chuyển sang `/inventory.html`, nên `DaHienThi()` hết `3s` sẽ trả về `false` và gây **rớt giả (false negative)** dù kỳ vọng là `true` (đồng thời làm chậm cả suite).
2. **Bộ #8 (`Username: ""` / `Password: ""` / `ThanhCong: false`):** SauceDemo kiểm tra ô `Username` trước rồi báo ngay `"Epic sadface: Username is required"` mà không kiểm tra `Password`, nên bộ #8 **trùng hoàn toàn nhánh nghiệp vụ với bộ #6** (`""` / `"secret_sauce"`). Ngoài ra, 2 bộ cùng `Username` rỗng dễ gây trùng tên ca test trong NUnit nếu quên đánh chỉ số `i:00`, trong khi bộ 10 ca lại thiếu ca biên ký tự đặc biệt (`' OR 1=1 --`) và chuỗi rất dài (256 ký tự).
