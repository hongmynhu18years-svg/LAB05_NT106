# Lab 05 - Bài 2: Ứng dụng Đọc Email (IMAP) trong C#

## 1. Giới thiệu
Ứng dụng Windows Forms (C#) cho phép người dùng đăng nhập vào tài khoản Gmail thông qua giao thức **IMAP (SSL/TLS)** để thống kê số lượng thư và hiển thị danh sách các email mới nhất trong hộp thư đến (`Inbox`).

## 2. Công nghệ & Thư viện sử dụng
- **Ngôn ngữ & Framework:** C#, Windows Forms (.NET)
- **Thư viện:** `MailKit` (`MailKit.Net.Imap`, `MailKit.Search`)
- **Cấu hình kết nối Gmail IMAP:**
  - Host: `imap.gmail.com`
  - Port: `993`
  - Bảo mật: `SSL/TLS` (`true`)

## 3. Chức năng chính
- Đăng nhập bằng địa chỉ Gmail và **App Password** (16 ký tự).
- Thống kê tổng số email (`Total`) và số lượng email chưa đọc (`Recent`) trong `Inbox`.
- Tải và hiển thị danh sách 20 email mới nhất lên `ListView` gồm các thông tin: **Tiêu đề (Subject)**, **Người gửi (From)** và **Thời gian nhận (Date)**.
- Xử lý bất đồng bộ (`async/await`) giúp giao diện không bị đơ trong quá trình kết nối và tải dữ liệu từ Mail Server.

## 4. Hướng dẫn chạy chương trình
1. Mở solution trong **Visual Studio**.
2. Cài đặt gói NuGet **`MailKit`** (nếu chưa có).
3. Bật xác minh 2 bước cho tài khoản Google và tạo **App Password** tại `https://myaccount.google.com/apppasswords`.
4. Nhấn **Start (`F5`)**, nhập Email cùng App Password và bấm **LOGIN**.

