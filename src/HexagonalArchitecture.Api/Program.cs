using Microsoft.AspNetCore.Mvc;
using HexagonalArchitecture.Adapters.Infrastructure;
using HexagonalArchitecture.Adapters.Persistence;
using HexagonalArchitecture.Core.Domain;
using HexagonalArchitecture.Core.Ports.Inbound;
using HexagonalArchitecture.Core.UseCases;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddPersistenceAdapter();
builder.Services.AddInfrastructureAdapters();
builder.Services.AddScoped<IBookRoomUseCase, BookRoomInteractor>();

var app = builder.Build();

app.MapOpenApi();

app.MapPost("/bookings", async (
    [FromBody] BookRoomRequest request,
    IBookRoomUseCase useCase,
    CancellationToken ct) =>
{
    try
    {
        var result = await useCase.HandleAsync(request, ct);
        return Results.Created($"/bookings/{result.BookingId}", result);
    }
    catch (DoubleBookingException ex)
    {
        return Results.Conflict(new { error = ex.Message });
    }
    catch (BookingInPastException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/rooms/{roomId:guid}/bookings", async (
    Guid roomId,
    HexagonalArchitecture.Core.Ports.Outbound.IBookingRepository repository,
    CancellationToken ct) =>
{
    var bookings = await repository.GetByRoomIdAsync(roomId, ct);
    return Results.Ok(bookings.Select(b => new
    {
        b.Id,
        b.RoomId,
        b.BookedBy,
        b.Range.Start,
        b.Range.End,
    }));
});

app.Run();
