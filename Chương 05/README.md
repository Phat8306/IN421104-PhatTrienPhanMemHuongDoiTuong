# Bài tập Ch05 — Authentication và Security: JWT + QR Check-in

Hoàn thiện bảo mật cho EduHub với **Argon2id**, **JWT access token + refresh token xoay vòng**, **ASP.NET Core Identity & Authorization Policies**, **QR check-in ký HMAC-SHA256 hạn 15 phút**, **CORS / HTTPS / user-secrets** và **9 unit test**.

## 1. Cấu hình secret & chạy thử

Chạy tại thư mục `Chương 05`:

```bash
# 1. Bật PostgreSQL 16 (DB "eduhub", mật khẩu mặc định "secret")
docker compose up -d postgres

# 2. Đặt JWT secret (>= 32 byte) ngoài mã nguồn (không commit secret thật)
dotnet user-secrets set "JwtSettings:Secret" "<chuoi-ngau-nhien-it-nhat-32-ky-tu>" --project EduHub.API

# 3. Build và chạy 9 unit test
dotnet build EduHub.sln
dotnet test EduHub.sln

# 4. Chạy API và mở Swagger UI
dotnet run --project EduHub.API
# Swagger: http://localhost:5000/swagger
```

## 2. Tài khoản mẫu (`DbSeeder.cs`)

| Email | Mật khẩu | Vai trò / Claim |
| --- | --- | --- |
| `admin@eduhub.local` | `Admin@123` | `Admin` |
| `member@eduhub.local` | `Member@123` | `Member` |
| `organizer@eduhub.local` | `Organizer@123` | `Member` + claim `permission = qr.issue` |

## 3. Trả lời câu hỏi bảo mật

### Nhiệm vụ 4 — Vì sao QR check-in cần chữ ký HMAC-SHA256?
Payload QR chứa `eventId` và `issuedAt` dạng JSON được mã hóa Base64Url, nên bất kỳ ai cũng có thể đọc và tự chỉnh sửa nội dung. Chữ ký HMAC-SHA256 (tạo từ secret chỉ server biết) đảm bảo server phát hiện ngay mọi thay đổi dù chỉ 1 ký tự. Nếu không có chữ ký, kẻ xấu có thể tự tạo QR với `eventId` của sự kiện khác hoặc tự sửa `issuedAt` sang thời điểm tương lai để vượt qua giới hạn 15 phút và gian lận điểm danh.

### Nhiệm vụ 5 — CORS và CSRF
- **(a) Vì sao JWT ở header `Authorization` ít bị CSRF hơn cookie?** Trình duyệt tự động đính kèm cookie vào mọi request cross-site, trong khi header `Authorization: Bearer ...` phải được JavaScript chủ động gắn vào request, nên trang web độc hại không thể tự gửi request hợp lệ thay người dùng.
- **(b) Vì sao `AllowAnyOrigin` kết hợp token là thói quen xấu?** `AllowAnyOrigin` cho phép mọi website bất kỳ đọc dữ liệu phản hồi từ API qua trình duyệt người dùng, làm suy yếu lớp phòng thủ Same-Origin Policy và mở rộng bề mặt tấn công khi kết hợp với lỗi XSS hoặc cấu hình xác thực lỏng lẻo.
