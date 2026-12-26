# EduHub Ch02 — Refactoring với SOLID và Design Patterns

Dự án refactored từ `ClubManager` ban đầu của EduHub nhằm tuân thủ các nguyên tắc SOLID và áp dụng 4 Design Pattern trọng tâm: **Factory**, **Decorator**, **Strategy**, **Observer**.

## 1. Tóm tắt phân tích vi phạm SOLID

Chi tiết đầy đủ (kèm số dòng trong `ClubManager.cs` ban đầu, hậu quả và đề xuất sửa) được ghi tại [`docs/solid-analysis.md`](docs/solid-analysis.md):

| # | Vị trí / Method trong `ClubManager` | Nguyên tắc | Tóm tắt vấn đề |
| --- | --- | --- | --- |
| 1 | `CreateClub` (dòng 35–63) | **SRP** | Vừa kiểm tra tên, lưu CLB, ghi log file, vừa chọn và gửi thông báo. |
| 2 | `CreateClub` (dòng 52–63) | **OCP** | Chuỗi `if/else` theo đuôi email (`@gmail.com`, `@yahoo.com`) khiến việc thêm kênh mới phải sửa code cũ. |
| 3 | Ghi log ở dòng 48, 79, 94, 111 | **DIP** | Gọi trực tiếp `File.AppendAllText` và phụ thuộc đường dẫn `_logFilePath`. |
| 4 | `AddMemberToClub` (dòng 67–83) | **SRP, DIP** | Trộn lẫn nghiệp vụ giới hạn 50 thành viên, lưu trữ, ghi file và gọi thẳng `Console.WriteLine`. |
| 5 | `CreateEvent` (dòng 88–97) | **SRP, OCP** | Tự lặp danh sách thành viên để gửi thông báo ngay trong luồng tạo sự kiện. |
| 6 | `PrintClubReport` (dòng 103–111) | **SRP, OCP** | Vừa tổng hợp số liệu, vừa định dạng in Console, vừa ghi log file. |

## 2. Sơ đồ lớp cho 4 Design Pattern

### Factory Pattern (Creational)

```mermaid
classDiagram
    class NotificationChannel {
        <<enumeration>>
        Email
        Sms
        Slack
    }
    class INotificationService {
        <<interface>>
        +Send(to: string, message: string) void
    }
    class EmailNotificationService {
        +Send(to: string, message: string) void
    }
    class SmsNotificationService {
        +Send(to: string, message: string) void
    }
    class SlackNotificationService {
        +Send(to: string, message: string) void
    }
    class INotificationServiceFactory {
        <<interface>>
        +Create(channel: NotificationChannel) INotificationService
    }
    class NotificationServiceFactory {
        +Create(channel: NotificationChannel) INotificationService
    }
    class ClubService

    INotificationService <|.. EmailNotificationService
    INotificationService <|.. SmsNotificationService
    INotificationService <|.. SlackNotificationService
    INotificationServiceFactory <|.. NotificationServiceFactory
    NotificationServiceFactory ..> NotificationChannel : uses
    NotificationServiceFactory ..> EmailNotificationService : creates
    NotificationServiceFactory ..> SmsNotificationService : creates
    NotificationServiceFactory ..> SlackNotificationService : creates
    ClubService --> INotificationServiceFactory : injects
```

### Decorator Pattern (Structural)

```mermaid
classDiagram
    class IClubRepository {
        <<interface>>
        +Add(club: Club) void
        +GetAll() IReadOnlyList~Club~
        +GetById(id: Guid) Club?
    }
    class InMemoryClubRepository {
        -List~Club~ _clubs
        +Add(club: Club) void
        +GetAll() IReadOnlyList~Club~
        +GetById(id: Guid) Club?
    }
    class LoggingClubRepository {
        -IClubRepository _inner
        -IAppLogger _logger
        +Add(club: Club) void
        +GetAll() IReadOnlyList~Club~
        +GetById(id: Guid) Club?
    }
    class IAppLogger {
        <<interface>>
        +Info(message: string) void
    }
    class ClubService

    IClubRepository <|.. InMemoryClubRepository
    IClubRepository <|.. LoggingClubRepository
    LoggingClubRepository o--> IClubRepository : wraps
    LoggingClubRepository --> IAppLogger : logs with
    ClubService --> IClubRepository : injects
```

### Strategy Pattern (Behavioral)

```mermaid
classDiagram
    class IReportStrategy {
        <<interface>>
        +Name: string
        +Render(statistics: IReadOnlyList~ClubStatistics~) void
    }
    class ConsoleReportStrategy {
        +Name: string
        +Render(statistics: IReadOnlyList~ClubStatistics~) void
    }
    class CsvReportStrategy {
        +Name: string
        +Render(statistics: IReadOnlyList~ClubStatistics~) void
    }
    class ReportService {
        +GetClubStatistics() IReadOnlyList~ClubStatistics~
        +Generate(strategy: IReportStrategy) void
    }

    IReportStrategy <|.. ConsoleReportStrategy
    IReportStrategy <|.. CsvReportStrategy
    ReportService ..> IReportStrategy : delegates formatting
```

### Observer Pattern (Behavioral)

```mermaid
classDiagram
    class IEventObserver {
        <<interface>>
        +OnEventCreated(ev: Event, club: Club) void
    }
    class LogNotifier {
        -IAppLogger _logger
        +OnEventCreated(ev: Event, club: Club) void
    }
    class EmailNotifier {
        -IMemberRepository _memberRepository
        -INotificationService _notifications
        +OnEventCreated(ev: Event, club: Club) void
    }
    class EventService {
        -List~IEventObserver~ _observers
        +Subscribe(observer: IEventObserver) void
        +Unsubscribe(observer: IEventObserver) bool
        +CreateEvent(clubId: Guid, title: string, date: DateTime) Event
    }

    IEventObserver <|.. LogNotifier
    IEventObserver <|.. EmailNotifier
    EventService o--> IEventObserver : notifies
```

## 3. Vì sao chọn từng pattern cho EduHub?

- **Factory (`INotificationServiceFactory`):** Trước khi refactor, `ClubManager.CreateClub` dùng chuỗi `if/else` để kiểm tra đuôi email và tự gửi thông báo. Factory gom logic chọn kênh (`Email`, `Sms`, `Slack`) vào một nơi duy nhất, giúp `ClubService` và `Program.cs` chỉ làm việc với `INotificationService`. Khi EduHub thêm kênh mới (như push notification), ta không phải sửa code điều phối.
- **Decorator (`LoggingClubRepository`):** EduHub cần ghi log mọi thao tác thêm/đọc CLB mà không làm bẩn `InMemoryClubRepository` (hoặc sau này là repository kết nối database). Decorator bọc `IClubRepository` qua interface nên có thể bật/tắt logging ngay tại `Program.cs` mà không cần sửa bất kỳ service nào.
- **Strategy (`IReportStrategy`):** Trước đây `PrintClubReport` khóa cứng việc in báo cáo ra Console. Strategy cho phép `ReportService` chỉ tập trung gom số liệu `ClubStatistics`, còn việc xuất báo cáo (`ConsoleReportStrategy`, `CsvReportStrategy`) được truyền vào lúc chạy. Thêm định dạng mới như JSON hay PDF chỉ cần tạo class mới cài `IReportStrategy`.
- **Observer (`IEventObserver`):** Khi CLB tạo sự kiện mới, hệ thống cần đồng thời ghi log (`LogNotifier`) và gửi email cho thành viên (`EmailNotifier`), thậm chí sau này thêm SMS hoặc push notification. Observer tách luồng tạo sự kiện trong `EventService` khỏi các tác vụ thông báo thông qua `Subscribe`/`Unsubscribe`, giúp mở rộng hành vi phản hồi mà không sửa `EventService`.

## 4. Cấu trúc thư mục

```text
IN4211-Ch02-starter/
├── Ch02.Refactor/
│   ├── Domain/                (Club, Member, Event)
│   ├── Logging/               (IAppLogger, ConsoleLogger)
│   ├── Notifications/         (INotificationService, Email/Sms/Slack, NotificationChannel, NotificationServiceFactory)
│   ├── Patterns/
│   │   ├── Observers/         (IEventObserver, LogNotifier, EmailNotifier)
│   │   └── Strategies/        (IReportStrategy, ConsoleReportStrategy, CsvReportStrategy)
│   ├── Repositories/          (IClubRepository, IMemberRepository, IEventRepository, InMemory*, LoggingClubRepository)
│   ├── Services/              (ClubService, EventService, ReportService, ClubStatistics)
│   └── Program.cs             (Composition root & demo 4 pattern)
├── Ch02.Refactor.Tests/       (DomainTests, EventServiceTests)
├── docs/
│   └── solid-analysis.md
└── README.md
```

## 5. Cách build, chạy và kiểm thử

Chạy tại thư mục `IN4211-Ch02-starter`:

```bash
dotnet build Ch02.Refactor.sln
dotnet test Ch02.Refactor.sln
dotnet run --project Ch02.Refactor
```
