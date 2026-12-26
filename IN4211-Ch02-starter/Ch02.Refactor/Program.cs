using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

var clubRepository = new InMemoryClubRepository();
var memberRepository = new InMemoryMemberRepository();
var eventRepository = new InMemoryEventRepository();
var logger = new ConsoleLogger();
var emailNotifications = new EmailNotificationService();
var slackNotifications = new SlackNotificationService();
var logNotifier = new LogNotifier(logger);
var emailNotifier = new EmailNotifier(memberRepository, emailNotifications);

var clubService = new ClubService(
    clubRepository,
    memberRepository,
    logger,
    emailNotifications,
    slackNotifications);
var eventService = new EventService(clubRepository, eventRepository);
eventService.Subscribe(logNotifier);
eventService.Subscribe(emailNotifier);
var reportService = new ReportService(clubRepository, memberRepository);

var club = clubService.CreateClub(
    "Tech Club",
    "Câu lạc bộ công nghệ",
    "president@gmail.com");
clubService.AddMemberToClub(club.Id, "Nguyễn Văn A", "a@student.dthu.edu.vn");
eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 11, 20));

foreach (var statistics in reportService.GetClubStatistics())
{
    Console.WriteLine($"Club: {statistics.ClubName} | Members: {statistics.MemberCount}");
}
