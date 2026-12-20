# Quản lý phòng vé - Phiên bản 5

Ứng dụng WinForms (C#, .NET 8) kế thừa phiên bản 4 (lấy phim từ Beta Cinemas, lưu JSON) và bổ sung
email khách hàng + gửi email xác nhận vé kèm poster.

## Chạy
1. Cài .NET 8 SDK + Visual Studio 2022 (workload ".NET desktop development").
2. Mở `QuanLyPhongVe.csproj` rồi bấm F5 (hoặc `dotnet run`).
3. Bấm **Cập nhật từ website** để lấy phim (ProgressBar hiển thị tiến trình) -> lưu `movies.json`, poster trong `posters/`.
4. Bấm **Cấu hình email**: nhập Gmail + *Mật khẩu ứng dụng* (Google Account > Bảo mật > Xác minh 2 bước > Mật khẩu ứng dụng).
5. Chọn phim -> nhập họ tên, email -> chọn phòng, ghế -> **Đặt vé và gửi email xác nhận**.

## File dữ liệu (cạnh file .exe)
| File | Nội dung |
|---|---|
| input5.txt | tên phim / giá vé chuẩn / phòng chiếu (vd `1, 2, 3`). Phim không có trong file dùng giá 70.000đ, phòng 1-3 |
| movies.json | danh sách phim đã lấy từ website |
| tickets.json | ghế đã bán theo `tên phim|phòng` |
| smtp.json | cấu hình email + slogan (đổi slogan ở đây hoặc trong hộp thoại cấu hình) |
| output5.txt | thống kê theo phim (nút **Xuất thống kê**) |

## Email xác nhận
Chỉ 1 email cho mỗi lần đặt (nhiều vé -> liệt kê hết ghế): poster, họ tên, tên phim, phòng, số ghế, tổng tiền, slogan.
Tick "Dùng poster làm nền email" để dùng poster làm nền (một số trình đọc mail không hỗ trợ ảnh nền).

## Lưu ý
- `BetaScraper.cs` tìm các link chứa `chi-tiet-phim`, lấy tên + ảnh trong cùng khối. Nếu website đổi cấu trúc, chỉ sửa file này.
- B1, B5 đề bài không nêu hạng vé nên được xếp vào vé vớt (sửa trong `Models.cs`, class `Seats`).
- Bấm vào đường dẫn dưới tên phim (hoặc nhấp đúp poster) để mở trang chi tiết phim.
