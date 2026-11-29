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
