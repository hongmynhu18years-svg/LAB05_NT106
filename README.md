
## 📩 BÀI 3 –  Viết ứng dụng cho phép đọc mail (POP)

### 🖼️ Giao diện chương trình

**Giao diện đọc email bằng giao thức POP3**

<p align="center">
<img width="819" height="500" alt="Ảnh nền bài 3" src="https://github.com/user-attachments/assets/53a07c3c-2b19-44dd-b8ef-e743026fa3aa" />
</p>

### 🎯 Nội dung thực hành

- Xây dựng ứng dụng **C# Windows Forms** đọc thư điện tử bằng giao thức **POP3**.
- Sử dụng thư viện `MailKit` và `MimeKit` để kết nối, xác thực và truy xuất email từ Gmail Server.
- Đăng nhập bằng địa chỉ Gmail và App Password, sử dụng kết nối bảo mật **SSL/TLS** qua cổng **995**.
- Hiển thị tổng số email và tải tối đa 20 email trong mỗi lần đăng nhập.
- Hiển thị tiêu đề, người gửi và thời gian gửi trên `ListView`.
- Hỗ trợ đọc nội dung chi tiết email, ẩn/hiện mật khẩu và xử lý lỗi phát sinh.

### 🛠️ Cách thức thực hiện

**1. Khởi tạo giao diện (`Bai03`)**

- Khởi tạo Windows Forms bằng `InitializeComponent()`.
- Sử dụng `txtEmail` và `txtPassword` để nhập thông tin đăng nhập.
- Sử dụng `btnLogin` để kết nối và tải email, `chkPassword` để ẩn/hiện mật khẩu.
- Sử dụng `lblTotal`, `lblLoaded` và `lblStatus` để hiển thị số lượng email và trạng thái kết nối.
- Sử dụng `lvEmails` để hiển thị danh sách email với ba cột: Email, From và Thời gian.
- Thiết lập `View = Details`, `FullRowSelect = true`, `GridLines = true` và `MultiSelect = false`.
- Sử dụng `OwnerDraw` và `DrawColumnHeader` để tùy chỉnh màu tiêu đề ListView.

**2. Xử lý sự kiện đăng nhập (`btnLogin_Click()`)**

- Tiếp nhận sự kiện khi người dùng nhấn **LOGIN**.
- Lấy Email và App Password bằng `Trim()` và `Replace()` để loại bỏ khoảng trắng thừa.
- Kiểm tra thông tin đầu vào bằng `string.IsNullOrWhiteSpace()`.
- Thông báo nếu người dùng chưa nhập đầy đủ thông tin.
- Tạm thời vô hiệu hóa các Control, xóa danh sách email cũ và đặt lại trạng thái.
- Sử dụng `async` và `await` để thực hiện các thao tác mạng bất đồng bộ.

**3. Kết nối và xác thực với POP3 Server**

- Khởi tạo đối tượng `Pop3Client` từ thư viện `MailKit.Net.Pop3`.
- Sử dụng `ConnectAsync()` để kết nối đến `pop.gmail.com` qua cổng `995`.
- Sử dụng `SecureSocketOptions.SslOnConnect` để bảo mật kết nối.
- Gọi `AuthenticateAsync(email, password)` để xác thực tài khoản.
- Nếu xác thực thành công, tiếp tục truy xuất email; ngược lại, hiển thị thông báo lỗi.

**4. Truy xuất và hiển thị danh sách email**

- Sử dụng `client.Count` để xác định tổng số email trong phiên kết nối.
- Sử dụng `Math.Min(total, MaxEmails)` để giới hạn tải tối đa 20 email.
- Sử dụng vòng lặp `for` và `GetMessageAsync(i)` để truy xuất từng email từ cuối danh sách POP3.
- Trích xuất tiêu đề (`Subject`), người gửi (`From`) và thời gian gửi (`Date`) từ đối tượng `MimeMessage`.
- Hiển thị tiêu đề mặc định nếu email không có tiêu đề và định dạng thời gian theo mẫu `dd/MM/yyyy HH:mm`.
- Tạo `ListViewItem`, lưu đối tượng email bằng `item.Tag = message` và thêm vào `lvEmails`.
- Cập nhật số lượng email đã tải và gọi `DisconnectAsync(true)` để ngắt kết nối.

**5. Xử lý chức năng ẩn/hiện mật khẩu (`chkPassword_CheckedChanged()`)**

- Kiểm tra trạng thái của CheckBox `chkPassword`.
- Thay đổi thuộc tính `txtPassword.UseSystemPasswordChar = !chkPassword.Checked`.
- Hiển thị mật khẩu khi tích chọn và che mật khẩu khi bỏ tích.

**6. Đọc nội dung chi tiết email (`lvEmails_DoubleClick()`)**

- Tiếp nhận sự kiện khi người dùng nhấn đúp chuột vào email.
- Kiểm tra email được chọn và truy xuất đối tượng `MimeMessage` từ thuộc tính `Tag`.
- Lấy nội dung bằng `message.TextBody` hoặc `message.HtmlBody`.
- Khởi tạo Form mới để hiển thị người gửi, người nhận, tiêu đề, thời gian và nội dung email.
- Thiết lập TextBox ở chế độ `Multiline`, `ReadOnly` và hỗ trợ thanh cuộn.
- Sử dụng `ShowDialog()` để mở cửa sổ đọc email.

**7. Hiển thị trạng thái và xử lý lỗi**

- Cập nhật số lượng email thông qua `lblTotal` và `lblLoaded`.
- Thay đổi màu sắc của `lblStatus` theo trạng thái:
  - Xanh tím: đang kết nối.
  - Xanh lá: tải email thành công.
  - Đỏ: thao tác thất bại.
- Sử dụng `MessageBox.Show()` để thông báo kết quả hoặc lỗi.
- Sử dụng `try-catch-finally` để xử lý ngoại lệ và `using` để giải phóng tài nguyên.
- Khôi phục trạng thái các Control và xóa mật khẩu bằng `txtPassword.Clear()`.

### 📡 Giao thức trao đổi dữ liệu

**Thông số kết nối:**

| Thành phần | Giá trị |
|---|---|
| Giao thức | POP3 |
| Server | `pop.gmail.com` |
| Port | `995` |
| Bảo mật | SSL/TLS |
| Xác thực | Gmail và App Password |
| Giới hạn tải | 20 email |

**Các phương thức chính:**

| Thành phần | Chức năng |
|---|---|
| `Pop3Client` | Quản lý kết nối POP3 |
| `ConnectAsync()` | Kết nối với Mail Server |
| `AuthenticateAsync()` | Xác thực tài khoản |
| `client.Count` | Xác định tổng số email |
| `GetMessageAsync()` | Truy xuất email |
| `MimeMessage` | Xử lý thông tin và nội dung email |
| `ListView` | Hiển thị danh sách email |
| `DisconnectAsync()` | Ngắt kết nối với Server |

**Các lệnh POP3 cơ bản:**

| Lệnh | Chức năng |
|---|---|
| `USER` | Cung cấp tên tài khoản |
| `PASS` | Cung cấp mật khẩu |
| `STAT` | Lấy số lượng và tổng kích thước email |
| `LIST` | Liệt kê thông tin email |
| `RETR` | Truy xuất nội dung email |
| `QUIT` | Kết thúc phiên kết nối |
| `+OK` / `-ERR` | Phản hồi thành công hoặc thất bại |

Các lệnh POP3 được thư viện MailKit xử lý tự động tùy theo khả năng của Server.

**Quy trình xử lý:**

1. Người dùng nhập Email và App Password, sau đó nhấn **LOGIN**.
2. Chương trình kiểm tra thông tin đăng nhập.
3. Client kết nối bảo mật và xác thực với Gmail POP3 Server.
4. Xác định tổng số email và truy xuất tối đa 20 email.
5. Xử lý dữ liệu và hiển thị danh sách email trên `lvEmails`.
6. Ngắt kết nối với Server và cho phép đọc nội dung chi tiết email.

**Sơ đồ hoạt động:**

```text
Người dùng
    |
    v
Nhập Email và App Password
    |
    v
Nhấn LOGIN (btnLogin_Click)
    |
    v
Kiểm tra thông tin đăng nhập
    |
    v
Kết nối POP3 Server (SSL/TLS - 995)
    |
    v
Xác thực (AuthenticateAsync)
    |
    v
Đếm và truy xuất tối đa 20 email
    |
    v
Xử lý dữ liệu (MimeMessage)
    |
    v
Hiển thị danh sách (lvEmails)
    |
    v
Ngắt kết nối (DisconnectAsync)
    |
    v
Đọc nội dung chi tiết email
```

### ▶️ Hướng dẫn sử dụng

**1. Thiết lập tài khoản Gmail**

- Đăng nhập Gmail và chọn **Settings → See all settings → Forwarding and POP/IMAP**.
- Bật chức năng POP và chọn **Keep Gmail's copy in the Inbox**.
- Nhấn **Save Changes** để lưu thiết lập.
- Bật xác minh hai bước (2-Step Verification).
- Tạo App Password tại https://myaccount.google.com/apppasswords.

**2. Chạy chương trình**

1. Mở solution `Bai3.slnx` bằng Microsoft Visual Studio.
2. Kiểm tra môi trường **.NET 8.0** và khôi phục các NuGet Package `MailKit`, `MimeKit`.
3. Chọn project `Bai3` làm **Startup Project** nếu cần.
4. Nhấn `Ctrl + Shift + B` để Build Solution.
5. Nhấn `F5` để chạy chương trình.
6. Nhập địa chỉ Gmail và App Password.
7. Nhấn **LOGIN** để kết nối và tải danh sách email.
8. Nhấn đúp chuột vào email để xem nội dung chi tiết.
9. Tích hoặc bỏ tích **Hiện mật khẩu** để thay đổi chế độ hiển thị mật khẩu.

> [!NOTE]
> Chương trình tải tối đa 20 email trong mỗi lần đăng nhập. Tổng số email phụ thuộc vào số thư mà POP3 Server cung cấp trong phiên kết nối. Nội dung HTML được hiển thị dưới dạng văn bản nếu email không có nội dung Plain Text.

> [!IMPORTANT]
> Sử dụng App Password thay cho mật khẩu Gmail thông thường. Không công khai thông tin đăng nhập hoặc lưu App Password trực tiếp trong source code.
