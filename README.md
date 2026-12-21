<h1 align="center">📧 LAB 5 – SENDING & RECEIVING EMAIL IN C#</h1>

<h3 align="center">GỬI VÀ NHẬN MAIL TRONG C#</h3>

<p align="center">
  <i>Bài thực hành nhóm môn Lập trình mạng căn bản – Xây dựng ứng dụng giao tiếp với Email Server, gửi và nhận thư điện tử bằng các giao thức SMTP, IMAP, POP3 trong C#.</i>
</p>

<p align="center">
  <a href="https://learn.microsoft.com/en-us/dotnet/csharp/"><img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#"></a>
  <a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET"></a>
  <a href="https://learn.microsoft.com/en-us/dotnet/desktop/winforms/"><img src="https://img.shields.io/badge/WINDOWS%20FORMS-0078D4?style=for-the-badge&logo=windows&logoColor=white" alt="Windows Forms"></a>
  <a href="https://datatracker.ietf.org/doc/html/rfc5321"><img src="https://img.shields.io/badge/SMTP-E34F26?style=for-the-badge" alt="SMTP"></a>
  <a href="https://datatracker.ietf.org/doc/html/rfc9051"><img src="https://img.shields.io/badge/IMAP-1F6FB2?style=for-the-badge" alt="IMAP"></a>
  <a href="https://datatracker.ietf.org/doc/html/rfc1939"><img src="https://img.shields.io/badge/POP3-009688?style=for-the-badge" alt="POP3"></a>
  <a href="https://github.com/jstedfast/MailKit"><img src="https://img.shields.io/badge/MAILKIT-6F42C1?style=for-the-badge" alt="MailKit"></a>
  <a href="https://datatracker.ietf.org/doc/html/rfc8446"><img src="https://img.shields.io/badge/SSL%2FTLS-2EA44F?style=for-the-badge&logo=letsencrypt&logoColor=white" alt="SSL/TLS"></a>
  <a href="https://mail.google.com/"><img src="https://img.shields.io/badge/GMAIL-EA4335?style=for-the-badge&logo=gmail&logoColor=white" alt="Gmail"></a>
  <a href="https://git-scm.com/"><img src="https://img.shields.io/badge/GIT-F05032?style=for-the-badge&logo=git&logoColor=white" alt="Git"></a>
  <a href="https://github.com/"><img src="https://img.shields.io/badge/GITHUB-181717?style=for-the-badge&logo=github&logoColor=white" alt="GitHub"></a>
</p>

---

## 👥 Thông tin nhóm thực hiện

| Nội dung | Thông tin |
|:--------:|-----------|
| **Môn học** | Lập trình mạng căn bản |
| **Bài thực hành** | Lab 5 – Sending & Receiving Email in C# |
| **Nhóm** | 3 |
| **Lớp** | NT106.R14.2 |

## 🧑‍💻 Danh sách thành viên

| STT | Họ và tên | MSSV |
|:---:|-----------|:----:|
| 1 | Hồng Mỹ Như | 25521342 |
| 2 | Tô Thị Thanh Nhi | 25521332 |
| 3 | Trương Vũ Hoàng Ngân | 25521185 |
| 4 | Võ Thị Minh Thư | 25521816 |
| 5 | Lê Hoàn Phúc | 25521422 |

---

## 📖 Giới thiệu

**LAB 5 – Sending & Receiving Email in C#** là bài thực hành nhóm thuộc môn **Lập trình mạng căn bản**, tập trung xây dựng các ứng dụng giao tiếp với **Email Server** bằng ngôn ngữ C# trên nền tảng Windows Forms.

Bài thực hành giúp sinh viên tìm hiểu cơ chế hoạt động của **thư điện tử**: email không được gửi trực tiếp từ người gửi đến người nhận mà đi qua các **Mail Server**. Thư được gửi lên Mail Server của người gửi bằng giao thức **SMTP**, sau đó được chuyển tiếp đến Mail Server của người nhận. Người nhận dùng các giao thức truy xuất như **IMAP** hoặc **POP3** để lấy thư về.

Ngoài ra, Lab 05 hướng dẫn kết nối an toàn với **Gmail Server** bằng **SSL/TLS** và **App Password**, sử dụng thư viện **MailKit/MimeKit** để gửi thư, đọc thư, xử lý nội dung, tệp đính kèm và xây dựng một **Email Client** hoàn chỉnh.

Các bài tập được tổ chức thành những project riêng trong cùng một repository (mỗi bài một nhánh/thư mục), kết hợp giao diện Windows Forms để thực hiện các chức năng tương ứng.

---

## 🎯 Mục tiêu thực hành

- Hiểu nguyên lý hoạt động của thư điện tử và vai trò của **Mail Server**, **Mail Queue**, **User Agent**.
- Phân biệt các giao thức email: **SMTP** (gửi thư), **POP3** và **IMAP** (nhận thư).
- Sử dụng thư viện `MailKit` và `MimeKit` để kết nối, xác thực, gửi và nhận email.
- Thực hiện gửi email dạng **văn bản thuần** và **HTML**, đính kèm tệp/ảnh.
- Đọc danh sách thư, trích xuất **tiêu đề, người gửi, thời gian** và nội dung thư bằng IMAP/POP3.
- Kết nối bảo mật với **Gmail Server** bằng **SSL/TLS** và **App Password**.
- Xử lý bất đồng bộ (`async/await`) để giao diện không bị treo khi thao tác mạng.
- Kiểm tra dữ liệu đầu vào và xử lý các lỗi phát sinh: sai định dạng email, sai mật khẩu, mất mạng.
- Tích hợp gửi/nhận mail vào các ứng dụng thực tế (quản lý phòng vé, hôm nay ăn gì).
- Xây dựng ứng dụng **Email Client** hoàn chỉnh: đăng nhập, duyệt thư, đọc thư, trả lời, gửi thư kèm tệp.

---

## 📚 Nội dung thực hành

| Bài | Tên bài thực hành | Mô hình / Công nghệ |
|:---:|-------------------|---------------------|
| **01** | Viết ứng dụng cho phép gửi mail | SMTP, `SmtpClient`, `MimeMessage` |
| **02** | Viết ứng dụng cho phép đọc mail (IMAP) | IMAP, `ImapClient`, `ListView` |
| **03** | Viết ứng dụng cho phép đọc mail (POP) | POP3, `Pop3Client`, `ListView` |
| **04** | Quản lý phòng vé – Phiên bản 5 | Gửi email xác nhận vé, poster, HTML |
| **05** | Hôm nay ăn gì? – Phiên bản 5 | Nhận đóng góp món ăn qua email, đánh dấu đã đọc |
| **06** | Viết ứng dụng Email Client | SMTP + IMAP, đính kèm tệp, reply |

---

## 🛠️ Công nghệ sử dụng

- **Ngôn ngữ lập trình:** C#
- **Nền tảng:** .NET, Windows Forms
- **IDE:** Microsoft Visual Studio
- **Giao thức:** SMTP, IMAP, POP3 (kết nối bảo mật SSL/TLS)
- **Email Server:** Gmail (`smtp.gmail.com`, `imap.gmail.com`, `pop.gmail.com`)
- **Thư viện:** `MailKit`, `MimeKit`, `System.Net.Mail`
- **Xác thực:** Tài khoản Gmail và **App Password**
- **Định dạng nội dung thư:** Plain Text, HTML
- **Quản lý mã nguồn:** Git, GitHub

---

## 📡 Thông số kết nối Gmail

| Giao thức | Host | Port | SSL | Chức năng |
|:---------:|------|:----:|:---:|-----------|
| **SMTP** | `smtp.gmail.com` | `465` | ✅ | Gửi thư |
| **IMAP** | `imap.gmail.com` | `993` | ✅ | Đọc thư (lưu trữ trên server, đồng bộ nhiều thiết bị) |
| **POP3** | `pop.gmail.com` | `995` | ✅ | Đọc thư (tải thư về một thiết bị) |

**Nguyên lý hoạt động của thư điện tử:**

```
Người gửi                                                         Người nhận
(User Agent)                                                      (User Agent)
    |                                                                  ^
    |  SMTP                                                            |  IMAP / POP3
    v                                                                  |
Mail Server  ───────────────────  SMTP  ───────────────────►  Mail Server
(người gửi)                                                    (người nhận)
```

> [!IMPORTANT]
> Gmail không cho phép dùng trực tiếp mật khẩu tài khoản để đăng nhập từ ứng dụng. Cần bật **Xác minh 2 bước** và tạo **App Password** tại <https://myaccount.google.com/apppasswords>. Với POP3/IMAP, cần bật tính năng tương ứng trong **Settings → See all settings → Forwarding and POP/IMAP**.

> [!WARNING]
> Tuyệt đối **không** ghi App Password vào mã nguồn hoặc đẩy lên GitHub. Mật khẩu được nhập khi chạy chương trình.

---

# 📤 BÀI 1 – Viết ứng dụng cho phép gửi mail

---

## 🖼️ Giao diện chương trình

**Giao diện gửi email bằng giao thức SMTP**
<p align="center">
<img width="602" height="331" alt="Giao diện" src="https://github.com/user-attachments/assets/be4c66f4-297b-4b82-a749-54797072e5b9" />
</p>

## 🎯 Nội dung thực hành

- Xây dựng ứng dụng **C# Windows Forms** gửi thư điện tử bằng giao thức **SMTP**.
- Sử dụng thư viện `MailKit` và `MimeKit` để kết nối, xác thực và gửi email qua Gmail Server.
- Đăng nhập bằng địa chỉ Gmail và **App Password**, sử dụng kết nối bảo mật **SSL/TLS** qua cổng **465**.
- Hỗ trợ gửi nội dung **văn bản thuần** hoặc **HTML**.
- Hỗ trợ **đính kèm nhiều tệp/ảnh** (tối đa 25MB) và gửi cho **nhiều người nhận**.
- Kiểm tra dữ liệu đầu vào và xử lý lỗi rõ ràng: sai định dạng email, sai mật khẩu, lỗi mạng, lỗi tệp.

---

## 🛠️ Cách thức thực hiện

### 1. Khởi tạo giao diện (`Form1`)

- Khởi tạo Windows Forms bằng `InitializeComponent()`.
- Sử dụng `txtFrom`, `txtTo`, `txtSubject` để nhập người gửi, người nhận và tiêu đề.
- Sử dụng `rtxtBody` (RichTextBox) để nhập nội dung thư.
- Sử dụng `chkHtml` để chọn gửi nội dung dạng HTML.
- Sử dụng `btnAttach`, `btnRemoveAttach` và `lstAttachments` để thêm/xóa/hiển thị danh sách tệp đính kèm.
- Sử dụng `btnSend` để gửi thư.
- Lưu đường dẫn tệp đính kèm trong `List<string> attachmentPaths`.

### 2. Quản lý tệp đính kèm (`btnAttach_Click()` và `btnRemoveAttach_Click()`)

- Mở `OpenFileDialog` với `Multiselect = true` để chọn nhiều tệp cùng lúc.
- Có bộ lọc **Tất cả file** và **Ảnh** (`jpg`, `jpeg`, `png`, `gif`, `bmp`).
- Bỏ qua tệp đã được chọn trước đó để tránh trùng lặp.
- Hiển thị tên tệp (`Path.GetFileName`) trong `lstAttachments`.
- Khi xóa: kiểm tra đã chọn tệp chưa, sau đó xóa đồng thời ở danh sách hiển thị và `attachmentPaths`.

### 3. Kiểm tra dữ liệu đầu vào (`TryValidateInput()`)

- Kiểm tra **From** bằng `MailboxAddress.TryParse()`.
- Kiểm tra **To** bằng `InternetAddressList.TryParse()`, hỗ trợ nhiều người nhận ngăn cách bằng `,` hoặc `;`.
- Nếu **Subject** để trống, hiển thị hộp thoại xác nhận trước khi gửi.
- Tính tổng dung lượng tệp đính kèm bằng `FileInfo.Length`, giới hạn **25MB** (theo Gmail).
- Khi dữ liệu sai: hiển thị `MessageBox` và đưa con trỏ về đúng ô nhập bằng `Focus()`.

### 4. Xử lý sự kiện gửi thư (`btnSend_Click()`)

- Tiếp nhận sự kiện khi người dùng nhấn **SEND**.
- Gọi `TryValidateInput()` để kiểm tra dữ liệu.
- Gọi `AskAppPassword()` để nhập App Password qua hộp thoại (ký tự bị ẩn).
- Đọc dữ liệu từ các control **trước khi** chuyển sang luồng nền để tránh lỗi cross-thread.
- Vô hiệu hóa `btnSend` trong lúc gửi để tránh gửi trùng.
- Sử dụng `async` và `await Task.Run()` để giao diện không bị treo.

### 5. Tạo và gửi thư (`SendEmail()`)

- Tạo đối tượng `MimeMessage`, thiết lập `From`, `To` và `Subject`.
- Sử dụng `BodyBuilder` để tạo nội dung: `HtmlBody` nếu chọn HTML, ngược lại dùng `TextBody`.
- Thêm từng tệp đính kèm bằng `builder.Attachments.Add(path)`.
- Khởi tạo `SmtpClient` từ `MailKit.Net.Smtp`.
- Kết nối bằng `Connect("smtp.gmail.com", 465, true)` (SSL).
- Xác thực bằng `Authenticate(from, appPassword)`.
- Gửi thư bằng `Send(message)` và ngắt kết nối bằng `Disconnect(true)`.

### 6. Hiển thị kết quả và xử lý lỗi

| Ngoại lệ | Nguyên nhân | Thông báo |
|----------|-------------|-----------|
| `AuthenticationException` | Sai tài khoản hoặc App Password | Sai tài khoản hoặc mật khẩu, kèm hướng dẫn |
| `SmtpCommandException` | Server từ chối gửi thư | Lỗi SMTP kèm nội dung server trả về |
| `SocketException` | Mất mạng, không phân giải được host | Không kết nối được tới server |
| `IOException` | Không đọc được tệp đính kèm | Lỗi tệp đính kèm |
| `Exception` | Các lỗi khác | Gửi mail thất bại kèm chi tiết |

- Gửi thành công: hiển thị thông báo **"Gửi mail thành công!"**.
- Khối `finally` luôn bật lại nút `btnSend`.

---

## 📡 Giao thức trao đổi dữ liệu

**Thông số kết nối:**

| Thành phần | Giá trị |
|------------|---------|
| Giao thức | SMTP |
| Server | `smtp.gmail.com` |
| Port | `465` |
| Bảo mật | SSL/TLS |
| Xác thực | Gmail và App Password |
| Giới hạn tệp đính kèm | 25MB |

**Các phương thức chính:**

| Thành phần | Chức năng |
|------------|-----------|
| `SmtpClient` | Quản lý kết nối SMTP |
| `Connect()` | Kết nối tới Mail Server |
| `Authenticate()` | Xác thực tài khoản |
| `Send()` | Gửi thư |
| `Disconnect()` | Ngắt kết nối với Server |
| `MimeMessage` | Biểu diễn một email |
| `BodyBuilder` | Dựng nội dung văn bản/HTML và tệp đính kèm |

**Các lệnh SMTP cơ bản:**

| Lệnh | Chức năng |
|------|-----------|
| `EHLO` | Chào server và hỏi các khả năng hỗ trợ |
| `AUTH` | Xác thực tài khoản |
| `MAIL FROM` | Khai báo địa chỉ người gửi |
| `RCPT TO` | Khai báo địa chỉ người nhận |
| `DATA` | Gửi nội dung thư (tiêu đề, nội dung, tệp đính kèm) |
| `QUIT` | Kết thúc phiên kết nối |
| `235` / `535` | Xác thực thành công / thất bại |
| `250` / `5xx` | Lệnh thành công / bị từ chối |

Các lệnh SMTP được thư viện MailKit xử lý tự động tùy theo khả năng của Server.

**Quy trình xử lý:**

1. Người dùng nhập From, To, Subject, Body, chọn tệp đính kèm rồi nhấn **SEND**.
2. Chương trình kiểm tra định dạng email, tiêu đề và dung lượng tệp.
3. Người dùng nhập App Password.
4. Client kết nối bảo mật và xác thực với Gmail SMTP Server.
5. Dựng `MimeMessage` (nội dung + tệp đính kèm) và gửi lên Server.
6. Gmail chuyển tiếp thư tới Mail Server của người nhận.
7. Ngắt kết nối và thông báo kết quả.

**Sơ đồ hoạt động:**

```
Người dùng
    |
    v
Nhập From, To, Subject, Body (+ tệp đính kèm)
    |
    v
Nhấn SEND (btnSend_Click)
    |
    v
Kiểm tra dữ liệu (TryValidateInput)
    |
    v
Nhập App Password (AskAppPassword)
    |
    v
Kết nối SMTP Server (SSL/TLS - 465)
    |
    v
Xác thực (Authenticate)
    |
    v
Dựng thư (MimeMessage + BodyBuilder)
    |
    v
Gửi thư (Send)
    |
    v
Ngắt kết nối (Disconnect)
    |
    v
Gmail chuyển tiếp tới Mail Server của người nhận
```

---

## ▶️ Hướng dẫn sử dụng

### 1. Thiết lập tài khoản Gmail

- Đăng nhập Google Account và bật **Xác minh 2 bước (2-Step Verification)**.
- Tạo App Password tại <https://myaccount.google.com/apppasswords>.
- Lưu lại chuỗi 16 ký tự để dùng khi gửi thư.

### 2. Chạy chương trình

1. Mở solution `Bai1.slnx` bằng Microsoft Visual Studio.
2. Khôi phục các NuGet Package `MailKit`, `MimeKit`.
3. Nhấn `Ctrl + Shift + B` để Build Solution.
4. Nhấn `Ctrl + F5` để chạy chương trình.
5. Nhập **From** (Gmail của bạn), **To**, **Subject** và **Body**.
6. (Tùy chọn) Nhấn **File** để đính kèm tệp/ảnh, **Xóa file** để bỏ tệp đã chọn.
7. (Tùy chọn) Tích **HTML** nếu nội dung là mã HTML.
8. Nhấn **SEND**, nhập **App Password** và nhấn OK.
9. Kiểm tra hộp thư người nhận.

> [!NOTE]
> Có thể gửi cho nhiều người nhận bằng cách ngăn cách các địa chỉ bằng dấu phẩy, ví dụ: `a@gmail.com, b@gmail.com`. Tổng dung lượng tệp đính kèm tối đa **25MB**.

> [!IMPORTANT]
> Sử dụng **App Password** thay cho mật khẩu Gmail thông thường. App Password được nhập qua hộp thoại và **không được lưu trong mã nguồn**; tuyệt đối không đẩy App Password lên GitHub.

---

## 📚 Tài liệu tham khảo

- Tài liệu thực hành Lab 5: *Sending & Receiving Email in C#* – Khoa Mạng máy tính và Truyền thông, UIT.
- MailKit: <https://github.com/jstedfast/MailKit>
- Microsoft Docs – Network Programming in .NET: <https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/>

---

# 📧 Bài 2: Ứng dụng Đọc Email qua Giao thức IMAP (C# WinForms)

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

---


# 📩 BÀI 3 –  Viết ứng dụng cho phép đọc mail (POP)

## 🖼️ Giao diện chương trình

**Giao diện đọc email bằng giao thức POP3**

<p align="center">
<img width="819" height="500" alt="Ảnh nền bài 3" src="https://github.com/user-attachments/assets/53a07c3c-2b19-44dd-b8ef-e743026fa3aa" />
</p>

## 🎯 Nội dung thực hành

- Xây dựng ứng dụng **C# Windows Forms** đọc thư điện tử bằng giao thức **POP3**.
- Sử dụng thư viện `MailKit` và `MimeKit` để kết nối, xác thực và truy xuất email từ Gmail Server.
- Đăng nhập bằng địa chỉ Gmail và App Password, sử dụng kết nối bảo mật **SSL/TLS** qua cổng **995**.
- Hiển thị tổng số email và tải tối đa 20 email trong mỗi lần đăng nhập.
- Hiển thị tiêu đề, người gửi và thời gian gửi trên `ListView`.
- Hỗ trợ đọc nội dung chi tiết email, ẩn/hiện mật khẩu và xử lý lỗi phát sinh.

## 🛠️ Cách thức thực hiện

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

## 📡 Giao thức trao đổi dữ liệu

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

## ▶️ Hướng dẫn sử dụng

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
> Sử dụng App Password thay cho mật khẩu Gmail thông thường.


# 🎬 BÀI 4 – Quản lý phòng vé – Phiên bản 5

---

## 🖼️ Giao diện chương trình

**Giao diện chính – Danh sách phim đang chiếu, sơ đồ ghế và đặt vé**

<p align="center">
  <!-- Dán link ảnh chụp giao diện chính tại đây sau khi upload lên GitHub -->
  <i>(Ảnh chụp giao diện chính: danh sách phim kèm poster, sơ đồ ghế 3×5 và khung thông tin đặt vé)</i>
</p>

**Giao diện xác nhận thanh toán trước khi gửi email**

<p align="center">
  <!-- Dán link ảnh chụp hộp thoại Xác nhận thanh toán tại đây -->
  <i>(Ảnh chụp hộp thoại Xác nhận thanh toán: thông tin phim, chi tiết ghế, tổng tiền, nút Đã thanh toán và Hủy)</i>
</p>

---

## 🎯 Nội dung thực hành

- Xây dựng ứng dụng **C# Windows Forms** (`QuanLyPhongVe`, `.NET 10`) quản lý phòng vé rạp chiếu phim kết hợp thu thập dữ liệu phim tự động và gửi email xác nhận đặt vé.
- Lấy danh sách phim **đang chiếu** và tải poster từ trang `https://betacinemas.vn/phim.htm` bằng `HttpClient` và `HtmlAgilityPack`, hiển thị tiến độ qua `FlatProgressBar`.
- Cho phép chọn phim, chọn phòng chiếu, chọn nhiều ghế trên sơ đồ trực quan `3 × 5` (phân biệt giá ghế Vớt, Thường, VIP và ghế đã bán).
- Bổ sung bước **Xác nhận thanh toán** trước khi chốt vé và gửi email.
- Gửi **1 email HTML duy nhất** xác nhận toàn bộ ghế đã đặt kèm **poster nhúng trực tiếp (`cid:`)** qua giao thức **SMTP** bằng thư viện `MailKit`/`MimeKit`, hỗ trợ `STARTTLS` (cổng `587`) và `SSL/TLS` (cổng `465`).
- Xuất báo cáo thống kê số vé bán ra, số vé tồn, tỉ lệ lấp đầy, doanh thu và xếp hạng ra file `output5.txt`.

---

## 🛠️ Cách thức thực hiện

### 1. Giao diện và custom control (`MainForm.cs`, `Controls.cs`)

- Thiết kế giao diện tông tối gồm thanh tiêu đề gradient (`GradientPanel`), danh sách thẻ phim bên trái (`FlowLayoutPanel` chứa các `MovieCard`), khung đặt vé bên phải và thanh tiến trình phía dưới (`FlatProgressBar`).
- `MovieCard` tự vẽ poster (giữ đúng tỉ lệ, nền đen), tên phim tự thu nhỏ chữ cho vừa khung, giá vé chuẩn, phòng chiếu và link mở trang chi tiết phim (`Process.Start`). Nếu phim chưa có poster sẽ tự tạo ảnh thay thế (`Placeholder`).
- Các thuộc tính `public` của `GradientPanel`, `FlatProgressBar`, `MovieCard` được gắn `[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]` (hoặc tắt rule `WFO1000` trong `.csproj`) để build sạch trên `net10.0-windows`.

### 2. Thu thập dữ liệu phim và tải poster (`BetaScraper.cs`)

- Sử dụng `SocketsHttpHandler` (`ConnectTimeout = 10s`, timeout tổng `45s`, giải nén `GZip | Deflate`), tự thử lại 1 lần nếu trang `phim.htm` phản hồi chậm.
- Dùng `HtmlAgilityPack` trích xuất các liên kết `chi-tiet-phim`, tự xác định mốc `"sắp chiếu"` (`FindUpcomingCutoff`) để chỉ giữ phim đang chiếu.
- Áp dụng nhiều lớp lọc để chọn đúng poster:
  - Loại bỏ URL chứa từ khóa rác (icon, logo, badge, ticket, nhãn độ tuổi `c13`/`c16`/`c18`/`t13`/`t16`/`t18`, `2d`/`3d`/`4dx`/`imax`, `.svg`, `.ico`) bằng `Regex`.
  - Loại bỏ URL dùng chung ở từ 2 phim trở lên trên trang danh sách hoặc trang chi tiết.
  - Quét tối đa 3 vòng: ưu tiên ứng viên trên `phim.htm`, sau đó quét trang chi tiết (`og:image`, `twitter:image`, `<img>`, CSS `url(...)`), đồng thời kiểm tra **MD5 nội dung ảnh** để phát hiện và loại bỏ ảnh trùng dù khác URL.
  - Chấm điểm poster (`ScorePoster`) dựa trên tỉ lệ dọc (`1.2–2.0`), kích thước tối thiểu `120 × 150` và từ khóa URL; giới hạn tối đa `10` ứng viên mỗi lượt.
- Đặt timeout riêng **`12s`/ảnh** và **`15s`/trang chi tiết**, kiểm tra sớm `Content-Type` và `Content-Length` (> `10 MB`) để một URL lỗi/chậm không làm dừng toàn bộ quá trình cập nhật.
- Ghi toàn bộ nhật ký xử lý vào `scrape_log.txt` trong khối `finally` cạnh file `.exe`.

### 3. Sơ đồ ghế và tính tiền (`MainForm.cs`)

- Xây dựng sơ đồ `3 hàng × 5 ghế` (`15` ghế/phòng) với màu phân biệt trực quan:
  - **Vớt (1/4):** xanh lá (`factor < 1`)
  - **Thường:** xanh dương (`factor = 1`)
  - **VIP (x2):** vàng (`factor > 1`)
  - **Đang chọn:** đỏ
  - **Đã bán:** xám (khóa thao tác chọn lại)
- Dữ liệu ghế đã bán được lưu theo khóa `"{tên phim}|{phòng chiếu}"` (`sold`).

### 4. Hộp thoại xác nhận thanh toán (`ShowPaymentDialog`)

- Sau khi kiểm tra hợp lệ tên khách hàng, định dạng email (`MailAddress`), ghế đã chọn và ghế trùng, ứng dụng **chưa lưu vé và chưa gửi email ngay** mà mở hộp thoại `Xác nhận thanh toán`:
  - Hiển thị poster phim, tên phim, họ tên khách hàng, email nhận vé, phòng chiếu, số lượng/danh sách ghế, giá vé chuẩn.
  - Liệt kê chi tiết từng ghế kèm phân loại (`Vớt (1/4)` / `Thường` / `VIP (x2)`) và đơn giá.
  - Hiển thị nổi bật **Số tiền cần thanh toán**.
  - **Nút `Đã thanh toán`:** kiểm tra trùng ghế lần cuối, lưu vào `sold` (`Store.SaveSold`), cập nhật sơ đồ ghế sang **Đã bán**, in phiếu xác nhận và mới gọi gửi email.
  - **Nút `Hủy` (hoặc đóng cửa sổ / `Esc`):** giữ nguyên ghế trống, không lưu vé và không gửi email.

### 5. Gửi email xác nhận HTML kèm poster (`EmailService.cs`)

- Chuyển từ `System.Net.Mail.SmtpClient` sang **`MailKit` (`5.1.1`)** và **`MimeKit`** (`MimeMessage`, `BodyBuilder`, `MailboxAddress`).
- Tự động `Trim()` `Host`, `User`, `FromName`, thông tin người nhận và loại bỏ toàn bộ khoảng trắng trong Gmail App Password cả khi lưu lẫn trước khi gửi.
- Chọn chế độ bảo mật theo cấu hình:
  - Cổng **`465`**: `SecureSocketOptions.SslOnConnect`
  - Cổng **`587`** với `EnableSsl = true`: `SecureSocketOptions.StartTls`
  - Trường hợp còn lại: `SecureSocketOptions.Auto`
- Đọc ảnh poster thành mảng byte (`File.ReadAllBytesAsync`), gắn `LinkedResource` với `ContentId` (`cid:`) để không khóa file trên ổ đĩa; hỗ trợ cả bố cục **poster cạnh trái** và **poster làm nền** (`PosterAsBackground`).
- Ghi nhật ký giao thức vào **`smtp_log.txt`** bằng `ProtocolLogger` với `RedactSecrets = true` (tự động che mật khẩu); nếu gửi lỗi sẽ đính kèm `15` dòng cuối của log vào hộp thoại cảnh báo để dễ chẩn đoán (ví dụ lỗi `535-5.7.8 BadCredentials`).

### 6. Cấu hình email và xuất thống kê (`ShowSmtpDialog`, `BtnStats_Click`)

- Hộp thoại **Cấu hình email** cho phép chỉnh `SMTP host`, `Cổng`, `Email gửi`, `Mật khẩu ứng dụng` (ẩn ký tự bằng `UseSystemPasswordChar`), `Tên hiển thị người gửi`, `Slogan / lời chúc` và tùy chọn `Dùng poster làm nền email` *(cờ `EnableSsl` được đọc từ file `smtp.json` cạnh file `.exe`)*.
- Nút **Xuất thống kê** chạy bất đồng bộ bằng `Task.Run()`, báo tiến độ qua `FlatProgressBar` và ghi file `output5.txt` (UTF-8 có BOM) xếp hạng giảm dần theo doanh thu gồm: *Tên phim, Số lượng vé bán ra, Số lượng vé tồn, Tỉ lệ vé bán ra, Doanh thu, Xếp hạng doanh thu*.

---

## 📡 Giao thức trao đổi dữ liệu

**Thông số kết nối:**

| Thành phần | Giá trị |
|---|---|
| Giao thức cào dữ liệu | HTTPS (`HttpClient` + `SocketsHttpHandler`) |
| Trang nguồn | `https://betacinemas.vn/phim.htm` |
| Giao thức gửi mail | SMTP (`MailKit.Net.Smtp.SmtpClient`) |
| Server | `smtp.gmail.com` |
| Port | `465` (`SslOnConnect`) hoặc `587` (`StartTls`) |
| Xác thực | Gmail và App Password 16 ký tự |
| Định dạng email | HTML (`cid:` nhúng ảnh poster inline) |

**Quy trình xử lý đặt vé & gửi mail:**

```text
Người dùng
    |
    v
Bấm "Cập nhật từ website" (BetaScraper.ScrapeAsync)
    |  -> Tải phim đang chiếu + lọc/lưu poster + ghi scrape_log.txt
    v
Chọn phim, phòng chiếu, chọn ghế (3x5) & nhập họ tên, email khách hàng
    |
    v
Nhấn "ĐẶT VÉ VÀ GỬI EMAIL XÁC NHẬN" (BtnBook_Click)
    |
    v
Mở hộp thoại "Xác nhận thanh toán" (ShowPaymentDialog)
    |
    +--- [Hủy] ----------> Không lưu vé, giữ ghế trống, không gửi email
    |
    +--- [Đã thanh toán] -> Lưu ghế vào sold + cập nhật sơ đồ ghế
                                |
                                v
                            Kết nối SMTP (465 SSL / 587 STARTTLS) qua MailKit
                                |
                                v
                            Xác thực (AuthenticateAsync) & ghi smtp_log.txt
                                |
                                v
                            Gửi 1 MimeMessage HTML kèm poster (SendAsync)
                                |
                                v
                            Ngắt kết nối (DisconnectAsync) & báo kết quả
```

---

## 📂 Cấu trúc file chính

```text
QuanLyPhongVe/
├── QuanLyPhongVe.csproj   # Cấu hình net10.0-windows, HtmlAgilityPack, MailKit, copy input5.txt
├── MainForm.cs            # Giao diện chính, sơ đồ ghế, hộp thoại thanh toán, SMTP dialog, thống kê
├── Controls.cs            # Custom controls: GradientPanel, FlatProgressBar, MovieCard
├── BetaScraper.cs         # Thu thập phim đang chiếu & tải/lọc poster từ betacinemas.vn
├── EmailService.cs        # Dựng email HTML nhúng poster & gửi qua MailKit + ProtocolLogger
└── input5.txt             # Dữ liệu đầu vào (được copy sang thư mục chạy khi build)
```

*(Ngoài các lớp dữ liệu/lưu trữ dùng chung của project như `Store`, `Seats`, `Util`, `Movie`, `PriceInfo`, `SmtpConfig`, khi chạy ứng dụng sẽ tạo thêm thư mục `posters/` cùng các file `movies.json`, `smtp.json`, `output5.txt`, `scrape_log.txt`, `smtp_log.txt` cạnh file `.exe`.)*

---

## ▶️ Hướng dẫn cài đặt và sử dụng

### 1. Thiết lập tài khoản Gmail

1. Bật **Xác minh 2 bước (2-Step Verification)** tại <https://myaccount.google.com/security>.
2. Tạo **Mật khẩu ứng dụng (App Password)** 16 ký tự tại <https://myaccount.google.com/apppasswords>.

### 2. Chạy chương trình

1. Mở project `QuanLyPhongVe` bằng **Visual Studio** (`.NET 10`).
2. Cài đặt / khôi phục các gói NuGet:
   ```powershell
   dotnet add package HtmlAgilityPack --version 1.11.61
   dotnet add package MailKit --version 5.1.1
   ```
3. Kiểm tra `QuanLyPhongVe.csproj` đảm bảo không còn lỗi `WFO1000` (đã xử lý sẵn trong `Controls.cs` hoặc thêm `WFO1000` vào `<NoWarn>`), sau đó nhấn **`Ctrl + Shift + B`** để Build và **`F5`** để chạy.
4. Nhấn **Cấu hình email** → nhập `smtp.gmail.com`, cổng **`587`** (hoặc **`465`**), địa chỉ Gmail gửi và **App Password 16 ký tự** → nhấn **Lưu** *(kiểm tra `"EnableSsl": true` trong file `smtp.json` cạnh file `.exe` nếu dùng cổng `587`)*.
5. Nhấn **Cập nhật từ website** để tải danh sách phim đang chiếu và poster.
6. Chọn phim, phòng chiếu, chọn các ghế muốn đặt, nhập **Họ và tên** và **Email khách hàng** → nhấn **ĐẶT VÉ VÀ GỬI EMAIL XÁC NHẬN**.
7. Kiểm tra thông tin trên cửa sổ **Xác nhận thanh toán**:
   - Nhấn **Hủy** nếu chưa thanh toán.
   - Nhấn **Đã thanh toán** để chốt vé và gửi email xác nhận.
8. (Tùy chọn) Nhấn **Xuất thống kê** để tạo file `output5.txt`.

> [!NOTE]
> Nếu gửi email thất bại, kiểm tra file **`smtp_log.txt`** cạnh file `.exe` (mật khẩu đã được ẩn tự động). Lỗi `535-5.7.8 Username and Password not accepted` nghĩa là sai tài khoản hoặc chưa dùng đúng **App Password 16 ký tự** của đúng tài khoản Gmail đó.

> [!IMPORTANT]
> Không commit file `smtp.json`, `smtp_log.txt`, `scrape_log.txt` hoặc App Password thật lên GitHub.
# 🍽 Bài 5: Hôm nay ăn gì? (Phiên bản số 5)

Ứng dụng Windows Forms (C#) thuộc **Lab 5 - Môn Lập trình mạng căn bản (NT106.R14.2)**, sử dụng giao thức **IMAP** (qua thư viện MailKit) để thu thập danh sách món ăn do người dùng đóng góp qua email, lưu trữ cục bộ bằng **SQLite** và chọn ngẫu nhiên một món ăn kèm hình ảnh hiển thị lên giao diện.

* **Video demo:** [Demo Bài 5 - Lab 5 - NT106](https://docs.google.com/videos/d/1A13X2X_vQ420BaMaVKqFA6DJd6W6sD1JQnBZoGQ0PI8/play?usp=sharing)
* **Nhánh Git:** `BAI05`

---

## Tính năng chính

* **Đồng bộ đóng góp từ Gmail (IMAP):** Kết nối bảo mật SSL/TLS tới `imap.gmail.com` (cổng `993`) bằng Email và App Password 16 ký tự.
* **Lọc email thông minh:** Chỉ quét các email **chưa đọc** (`NotSeen`) có tiêu đề chứa cụm từ `"Đóng góp món ăn"`.
* **Phân tích nội dung & xử lý dữ liệu:**
  * Tự động tách cặp `<Tên món ăn>;<Hình ảnh>` theo từng dòng.
  * Xử lý gom nối các đường dẫn URL dài bị Gmail tự ngắt dòng và loại bỏ ký tự thừa (`<`, `>`), bỏ qua chữ ký cuối email (`--`).
  * Tự động gán tên người đóng góp là `"Người ẩn danh"` nếu email không có tên hiển thị (Display Name).
* **Lưu trữ & chống trùng lặp (SQLite):** Lưu vào bảng `MonAn` với ràng buộc `UNIQUE` trên `TenMonAn` (`INSERT OR REPLACE`), tránh trùng lặp dữ liệu.
* **Đánh dấu đã đọc:** Gắn cờ `MessageFlags.Seen` sau khi xử lý xong để không tải lại email cũ ở các lần quét sau.
* **Chọn món ngẫu nhiên & tải ảnh bất đồng bộ:** Truy vấn ngẫu nhiên 1 món từ SQLite và tải ảnh qua `HttpClient` (có gắn `User-Agent` định danh ứng dụng để tránh bị Wikimedia chặn lỗi `403 Forbidden`).
* **Kiểm tra dữ liệu & bắt lỗi:** Cảnh báo khi bỏ trống Email/App Password, sai thông tin đăng nhập IMAP, CSDL rỗng hoặc link ảnh bị lỗi.

---

## Công nghệ & Thư viện

* **Ngôn ngữ / Nền tảng:** C# — Windows Forms (.NET)
* **MailKit** (`ImapClient`, `SearchQuery`, `FolderAccess`, `MessageFlags`)
* **System.Data.SQLite** (quản lý CSDL cục bộ `HomNayAnGi.db`)
* **System.Net.Http** (`HttpClient` tải hình ảnh bất đồng bộ)

---

## Cấu trúc chính

```text
Bai5/BAI05/
├── BAI05.cs              # Giao diện & logic IMAP, gom dòng URL, tải ảnh HttpClient
├── BAI05.Designer.cs     # Thiết kế control (txtEmail, txtAppPassword, btnTaiDongGop, btnRandom, picMonAn, dgvMonAn...)
├── DatabaseHelper.cs     # Khởi tạo CSDL HomNayAnGi.db, thêm/cập nhật, lấy danh sách & chọn ngẫu nhiên
└── README.md             # Tài liệu hướng dẫn Bài 5
```

### Cấu trúc bảng `MonAn` (`HomNayAnGi.db`)

| Cột | Kiểu dữ liệu | Mô tả |
| :--- | :--- | :--- |
| `ID` | `INTEGER PRIMARY KEY AUTOINCREMENT` | Khóa chính tự tăng |
| `TenMonAn` | `TEXT UNIQUE NOT NULL` | Tên món ăn (không trùng lặp) |
| `HinhAnh` | `TEXT` | Đường dẫn URL hình ảnh món ăn |
| `NguoiDongGop` | `TEXT` | Tên người gửi email hoặc `"Người ẩn danh"` |

---

## Hướng dẫn cài đặt & sử dụng

### 1. Chuẩn bị tài khoản Gmail nhận đóng góp
1. Bật **Xác minh 2 bước (2-Step Verification)** trên tài khoản Google dùng làm hộp thư hệ thống.
2. Tạo **Mật khẩu ứng dụng (App Password)** gồm 16 ký tự.

### 2. Gửi email đóng góp món ăn (từ tài khoản khác)
Gửi email tới địa chỉ hộp thư hệ thống với định dạng:

* **Tiêu đề (Subject):**
  ```text
  Đóng góp món ăn
  ```
* **Nội dung (Body):** Mỗi dòng theo mẫu `<Tên món ăn>;<Link ảnh>`
  ```text
  Phở bò tái;[https://commons.wikimedia.org/wiki/Special:FilePath/Pho-Beef-Noodles-2008.jpg](https://commons.wikimedia.org/wiki/Special:FilePath/Pho-Beef-Noodles-2008.jpg)
  Bún bò Huế;[https://commons.wikimedia.org/wiki/Special:FilePath/Saigon_Bun_bo_hue.jpg](https://commons.wikimedia.org/wiki/Special:FilePath/Saigon_Bun_bo_hue.jpg)
  Cơm tấm sườn bì;[https://commons.wikimedia.org/wiki/Special:FilePath/Com-Tam-2008.jpg](https://commons.wikimedia.org/wiki/Special:FilePath/Com-Tam-2008.jpg)
  Bánh mì thịt nướng;[https://commons.wikimedia.org/wiki/Special:FilePath/Banh_mi_sandwich.jpg](https://commons.wikimedia.org/wiki/Special:FilePath/Banh_mi_sandwich.jpg)
  Bún chả Hà Nội;[https://commons.wikimedia.org/wiki/Special:FilePath/Bun_Cha.jpg](https://commons.wikimedia.org/wiki/Special:FilePath/Bun_Cha.jpg)
  ```

> **Lưu ý:** Sau khi gửi xong, **không mở đọc** email đó trên hộp thư nhận để giữ nguyên trạng thái chưa đọc trước khi bấm tải trong ứng dụng.

### 3. Chạy ứng dụng
1. Mở solution `LAB05_NT106` bằng Visual Studio, đặt project `BAI05` làm Startup Project.
2. Cài đặt (nếu thiếu) các gói NuGet: `MailKit` và `System.Data.SQLite`.
3. Nhấn `F5` để chạy ứng dụng.
4. Nhập **Email nhận đóng góp** và **App Password (16 ký tự)** → nhấn **Tải đóng góp từ Mail**.
5. Nhấn **Chọn món ngẫu nhiên** để xem món ăn, người đóng góp và hình ảnh.

---

## Các trường hợp kiểm thử (Test Cases)

| Mã TC | Nội dung kiểm thử | Kết quả mong đợi |
| :--- | :--- | :--- |
| **TC5.1** | Đồng bộ email hợp lệ qua IMAP | Lưu vào SQLite, hiện trên `dgvMonAn`, báo số email/món mới, đánh dấu thư **Đã đọc** |
| **TC5.2** | Email không có tên hiển thị | Tự động lưu cột Người đóng góp là `"Người ẩn danh"` |
| **TC5.3** | Email sai tiêu đề / quét lại lần 2 | Bỏ qua thư sai tiêu đề; lần 2 báo 0 email và 0 món mới |
| **TC5.4** | Món ăn trùng tên đã có trong CSDL | Không tạo dòng trùng lặp (ràng buộc `UNIQUE` trên `TenMonAn`) |
| **TC5.5** | Chọn món ngẫu nhiên với URL hợp lệ | Hiện ảnh rõ nét trên `picMonAn`, đúng tên món và người đóng góp |
| **TC5.6** | Chọn ngẫu nhiên khi CSDL rỗng | Hiện cảnh báo yêu cầu tải đóng góp trước, không crash |
| **TC5.7** | Để trống Email hoặc App Password | Hiện cảnh báo yêu cầu nhập đủ thông tin, không kết nối IMAP |
| **TC5.8** | Sai Email hoặc App Password | Bắt ngoại lệ, hiện lỗi kết nối mail và khôi phục nút tải |
| **TC5.9** | Link ảnh hỏng / lỗi 404 | Vẫn hiện tên món và người đóng góp, báo cảnh báo lỗi tải ảnh |

---

## Lưu ý khi sử dụng & Push Git

* Không commit App Password thật hoặc file `.db` cá nhân lên repository công khai.
* Đảm bảo file `.gitignore` đã loại trừ các thư mục tạm `.vs/`, `bin/`, `obj/` (có thể tạo bằng lệnh `dotnet new gitignore --force`).
* Ảnh món ăn bị trống ở dữ liệu cũ: kiểm tra cột `Link ảnh` trên bảng `dgvMonAn` hoặc xóa file `HomNayAnGi.db` trong `bin/Debug/...` rồi tải lại email mới.

---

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
