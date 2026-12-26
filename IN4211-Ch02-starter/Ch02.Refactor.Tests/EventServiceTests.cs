using EduHub.Ch02.Domain;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

namespace Ch02.Refactor.Tests;

public class EventServiceTests
{
    [Fact]
    public void CreateEvent_WithSubscribedObserver_NotifiesWithEventAndClub()
    {
        // Arrange
        var club = Club.Create("Tech Club", "Technology club");
        var clubRepository = new InMemoryClubRepository();
        clubRepository.Add(club);
        var eventService = new EventService(clubRepository, new InMemoryEventRepository());
        var observer = new RecordingEventObserver();
        eventService.Subscribe(observer);

        // Act
        var createdEvent = eventService.CreateEvent(club.Id, "Workshop", DateTime.UtcNow);

        // Assert
        Assert.Same(createdEvent, observer.Event);
        Assert.Same(club, observer.Club);
    }

    [Fact]
    public void CreateEvent_AfterUnsubscribe_DoesNotNotifyObserver()
    {
        // Arrange
        var club = Club.Create("Tech Club", "Technology club");
        var clubRepository = new InMemoryClubRepository();
        clubRepository.Add(club);
        var eventService = new EventService(clubRepository, new InMemoryEventRepository());
        var observer = new RecordingEventObserver();
        eventService.Subscribe(observer);
        var removed = eventService.Unsubscribe(observer);

        // Act
        eventService.CreateEvent(club.Id, "Workshop", DateTime.UtcNow);

        // Assert
        Assert.True(removed);
        Assert.Null(observer.Event);
        Assert.Null(observer.Club);
    }

    private sealed class RecordingEventObserver : IEventObserver
    {
        public Event? Event { get; private set; }

        public Club? Club { get; private set; }

        public void OnEventCreated(Event ev, Club club)
        {
            Event = ev;
            Club = club;
        }
    }
}
