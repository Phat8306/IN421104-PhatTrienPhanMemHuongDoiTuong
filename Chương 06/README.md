# EduHub Ch06 — Production-Ready: Testing, Docker & CI/CD

![CI](https://github.com/Phat8306/IN421104-PhatTrienPhanMemHuongDoiTuong/actions/workflows/ci.yml/badge.svg)

Phiên bản EduHub hoàn thiện theo yêu cầu **production-ready**: kiểm thử tự động (unit test + integration test + code coverage), đóng gói Docker multi-stage Alpine, điều phối Docker Compose với `.env` và healthcheck, cùng pipeline CI/CD GitHub Actions đẩy image lên `ghcr.io`.

## Chạy test

Chạy tại thư mục `Chương 06`:

```bash
# Chạy toàn bộ test và thu thập coverage (Cobertura)
dotnet test EduHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage

# Xuất báo cáo HTML (cài reportgenerator một lần nếu chưa có)
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"./coverage/**/coverage.cobertura.xml" -targetdir:"./coverage/html" -reporttypes:Html
```

Kết quả hiện tại: **39/39 Passed, 0 Failed, 0 Skipped**.

## Coverage

Kết quả đo bằng Coverlet (`XPlat Code Coverage`):

- **Tổng Line Coverage:** **76.74%** (472 / 615 dòng) — **Branch Coverage:** 51.11%
  - `EduHub.Domain`: **96.36%**
  - `EduHub.Application`: **95.79%**
  - `EduHub.Infrastructure`: **71.61%**
  - `EduHub.API`: **66.34%**

### Một số phần chưa được test (kèm lý do)
- `EventsController` (`Delete`, `GenerateQr`, `CheckIn`): integration test trong bài tập tập trung vào `/api/clubs`; các luồng QR và check-in đã được kiểm thử ở tầng Application/Domain (`CheckInServiceTests`, `QrTokenServiceTests`, `CheckInTests`).
- Một số phương thức hạ tầng EF Core (`RegistrationRepository`, `CheckInRepository.AddAsync`, `RefreshTokenStore.RevokeAllAsync`, `AccountRepository.FindByIdAsync`): chủ yếu là lời gọi ORM trực tiếp, cần kiểm thử với PostgreSQL thật ở tầng E2E.
- `Program.cs` (một phần nhánh cấu hình PostgreSQL thật): trong môi trường test dùng EF Core InMemory qua `WebApplicationFactory`.

## Chạy bằng Docker

```bash
# 1. Tạo file .env từ mẫu và thay JwtSettings__Secret (>= 32 ký tự)
cp .env.example .env

# 2. Build và khởi chạy api + postgres
docker compose up -d --build

# 3. Kiểm tra trạng thái healthy và healthcheck endpoint
docker compose ps
curl http://localhost:8080/healthz
```

- **API:** `http://localhost:8080`
- **Swagger UI:** `http://localhost:8080/swagger`
- **Image multi-stage:**
  ```bash
  docker build -f EduHub.API/Dockerfile -t eduhub-api .
  docker images eduhub-api
  ```

## CI/CD (GitHub Actions)

Workflow `.github/workflows/ci.yml` gồm 2 job:
- `build-test`: chạy `restore → build → test` kèm thu coverage và upload artifact cho mọi push / Pull Request vào `main`.
- `push-image`: phụ thuộc `build-test`, chỉ chạy khi push trực tiếp lên `main`, đăng nhập `ghcr.io` bằng `secrets.GITHUB_TOKEN` và push image `ghcr.io/phat8306/eduhub-api` với thẻ `latest` và SHA commit.
