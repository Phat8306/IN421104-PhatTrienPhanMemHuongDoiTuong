# Sơ đồ lớp sơ bộ — EduHub

Các thuộc tính định danh dùng `Id` làm khóa chính. Những thuộc tính `ClubId`, `MemberId`, `EventId` và `RegistrationId` được ghi chú là khóa ngoại (FK). Quan hệ thành viên CLB là nhiều-nhiều; `Registration` là lớp nối cho quan hệ Member–Event.

```mermaid
classDiagram
    class Member {
        +Guid Id PK
        +string Name
        +string Email
        +string StudentCode
        +DateTime JoinedAt
        +bool IsActive()
    }

    class Club {
        +Guid Id PK
        +string Name
        +string Description
        +DateTime CreatedAt
        +IReadOnlyList~Member~ Members
        +void AddMember(Member)
        +int MemberCount()
    }

    class Event {
        +Guid Id PK
        +Guid ClubId FK
        +string Title
        +DateTime Date
        +int Capacity
        +bool IsOnline
        +bool HasCapacity(int registeredCount)
    }

    class Registration {
        +Guid Id PK
        +Guid MemberId FK
        +Guid EventId FK
        +DateTime RegisteredAt
        +string Status
        +void Confirm()
        +void Cancel()
    }

    class CheckIn {
        +Guid Id PK
        +Guid RegistrationId FK
        +DateTime CheckedInAt
        +string Method
        +string Summary()
    }

    Club "1" --> "*" Event : ClubId FK
    Club "*" -- "*" Member : thành viên
    Member "1" --> "*" Registration : MemberId FK
    Event "1" --> "*" Registration : EventId FK
    Registration "1" --> "0..1" CheckIn : RegistrationId FK
```

Mỗi `Registration` thuộc đúng một `Member` và một `Event`; mỗi `CheckIn` thuộc đúng một `Registration`, và một đăng ký có thể chưa có hoặc có một lượt check-in. Quan hệ nhiều-nhiều giữa `Club` và `Member` được thể hiện trực tiếp theo phạm vi 5 class yêu cầu.
