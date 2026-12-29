# Ch01 — Phân tích yêu cầu và Domain Modeling EduHub

Bài tập chương 1 của IN4211, chấm theo HĐ1.3 (bài tập chương), liên quan CLO1, CLO4, CLO5.
Nội dung gồm user stories cho 3 vai trò, sơ đồ 5 lớp domain, các domain class C# và demo console
luồng đăng ký sự kiện, xác nhận và check-in.

## Cấu trúc

- `docs/user-stories.md`: 5 story, phân loại theo Sinh viên, Ban CLB và Admin.
- `docs/class-diagram.md`: sơ đồ Mermaid với thuộc tính, khóa ngoại và bội số quan hệ.
- `Ch01.Console/Domain/`: 5 domain class với factory, kiểm tra đầu vào và hành vi nghiệp vụ.
- `Ch01.Console/Program.cs`: demo tạo CLB, thành viên, sự kiện, đăng ký, xác nhận, check-in và báo cáo.

Đề bài đầy đủ và rubric: `../de-bai.html`, `../rubric.html`.

## Chạy và build

```bash
dotnet build Ch01.Console.sln
dotnet run --project Ch01.Console
```

Starter build được ngay khi chưa làm (các class còn trống). Khi hoàn thành, chương trình phải in:
thông tin thành viên, thông tin CLB, thông tin sự kiện (số đăng ký / sức chứa), thông tin check-in và báo cáo tham dự.

## Nộp bài

```bash
git switch -c ch01/<MSSV>
git add .
git commit -m "feat(domain): add Member and Club"
git push -u origin ch01/<MSSV>
```

Mở Pull Request về `main`, tag giảng viên, mô tả đủ what, why, how to test.
Tạo ít nhất 3 commit theo Conventional Commits (`type(scope): subject`), viết message bằng tiếng Anh.

## Tài liệu tham khảo

- [C# classes](https://learn.microsoft.com/dotnet/csharp/fundamentals/types/classes)
- [C# properties](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/properties)
- [C# constructors](https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/constructors)
- [Conventional Commits](https://www.conventionalcommits.org/vi/v1.0.0/)
