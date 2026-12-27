# Ch04 — EF Core, PostgreSQL và Full API: EduHub Database

Bài tập Ch04 hoàn thiện backend EduHub trên **PostgreSQL 16** với **EF Core 10**, **Repository & Unit of Work**, **DTO + Validation + Pagination trong SQL**, **Registration API + Moq tests**, **Dapper report query**, **ProblemDetails** và **Serilog**.

## Chạy và kiểm thử

Chạy tại thư mục `Chương 04`:

```bash
# 1. Bật PostgreSQL 16 (đặt DB_PORT=5433 nếu cổng 5432 đã bị chiếm)
docker compose up -d
docker compose ps

# 2. Cài công cụ EF Core (nếu chưa có)
dotnet tool install --global dotnet-ef

# 3. Build và chạy unit test
dotnet build EduHub.sln
dotnet test EduHub.sln

# 4. Áp migration (API cũng tự migrate & seed khi Database:AutoMigrate=true ở Development)
dotnet ef database update --project EduHub.Infrastructure --startup-project EduHub.API

# 5. Chạy API và mở Swagger UI
dotnet run --project EduHub.API --urls http://localhost:5000
# Swagger: http://localhost:5000/swagger
```

## Ghi chú thiết kế (Nhiệm vụ 2)

1. **Vì sao dự án này có `IEventRepository` nhưng không tạo `IMemberRepository` hay generic `IRepository<T>`?**
   - Trong phạm vi Chương 4, không có CRUD riêng cho `Member`; nơi duy nhất cần truy cập thành viên là kiểm tra tồn tại và join hiển thị danh sách đăng ký trong `EfRegistrationRepository`, nên tạo thêm `IMemberRepository` sẽ dư thừa (YAGNI).
   - Generic `IRepository<T>` thường làm phình interface với các hàm không phải entity nào cũng cần, đồng thời khó diễn đạt các truy vấn nghiệp vụ đặc thù như `SearchAsync(clubId, search, skip, take)` hay `CountActiveByEventIdAsync(eventId)`. Giữ repository theo từng aggregate/use case giúp interface nhỏ gọn và rõ ràng (ISP).

2. **`IUnitOfWork` có cần thiết không khi `DbContext` đã là Unit of Work? Nêu một lý do giữ và một lý do bỏ.**
   - **Lý do giữ:** Giúp lớp `Application` không phụ thuộc trực tiếp vào `EF Core` / `EduHubDbContext`, dễ mock `IUnitOfWork` trong unit test (như `RegisterForEventTests`) và đảm bảo một use case chỉ gọi `SaveChangesAsync` đúng một lần.
   - **Lý do bỏ:** Bản thân `DbContext` đã cài sẵn mẫu Unit of Work & Identity Map; thêm `IUnitOfWork` tạo thêm một lớp bọc (boilerplate) và nếu dự án chỉ dùng EF Core mà không cần đổi ORM thì có thể làm code phức tạp hơn mức cần thiết.
