using EduHub.Ch01.Domain;

const string Separator = "========================================";

void PrintSection(string title)
{
    Console.WriteLine($"\n{Separator}\n{title}\n{Separator}");
}

PrintSection("Bước 1 — Tạo CLB");
var club = Club.Create("Tech Club", "Cộng đồng sinh viên yêu thích công nghệ và AI.");
Console.WriteLine($"CLB: {club.Name} — {club.Description}");

PrintSection("Bước 2 — Thêm thành viên");
var members = new[]
{
    Member.Create("An Nguyen", "an@example.test", "SV001"),
    Member.Create("Binh Tran", "binh@example.test", "SV002"),
    Member.Create("Chi Le", "chi@example.test", "SV003")
};

foreach (var member in members)
{
    club.AddMember(member);
    Console.WriteLine($"Đã thêm: {member} (hoạt động: {member.IsActive()})");
}

Console.WriteLine($"Tổng số thành viên: {club.MemberCount()}");

PrintSection("Bước 3 — Tạo sự kiện");
var workshop = Event.Create(club.Id, "Workshop AI", DateTime.UtcNow.AddDays(7), 50, isOnline: false);
Console.WriteLine($"Sự kiện: {workshop.Title}; sức chứa: {workshop.Capacity}; trực tuyến: {workshop.IsOnline}");

PrintSection("Bước 4 — Đăng ký và xác nhận");
var registrations = new List<Registration>();
foreach (var member in members.Take(2))
{
    if (!workshop.HasCapacity(registrations.Count))
    {
        Console.WriteLine($"Sự kiện đã đủ chỗ; không thể đăng ký {member.Name}.");
        continue;
    }

    var registration = Registration.Create(member.Id, workshop.Id);
    registrations.Add(registration);
    Console.WriteLine($"{member.Name}: trạng thái ban đầu {registration.Status}.");
    registration.Confirm();
    Console.WriteLine($"{member.Name}: trạng thái sau xác nhận {registration.Status}.");
}

PrintSection("Bước 5 — Check-in");
var checkIns = new List<CheckIn>
{
    CheckIn.Create(registrations[0], CheckInMethods.QrCode)
};
var checkedInMember = members.Single(member => member.Id == registrations[0].MemberId);
Console.WriteLine($"{checkedInMember.Name}: {checkIns[0].Summary()}");

PrintSection("Bước 6 — Báo cáo tham dự");
Console.WriteLine($"Số đăng ký: {registrations.Count}");
Console.WriteLine($"Số check-in: {checkIns.Count}");
Console.WriteLine("Danh sách người đã check-in:");
foreach (var checkIn in checkIns)
{
    var registration = registrations.Single(item => item.Id == checkIn.RegistrationId);
    var member = members.Single(item => item.Id == registration.MemberId);
    Console.WriteLine($"- {member.Name}");
}

Console.WriteLine($"\n{Separator}\nDemo hoàn tất.");
