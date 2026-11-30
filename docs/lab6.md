# Lab 6 — Chạy chọn lọc, Ghi log, Báo cáo & Chạy song song

## Phần A — Phân nhóm test bằng `[Category]`
- Các nhóm đã gắn trên fixture và test method:
  - Fixture: `Login` (`LoginTests`), `Inventory` (`InventoryTests`), `Lab` (`DynamicLoadingTests`, `AlertAndIframeTests`).
  - Method / Case: `Smoke` (`MoTrangChu_HienThiTieuDeSwagLabs`, `DangNhap_00_standard_user` qua `.SetCategory("Smoke")`, `TrangSanPham_HienThiDu6SanPhamCoTenVaGia`), `Slow` (`DynamicLoading_KhongCho_BiLoiNoSuchElementException`, `DynamicLoading_CoExplicitWait_HienThiHelloWorld`).
- Kết quả chạy lọc thực tế bằng `dotnet test`:
  - `dotnet test SauceDemo.Tests --filter "TestCategory=Smoke"` → **3/3 PASS** (`8.16s`).
  - `dotnet test SauceDemo.Tests --filter "TestCategory!=Slow"` → **15/15 PASS** (`1.19 min`).

## Phần B — Ghi log theo vòng đời trong `BaseTest`
- `Utilities/Log.cs` cung cấp `Log.Info(...)` và `Log.Error(...)`, định dạng:
  `yyyy-MM-dd HH:mm:ss.fff [LEVEL] [Txx] <message>` (ghi qua `TestContext.Progress.WriteLine` để hiện ngay khi chạy song song).
- Tích hợp hoàn toàn trong `Core/BaseTest.cs` (`[SetUp]` ghi `START`, `[TearDown]` ghi `PASS` kèm thời gian chạy + URL hiện tại, hoặc `FAIL` kèm thời gian chạy + URL + thông báo lỗi rút gọn + đường dẫn ảnh chụp màn hình). Không gọi `Log` rải rác trong `Tests/*.cs` (`0` lời gọi).
- Trích xuất log chạy thật (cả PASS và FAIL):
```text
2026-11-29 23:54:21.640 [INFO] [T14] START TrangSanPham_HienThiDu6SanPhamCoTenVaGia | Browser=Chrome | BaseUrl=https://www.saucedemo.com/
2026-11-29 23:54:23.804 [INFO] [T14] PASS TrangSanPham_HienThiDu6SanPhamCoTenVaGia (2176ms) | URL=https://www.saucedemo.com/inventory.html

2026-11-29 23:54:30.376 [INFO] [T14] START DynamicLoading_KhongCho_BiLoiNoSuchElementException | Browser=Chrome | BaseUrl=https://www.saucedemo.com/
2026-11-29 23:54:35.493 [ERROR] [T14] FAIL DynamicLoading_KhongCho_BiLoiNoSuchElementException (5068ms) | URL=https://the-internet.herokuapp.com/dynamic_loading/2 | Error=OpenQA.Selenium.NoSuchElementException : no such element: Unable to locate element: {"method":"css selector","selector":"#finish"} ... | Screenshot=...\screenshots\DynamicLoading_KhongCho_BiLoiNoSuchElementException.png
```

## Phần C — Báo cáo kiểm thử (`.trx` + HTML / Excel / PDF)
- **Cách chuẩn theo tài liệu Lab 6 (`.trx` → HTML bằng `trxlog2html`):**
  ```powershell
  dotnet test SauceDemo.Tests --logger "trx;LogFileName=ketqua.trx" --results-directory TestResults
  trxlog2html -i TestResults/ketqua.trx -o TestResults/ketqua-trx.html
  ```
  Đã chạy thực tế tạo `TestResults/ketqua.trx` (`27,217 B`) và `TestResults/ketqua-trx.html` (`10,866 B`).
- **Mở rộng trong `Utilities/` (không thêm gói NuGet ngoài):**
  - `Utilities/TestReportCollector.cs` thu thập `TestRunRecord` an toàn đa luồng (`ConcurrentBag` + `ExportLock`) từ `BaseTest.TearDown()`.
  - `Core/TestSuiteHooks.cs` (`[SetUpFixture]`) tự động xuất bộ 3 báo cáo vào thư mục `reports/` khi kết thúc suite:
    - `Utilities/HtmlReportWriter.cs` → `reports/ketqua-baocao.html`
    - `Utilities/ExcelReportWriter.cs` → `reports/ketqua-baocao.xlsx`
    - `Utilities/PdfReportWriter.cs` → `reports/ketqua-baocao.pdf`
  - Các thư mục đầu ra (`TestResults/`, `reports/`, `screenshots/` trong `bin/`) đều đã được loại trừ trong `.gitignore`.

## Phần D — Chạy song song theo Fixture & Thread-safety
- Bật song song cấp fixture trong `Tests/AssemblyInfo.cs`:
  ```csharp
  [assembly: Parallelizable(ParallelScope.Fixtures)]
  [assembly: LevelOfParallelism(4)]
  ```
- **Đối chiếu thời gian thực tế (cùng 16 test trên Chrome headless):**

| Chế độ chạy | Luồng thực thi | Kết quả | Tổng thời gian |
|---|---|---|---|
| Tuần tự (`LevelOfParallelism = 1` / chưa bật song song) | 1 luồng (`[T13]`) | `16/16 PASS` | `1.3674 phút` (`~82.04s`) |
| Song song (`ParallelScope.Fixtures`, `LevelOfParallelism = 4`) | 4 luồng (`[T14]`–`[T17]`) | `16/16 PASS` | `47.31s` (nhanh hơn `~42%`, `0` lỗi phát sinh) |

- **Giải thích vì sao framework an toàn đa luồng (thread-safe):**
  1. `Driver`, `Config`, `LoginPage` và `stopwatch` đều là **instance field** trong `BaseTest` (không có `static IWebDriver` dùng chung giữa các fixture), nên mỗi fixture chạy trên luồng riêng sở hữu hoàn toàn một phiên trình duyệt độc lập.
  2. Cấu hình (`ConfigReader.Load()`) và dữ liệu JSON (`UserDataReader.LoadAll()`) chỉ đọc, không ghi đè trạng thái tĩnh trong quá trình chạy.
  3. `TestReportCollector` dùng `ConcurrentBag<TestRunRecord>` khi các luồng ghi kết quả song song và khóa `lock (ExportLock)` khi xuất file cuối suite; `Log` chỉ gọi `TestContext.Progress.WriteLine` không chia sẻ biến tĩnh có thể thay đổi.

## Phần E — Thẩm định bộ ca kiểm thử ô Password do AI đề xuất

### 1. Prompt đã dùng
```text
Tôi đang kiểm thử tự động trang đăng nhập https://www.saucedemo.com/ bằng C#, NUnit 4.3.2 (dùng Assert.That) và Selenium WebDriver.
Framework của tôi đã có sẵn LoginPage.DangNhap(string tk, string mk) trả về InventoryPage, InventoryPage.DaHienThi() trả về bool, và LoginPage.LayThongBaoLoi() trả về chuỗi thông báo lỗi.

Hãy liệt kê các ca kiểm thử (gồm ca hợp lệ, ca lỗi và ca biên) kèm câu Assert dạng NUnit (Assert.That(...)) riêng cho ô nhập Password trên form đăng nhập của SauceDemo (tài khoản mẫu hợp lệ: standard_user / secret_sauce).
```

### 2. Toàn bộ kết quả AI (Claude Sonnet 5.5) trả về
Ảnh chụp: [part-e-ai.png](../screenshots/lab6/part-e-ai.png)

Quy ước AI dùng:
```csharp
const string SaiThongTin = "Epic sadface: Username and password do not match any user in this service";
const string ThieuMatKhau = "Epic sadface: Password is required";
var inventory = login.DangNhap("standard_user", matKhau);
```

| Mã | Nhóm | Kịch bản | Password | Câu Assert AI đề xuất |
|---|---|---|---|---|
| PW01 | Hợp lệ | Mật khẩu đúng | `"secret_sauce"` | `Assert.That(inventory.DaHienThi(), Is.True);` |
| PW02 | Lỗi | Sai mật khẩu | `"wrong_password"` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(SaiThongTin));` |
| PW03 | Lỗi | Bỏ trống | `""` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(ThieuMatKhau));` |
| PW04 | Biên | Chỉ có khoảng trắng | `" "` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(SaiThongTin));` |
| PW05 | Biên | Khoảng trắng đầu và cuối | `" secret_sauce "` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(SaiThongTin));` |
| PW06 | Biên | Viết hoa toàn bộ | `"SECRET_SAUCE"` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(SaiThongTin));` |
| PW07 | Biên | Thiếu ký tự cuối | `"secret_sauc"` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(SaiThongTin));` |
| PW08 | Biên | Thừa một ký tự | `"secret_sauce1"` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(SaiThongTin));` |
| PW09 | Biên | Một ký tự | `"a"` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(SaiThongTin));` |
| PW10 | Biên | Chuỗi rất dài | `new string('a', 256)` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(SaiThongTin));` |
| PW11 | Lỗi | Chuỗi giống SQL injection | `"' OR '1'='1"` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(SaiThongTin));` |
| PW12 | Biên | Ký tự Unicode | `"mật_khẩu"` | `Assert.That(login.LayThongBaoLoi(), Is.EqualTo(SaiThongTin));` |

Lưu ý AI kèm theo: các kết quả chưa chạy thử; kiểm tra `type="password"` cần thêm method mới vào `LoginPage`; `PW11` chỉ xác nhận không đăng nhập được, không chứng minh an toàn trước SQL injection.

### 3. Tự thẩm định — Các ca thừa / không phù hợp / thiếu sót cần bỏ hoặc sửa
1. **Loại `PW11` (`"' OR '1'='1"`):** SauceDemo xác thực tĩnh phía client (không kết nối CSDL SQL), nên ca "SQL injection" không kiểm tra được rủi ro bảo mật thực tế mà chỉ đi lại đúng nhánh sai mật khẩu giống `PW02` (chính AI cũng ghi chú ca này không chứng minh an toàn SQLi).
2. **Loại nhóm trùng lớp tương đương `PW07` (`"secret_sauc"`), `PW08` (`"secret_sauce1"`), `PW09` (`"a"`):** Form đăng nhập SauceDemo không có quy tắc độ dài tối thiểu/tối đa cho mật khẩu (chỉ so khớp chính xác chuỗi `"secret_sauce"`). Ba ca này thuộc cùng một lớp tương đương "mật khẩu khác chuỗi chuẩn" với `PW02`, chỉ làm tăng thêm ~15s thời gian chạy trình duyệt Selenium mà không tăng độ phủ hành vi.
3. **Sửa Assert cho các ca lỗi `PW02`–`PW12`:** AI nhận biến `var inventory = login.DangNhap(...)` nhưng ở tất cả các ca lỗi lại **bỏ quên** kiểm tra `Assert.That(inventory.DaHienThi(), Is.False)` (chỉ kiểm tra chuỗi lỗi), làm biến `inventory` bị dư và không khẳng định người dùng chưa lọt vào trang `/inventory.html`. Riêng gợi ý kiểm tra `type="password"` cũng không thể chạy trực tiếp với framework hiện có nếu chưa bổ sung phương thức đọc thuộc tính HTML trong `LoginPage`.
