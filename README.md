## 📧 BÀI 6 – ỨNG DỤNG EMAIL CLIENT (IMAP & SMTP)

### 🖼️ Giao diện chương trình

**Giao diện chính – Đăng nhập và quản lý email**

<p align="center">

<img width="851" height="593" alt="Ảnh nền Bài 6" src="https://github.com/user-attachments/assets/b41941d4-fdcc-4591-9a11-6f973f273943" />

</p>

**Giao diện đọc nội dung email**

<p align="center">

<img width="710" height="498" alt="Read Email" src="https://github.com/user-attachments/assets/ccf8269a-5987-46e6-a9df-0500fd389a56" />

</p>

**Giao diện soạn, gửi và trả lời email**

<p align="center">

<img width="815" height="613" alt="Send Email" src="https://github.com/user-attachments/assets/6ca1ea04-e6e6-40ed-80d9-0eb7cd9403f1" />

</p>

### 🎯 Nội dung thực hành

- Xây dựng ứng dụng **C# Windows Forms** sử dụng thư viện **MailKit** và **MimeKit** để giao tiếp với Email Server.
- Sử dụng giao thức **IMAP** để đăng nhập, nhận và đọc email.
- Sử dụng giao thức **SMTP** để gửi và trả lời email.
- Hỗ trợ gửi email tiếng Việt, nội dung HTML và tệp đính kèm.
- Hỗ trợ làm mới danh sách email, hiện/ẩn mật khẩu và đăng xuất.
- Sử dụng `async/await` để hạn chế tình trạng treo giao diện.
- Kiểm tra tính hợp lệ của dữ liệu và xử lý lỗi kết nối.

### 🛠️ Cách thức thực hiện

**1. Khởi tạo giao diện (`Bai06`)**

- Khởi tạo Windows Forms bằng `InitializeComponent()`.
- Sử dụng `txtEmail` và `txtPassword` để nhập thông tin đăng nhập.
- Sử dụng `chkPassword` để hiện hoặc ẩn mật khẩu.
- Sử dụng `txtImapHost`, `nudImapPort`, `txtSmtpHost` và `nudSmtpPort` để cấu hình Email Server.
- Sử dụng `lvEmails` để hiển thị danh sách email.
- Sử dụng `UpdateControls()` để quản lý trạng thái các Control.
- Sử dụng `SetStatus()` để cập nhật trạng thái hoạt động.

**2. Đăng nhập và kết nối IMAP (`btnLogin_Click()`)**

- Đọc và kiểm tra thông tin đăng nhập từ giao diện.
- Kiểm tra định dạng email bằng `MailboxAddress.TryParse()`.
- Khởi tạo `ImapClient` để kết nối IMAP Server.
- Sử dụng `ConnectAsync()` kết hợp với `SecureSocketOptions.SslOnConnect` để bảo mật kết nối.
- Sử dụng `AuthenticateAsync()` để xác thực tài khoản bằng Email và App Password.
- Mở hộp thư đến bằng `Inbox.OpenAsync(FolderAccess.ReadOnly)`.
- Gọi `LoadEmailsAsync()` để tải danh sách email.

**3. Tải và cập nhật danh sách email (`LoadEmailsAsync()`)**

- Sử dụng `NoOpAsync()` để cập nhật trạng thái hộp thư.
- Lấy tổng số email thông qua `Inbox.Count`.
- Giới hạn tải tối đa 50 email cuối trong hộp thư đến.
- Sử dụng `FetchAsync()` để lấy thông tin tóm tắt gồm `UniqueId` và `Envelope`.
- Sắp xếp các email đã tải theo thời gian giảm dần.
- Hiển thị STT, người gửi, tiêu đề và thời gian trong `ListView`.
- Lưu `UniqueId` của email vào `ListViewItem.Tag`.
- Cập nhật tổng số thư (`Total`) và số thư đã tải (`Loaded`).
- Nút **REFRESH** gọi lại `LoadEmailsAsync()` để làm mới danh sách.

**4. Đọc và trả lời email (`ReadMailForm`)**

- Khi người dùng nhấn đúp vào email, chương trình gọi `GetSelectedEmailAsync()` để lấy UID của thư được chọn.
- Sử dụng `GetMessageAsync()` để tải nội dung email từ IMAP Server.
- Hiển thị người gửi, người nhận, tiêu đề, thời gian, tên tệp đính kèm và nội dung email.
- Thiết lập `ReadOnly = true` cho các ô thông tin thư đã nhận.
- Khi nhấn **REPLY**, chương trình mở `SendMailForm` với thông tin email gốc.
- Tự động điền địa chỉ trả lời, thêm tiền tố `Re:` nếu cần và trích dẫn nội dung thư ban đầu.
- Nhấn **ĐÓNG** để quay về giao diện chính.

**5. Soạn và gửi email (`SendMailForm`)**

- Sử dụng `txtFrom`, `txtName`, `txtTo`, `txtSubject` và `rtbContent` để nhập thông tin email.
- Sử dụng `chkHtml` để lựa chọn định dạng văn bản hoặc HTML.
- Sử dụng `OpenFileDialog` khi nhấn **Browse** để chọn tệp đính kèm.
- Hiển thị các tệp đã chọn trong `lstAttachments`.
- Sử dụng nút **Remove** để loại bỏ tệp khỏi danh sách đính kèm.
- Kiểm tra địa chỉ người nhận, tiêu đề, nội dung và tệp đính kèm.
- Sử dụng `MimeMessage` và `BodyBuilder` để xây dựng email.
- Sử dụng `TextBody` hoặc `HtmlBody` để thiết lập nội dung thư.
- Sử dụng `SmtpClient.ConnectAsync()` và `AuthenticateAsync()` để kết nối và xác thực SMTP Server.
- Gọi `SendAsync()` để gửi email.
- Sử dụng `DisconnectAsync()` để ngắt kết nối SMTP.
- Khi trả lời email, sử dụng `InReplyTo` và `References` để liên kết với thư gốc.
- Nhấn **CANCEL** để đóng Form mà không gửi email.

**6. Đăng xuất và xử lý lỗi**

- Nút **LOGOUT** gọi `CloseSessionAsync()` để ngắt kết nối IMAP và giải phóng tài nguyên.
- Xóa thông tin xác thực trong phiên làm việc và danh sách email.
- Đặt lại `Total`, `Loaded` và trạng thái giao diện.
- Sử dụng `try-catch-finally` để xử lý các lỗi phát sinh.
- Sử dụng `MessageBox.Show()` để hiển thị thông báo.
- Sử dụng `lblStatus` để hiển thị trạng thái đang kết nối, thành công hoặc thất bại.
- Sử dụng `isLoggedIn` và `isBusy` để kiểm soát các thao tác trong quá trình xử lý.

### 📡 Giao thức trao đổi dữ liệu

| Thành phần | Chức năng |
|---|---|
| `IMAP` | Truy xuất danh sách và nội dung email |
| `SMTP` | Gửi email mới và trả lời email |
| `SSL/TLS` | Mã hóa kết nối với Email Server |
| `MailKit` | Kết nối, xác thực, gửi và nhận email |
| `MimeKit` | Xây dựng và đọc nội dung thư MIME |
| `ImapClient` | Quản lý kết nối IMAP |
| `SmtpClient` | Quản lý kết nối SMTP |
| `MimeMessage` | Biểu diễn thông tin và nội dung email |
| `BodyBuilder` | Xây dựng nội dung văn bản, HTML và tệp đính kèm |
| `UniqueId` | Xác định email trong hộp thư |

**Thông số cấu hình Email Server:**

| Giao thức | Server | Port | Bảo mật |
|---|---|---|---|
| IMAP | `imap.gmail.com` | `993` | SSL/TLS |
| SMTP | `smtp.gmail.com` | `465` | SSL/TLS |

**Quy trình xử lý:**

1. Người dùng nhập thông tin tài khoản và cấu hình Server.
2. Chương trình kiểm tra tính hợp lệ của dữ liệu đầu vào.
3. Client kết nối và xác thực với IMAP Server.
4. Truy xuất và hiển thị danh sách email trong hộp thư đến.
5. Người dùng lựa chọn đọc, gửi, trả lời hoặc làm mới email.
6. Khi gửi thư, Client kết nối SMTP Server để chuyển thư.
7. Hiển thị kết quả và trạng thái hoạt động.
8. Ngắt kết nối IMAP khi người dùng đăng xuất.

**Sơ đồ hoạt động:**

```text
Người dùng
    |
    v
Đăng nhập (Bai06)
    |
    v
Kết nối và xác thực IMAP Server
    |
    v
Tải danh sách email (Inbox)
    |
    v
Hiển thị danh sách email (ListView)
    |
    +-------> REFRESH
    |             |
    |             v
    |        Cập nhật Inbox
    |
    +-------> Đọc email (ReadMailForm)
    |             |
    |             v
    |           REPLY -----------+
    |                            |
    +-------> GỬI MAIL / REPLY --+
    |                            |
    |                            v
    |                       SendMailForm
    |                            |
    |                            v
    |                  MimeMessage / BodyBuilder
    |                            |
    |                            v
    |                        SMTP Server
    |                            |
    |                            v
    |                         Người nhận
    |
    +-------> LOGOUT
                  |
                  v
           Ngắt kết nối IMAP
```

### ▶️ Hướng dẫn sử dụng

1. Clone repository và mở solution `Bai6.slnx` bằng Microsoft Visual Studio.
2. Khôi phục các thư viện NuGet và chọn project `Bai6` làm **Startup Project**.
3. Nhấn `Ctrl + Shift + B` để Build Solution.
4. Nhấn `F5` để chạy chương trình.
5. Nhập Email, App Password và thông số IMAP/SMTP Server.
6. Nhấn **LOGIN** để đăng nhập và tải danh sách email.
7. Nhấn đúp chuột vào email để đọc nội dung.
8. Nhấn **GỬI MAIL** để soạn và gửi email mới.
9. Nhấn **Browse** để chọn tệp đính kèm hoặc tích chọn HTML để gửi email có định dạng.
10. Nhấn **REPLY** để trả lời email đã nhận.
11. Nhấn **REFRESH** để cập nhật danh sách email.
12. Nhấn **LOGOUT** để kết thúc phiên làm việc.

> [!NOTE]
> Chương trình yêu cầu kết nối Internet và tài khoản Gmail hỗ trợ App Password. Không lưu App Password hoặc thông tin xác thực cá nhân trong mã nguồn đưa lên GitHub.
> Chương trình tải tối đa 50 email từ hộp thư đến.
> Form đọc email hiển thị tên tệp đính kèm.
