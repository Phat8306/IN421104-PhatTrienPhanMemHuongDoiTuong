using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

var logger = new ConsoleLogger();

// Decorator pattern: wrap InMemoryClubRepository with LoggingClubRepository
IClubRepository innerClubRepository = new InMemoryClubRepository();
IClubRepository clubRepository = new LoggingClubRepository(innerClubRepository, logger);
var memberRepository = new InMemoryMemberRepository();
var eventRepository = new InMemoryEventRepository();

// Factory pattern: centralize creation of notification services
var notificationServiceFactory = new NotificationServiceFactory();
var emailNotifications = notificationServiceFactory.Create(NotificationChannel.Email);
var slackNotifications = notificationServiceFactory.Create(NotificationChannel.Slack);

// Observer pattern: subscribe observers for event creation notifications
var logNotifier = new LogNotifier(logger);
var emailNotifier = new EmailNotifier(memberRepository, emailNotifications);

var clubService = new ClubService(
    clubRepository,
    memberRepository,
    logger,
    notificationServiceFactory,
    emailNotifications,
    slackNotifications);
var eventService = new EventService(clubRepository, eventRepository);
eventService.Subscribe(logNotifier);
eventService.Subscribe(emailNotifier);
var reportService = new ReportService(clubRepository, memberRepository);

Console.WriteLine("=== EduHub Core Flow (Decorator + Observer) ===");
var club = clubService.CreateClub(
    "Tech Club",
    "Câu lạc bộ công nghệ",
    "president@gmail.com",
    NotificationChannel.Email);
clubService.AddMemberToClub(club.Id, "Nguyễn Văn A", "a@student.dthu.edu.vn");
eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 11, 20));

Console.WriteLine();
Console.WriteLine("=== Factory Pattern Demo ===");
foreach (var channel in Enum.GetValues<NotificationChannel>())
{
    var notifier = notificationServiceFactory.Create(channel);
    notifier.Send("demo@dthu.edu.vn", $"Hello via {channel}");
}

Console.WriteLine();
Console.WriteLine("=== Strategy Pattern Demo (Console) ===");
reportService.Generate(new ConsoleReportStrategy());

Console.WriteLine();
Console.WriteLine("=== Strategy Pattern Demo (CSV) ===");
reportService.Generate(new CsvReportStrategy());
