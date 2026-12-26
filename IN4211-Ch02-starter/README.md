# Starter Ch02 — Refactoring EduHub với SOLID và Design Patterns

Điểm xuất phát của bài tập Ch02 (xem `de-bai.html` và `rubric.html`). Dự án build được ngay, nhưng `ClubManager` cố tình vi phạm SOLID.

## Việc cần làm

Các đoạn `// TODO` nằm ở:

- `Ch02.Refactor/ClubManager.cs`: danh sách TODO 1 đến 5 ở đầu file, TODO Factory/Observer/Strategy/Decorator ngay tại method liên quan.
- `Ch02.Refactor/Domain/Club.cs`, `Domain/Event.cs`: hoàn thiện `Create`, `HasRoom`, `Register`, `CheckIn`.
- `Ch02.Refactor.Tests/DomainTests.cs`: bỏ `Skip` và viết thân test theo mẫu Arrange-Act-Assert.

## Lệnh

```bash
dotnet build Ch02.Refactor.sln
dotnet test Ch02.Refactor.sln
dotnet run --project Ch02.Refactor
```

## Bước 1 — Chuẩn bị repo, nhánh và chạy thử

Nếu tạo repo GitHub riêng cho Ch02, chạy tại thư mục này và thay placeholder bằng thông tin repo:

```bash
git init
git add .
git commit -m "chore: import ch02 starter"
git branch -M main
git remote add origin https://github.com/<ten-tai-khoan>/EduHub-Ch02-<MSSV>.git
git push -u origin main
git switch -c feature/solid-refactor
```

Nếu dùng tiếp repo Chương 1, chạy các lệnh Git từ thư mục gốc của repo để chỉ đưa starter Ch02 lên `main`:

```bash
git add -- IN4211-Ch02-starter
git commit -m "chore: import ch02 starter"
git push origin main
git switch -c feature/solid-refactor
```

Sau đó chạy ba lệnh trong mục Lệnh ở trên. Baseline của starter: build thành công; test có 1 Passed và 6 Skipped; demo in thông báo Gmail, báo cáo `Club: Tech Club | Members: 1` và danh sách TODO. File `club-log.txt` được tạo khi chạy demo nhưng đã nằm trong `.gitignore`.

## Nộp bài

Làm trên nhánh `feature/solid-refactor`, commit theo Conventional Commits, rebase lên `main` rồi mở Pull Request (mô tả: what, why, how to test).
