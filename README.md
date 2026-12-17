# Bài 5: Hôm nay ăn gì? (Phiên bản số 5)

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

## Thông tin thực hiện

* **Môn học:** Lập trình mạng căn bản (`NT106.R14.2`) — Khoa Mạng máy tính & Truyền thông, UIT
* **Nhóm thực hiện:** Nhóm 3
  * Hồng Mỹ Như — `25521342`
  * Tô Thị Thanh Nhi — `25521332`
  * Trương Vũ Hoàng Ngân — `25521185`
  * Võ Thị Minh Thư — `25521816`
  * Lê Hoàn Phúc — `25521422`
* **Thời gian thực hiện:** 08/12/2026 – 21/12/2026
