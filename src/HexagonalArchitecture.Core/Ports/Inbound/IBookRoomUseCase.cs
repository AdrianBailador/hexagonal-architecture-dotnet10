namespace HexagonalArchitecture.Core.Ports.Inbound;

public interface IBookRoomUseCase
{
    Task<BookRoomResult> HandleAsync(BookRoomRequest request, CancellationToken ct = default);
}

public sealed record BookRoomRequest(Guid RoomId, DateTimeOffset Start, DateTimeOffset End, string BookedBy);

public sealed record BookRoomResult(Guid BookingId);
