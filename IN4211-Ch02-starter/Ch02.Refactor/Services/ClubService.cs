using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

/// <summary>Coordinates club creation and member enrollment.</summary>
public sealed class ClubService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IAppLogger _logger;
    private readonly INotificationServiceFactory _notificationServiceFactory;
    private readonly INotificationService _emailNotifications;
    private readonly INotificationService _slackNotifications;

    /// <summary>Creates a club service with its required dependencies.</summary>
    public ClubService(
        IClubRepository clubRepository,
        IMemberRepository memberRepository,
        IAppLogger logger,
        INotificationServiceFactory notificationServiceFactory,
        INotificationService emailNotifications,
        INotificationService slackNotifications)
    {
        _clubRepository = clubRepository ?? throw new ArgumentNullException(nameof(clubRepository));
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _notificationServiceFactory = notificationServiceFactory ?? throw new ArgumentNullException(nameof(notificationServiceFactory));
        _emailNotifications = emailNotifications ?? throw new ArgumentNullException(nameof(emailNotifications));
        _slackNotifications = slackNotifications ?? throw new ArgumentNullException(nameof(slackNotifications));
    }

    /// <summary>Creates and stores a club, then notifies its president.</summary>
    public Club CreateClub(
        string name,
        string description,
        string presidentEmail,
        NotificationChannel notificationChannel = NotificationChannel.Email)
    {
        var club = Club.Create(name, description);
        _clubRepository.Add(club);
        _logger.Info($"Club created: {club.Name}");
        _notificationServiceFactory
            .Create(notificationChannel)
            .Send(presidentEmail, $"Club created: {club.Name}");
        return club;
    }

    /// <summary>Adds a member to an existing club if it has room.</summary>
    public Member AddMemberToClub(Guid clubId, string memberName, string email)
    {
        var club = _clubRepository.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        var currentMembers = _memberRepository.GetByClubId(clubId);
        if (!club.HasRoom(currentMembers.Count))
            throw new InvalidOperationException("Club is full (max 50 members)");

        var member = new Member
        {
            Id = Guid.NewGuid(),
            Name = memberName,
            Email = email,
            ClubId = clubId
        };
        _memberRepository.Add(member);

        _logger.Info($"Member {memberName} joined {club.Name}");
        _emailNotifications.Send(email, $"Welcome to {club.Name}, {memberName}");
        _slackNotifications.Send(club.Name, $"{memberName} joined {club.Name}");
        return member;
    }
}
