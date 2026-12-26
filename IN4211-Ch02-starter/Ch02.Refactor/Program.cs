using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

var clubRepository = new InMemoryClubRepository();
var memberRepository = new InMemoryMemberRepository();
var eventRepository = new InMemoryEventRepository();
var logger = new ConsoleLogger();
var notificationServiceFactory = new NotificationServiceFactory();
var emailNotifications = notificationServiceFactory.Create(NotificationChannel.Email);
var slackNotifications = notificationServiceFactory.Create(NotificationChannel.Slack);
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

var club = clubService.CreateClub(
    "Tech Club",
    "Câu lạc bộ công nghệ",
    "president@gmail.com",
    NotificationChannel.Email);
clubService.AddMemberToClub(club.Id, "Nguyễn Văn A", "a@student.dthu.edu.vn");
eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 11, 20));

reportService.Generate(new ConsoleReportStrategy());
