using Microsoft.AspNetCore.Mvc;
using RoomBooking.Adapters.Infrastructure;
using RoomBooking.Adapters.Persistence;
using RoomBooking.Core.Domain;
using RoomBooking.Core.Ports.Inbound;
using RoomBooking.Core.UseCases;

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
    RoomBooking.Core.Ports.Outbound.IBookingRepository repository,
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
