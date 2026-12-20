# Lab 05 - Bài 2: Ứng dụng Đọc Email qua Giao thức IMAP (C# WinForms)

## 1. Tổng quan bài tập
Ứng dụng Windows Forms viết bằng ngôn ngữ C# thực hiện chức năng kết nối tới Email Server (ví dụ: Gmail) thông qua giao thức **IMAP (Internet Message Access Protocol)** có mã hóa **SSL/TLS**. Chương trình cho phép người dùng xác thực tài khoản, xem thống kê tổng số thư (`Total`) và số thư chưa đọc (`Recent`), đồng thời hiển thị danh sách các email mới nhất trong hộp thư đến (`Inbox`) theo thứ tự thời gian giảm dần.

## 2. Nguyên lý hoạt động & Thông số giao thức
- **Giao thức truy xuất mail:** IMAP cho phép quản lý và đọc thư trực tiếp trên Mail Server, giữ đồng bộ trạng thái thư giữa server và nhiều thiết bị khác nhau (khác với POP3 thường tải thư về máy client).
- **Thông số kết nối Gmail IMAP:**
  - **IMAP Server Host:** `imap.gmail.com`
  - **Port:** `993`
  - **Mã hóa kết nối:** `SSL/TLS` (`useSsl = true`)
- **Xác thực tài khoản:** Sử dụng địa chỉ Gmail kết hợp với **App Password** (16 ký tự) được tạo từ tài khoản Google đã bật xác minh 2 bước (2FA), thay vì dùng mật khẩu đăng nhập thông thường.

## 3. Công nghệ & Thư viện sử dụng
- **Ngôn ngữ & Nền tảng:** C#, Windows Forms Application (`.NET` / `.NET Framework` trên Visual Studio).
- **Thư viện chính:** `MailKit` (cùng `MimeKit` đi kèm):
  - `MailKit.Net.Imap` (`ImapClient`): Kết nối, xác thực và truy xuất thư mục hộp thư qua IMAP.
  - `MailKit.Search` (`SearchQuery.NotSeen`): Tìm kiếm các email chưa đọc để tính số lượng `Recent`.
  - `MailKit.FolderAccess.ReadOnly`: Mở thư mục `Inbox` ở chế độ chỉ đọc để tránh làm thay đổi trạng thái thư ngoài ý muốn khi duyệt danh sách.

## 4. Chi tiết chức năng & Luồng xử lý
1. **Kiểm tra dữ liệu đầu vào:** Kiểm tra `txtEmail` và `txtPassword` không rỗng trước khi kết nối; cảnh báo người dùng nếu thiếu thông tin.
2. **Khóa giao diện tạm thời (`SetLoadingState(true)`):** Vô hiệu hóa ô nhập và nút `LOGIN`, bật con trỏ chờ (`WaitCursor`) và xóa dữ liệu cũ trên `lvEmails` để tránh bấm trùng khi đang tải.
3. **Kết nối & xác thực IMAP bất đồng bộ (`async/await`):**
   - Kết nối tới `imap.gmail.com:993` với `SSL = true`.
   - Xác thực bằng email và App Password.
   - Mở `Inbox` với `FolderAccess.ReadOnly`.
4. **Thống kê & hiển thị danh sách email:**
   - Cập nhật `lblTotal` bằng `inbox.Count`.
   - Tìm các thư chưa đọc bằng `inbox.SearchAsync(SearchQuery.NotSeen)` để cập nhật `lblRecent`.
   - Duyệt ngược từ email mới nhất (`inbox.Count - 1`) về cũ hơn (giới hạn tối đa `MaxEmailsToLoad = 20` thư mỗi lần tải để đảm bảo tốc độ phản hồi).
   - Đưa từng dòng gồm **Subject**, **From** và **Thời gian** (`dd/MM/yyyy HH:mm:ss`) lên `ListView` (`lvEmails`), tô màu xen kẽ các dòng để dễ quan sát.
5. **Ngắt kết nối & mở khóa giao diện:** Ngắt kết nối an toàn với server (`DisconnectAsync(true)`), bắt ngoại lệ (`catch`) nếu có lỗi mạng/xác thực và khôi phục trạng thái điều khiển trong khối `finally`.

## 5. Cấu trúc file chính
- `Form1.Designer.cs`: Thiết kế giao diện WinForms (các ô nhập Email/Password, nút `LOGIN`, nhãn `Total`/`Recent`, bảng `ListView` và hiệu ứng nền vẽ bằng `Graphics` trong sự kiện `Form1_Paint`).
- `Form1.cs`: Xử lý sự kiện `btnLogin_Click`, kết nối IMAP qua `MailKit`, truy vấn thống kê và đổ dữ liệu lên `ListView`.

## 6. Hướng dẫn cài đặt và chạy thử
1. Mở solution/project trong **Visual Studio**.
2. Cài đặt gói NuGet **`MailKit`** thông qua **NuGet Package Manager** cho project.
3. Truy cập `https://myaccount.google.com/apppasswords` (đảm bảo tài khoản Google đã bật xác minh 2 bước), tạo **App Password** và lưu lại mã 16 ký tự.
4. Nhấn **Start (`F5`)** để chạy ứng dụng.
5. Nhập địa chỉ Gmail và App Password vừa tạo, nhấn **LOGIN** và quan sát số liệu `Total`, `Recent` cùng danh sách mail hiển thị.

## 7. Lưu ý bảo mật 
- **Bảo mật:** Không lưu cứng thông tin tài khoản/App Password trong source code; sau khi quay video hoặc kiểm thử xong nên thu hồi App Password đã tạo trên tài khoản Google.
