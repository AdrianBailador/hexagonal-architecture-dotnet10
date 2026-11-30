using HexagonalArchitecture.Core.Domain;
using HexagonalArchitecture.Core.Ports.Inbound;
using HexagonalArchitecture.Core.Tests.Fakes;
using HexagonalArchitecture.Core.UseCases;
using Xunit;

namespace HexagonalArchitecture.Core.Tests;

public class BookRoomInteractorTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Confirmed_booking_is_saved_and_notified()
    {
        var repository = new FakeBookingRepository();
        var notifier = new FakeBookingNotifier();
        var interactor = new BookRoomInteractor(repository, new FakeClock(Now), notifier);

        var roomId = Guid.NewGuid();
        var request = new BookRoomRequest(roomId, Now.AddHours(1), Now.AddHours(2), "alice@example.com");

        var result = await interactor.HandleAsync(request);

        Assert.Single(repository.Added);
        Assert.Equal(result.BookingId, repository.Added[0].Id);
        Assert.Single(notifier.Notified);
    }

    [Fact]
    public async Task Overlapping_booking_is_rejected_and_never_saved()
    {
        var repository = new FakeBookingRepository();
        var notifier = new FakeBookingNotifier();
        var interactor = new BookRoomInteractor(repository, new FakeClock(Now), notifier);

        var roomId = Guid.NewGuid();
        await interactor.HandleAsync(new BookRoomRequest(roomId, Now.AddHours(1), Now.AddHours(2), "alice@example.com"));

        var conflicting = new BookRoomRequest(roomId, Now.AddHours(1).AddMinutes(30), Now.AddHours(2).AddMinutes(30), "bob@example.com");

        await Assert.ThrowsAsync<DoubleBookingException>(() => interactor.HandleAsync(conflicting));

        Assert.Single(repository.Added);
        Assert.Single(notifier.Notified);
    }
}
