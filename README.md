# Hexagonal Architecture — .NET 10

A runnable Ports & Adapters (Hexagonal Architecture) sample: a room-booking API that rejects double bookings.

Companion repository for [Lesson 2 of Software Architecture Fundamentals](https://adrianbailador.github.io/courses/01-software-architecture-fundamentals).

## The shape

```
HexagonalArchitecture.Core                     <- the hexagon: domain + ports + use cases
  Domain/                            Booking, TimeRange, domain exceptions
  Ports/Inbound/                     IBookRoomUseCase (what the app offers)
  Ports/Outbound/                    IBookingRepository, IClock, IBookingNotifier (what the app needs)
  UseCases/                          BookRoomInteractor (orchestrates, depends only on ports)

HexagonalArchitecture.Adapters.Persistence     <- driven adapter: EF Core (InMemory provider)
HexagonalArchitecture.Adapters.Infrastructure  <- driven adapter: system clock + console notifier
HexagonalArchitecture.Api                      <- driving adapter: minimal API
```

`HexagonalArchitecture.Core` has no reference to EF Core, ASP.NET Core, or either adapter project. It only knows its own ports. Swap `HexagonalArchitecture.Adapters.Persistence` for a SQL Server or Postgres implementation and nothing in `Core` changes — that's the whole point of the pattern, and it's enforced by a test, not just a README claim.

## The rule

A room cannot have two overlapping bookings, and you cannot book a room in the past. Both rules live in `Booking.Create(...)` in the domain — not in the API layer, not in the repository.

Back-to-back bookings (one ending exactly when the next starts) are explicitly allowed. An early draft of `TimeRange.OverlapsWith` used `<=` instead of `<` and rejected every back-to-back booking as a conflict — see `TimeRangeTests.Back_to_back_ranges_do_not_overlap` for the regression test that would catch it again.

## Running it

```bash
dotnet run --project src/HexagonalArchitecture.Api
```

```bash
curl -X POST http://localhost:5000/bookings \
  -H "Content-Type: application/json" \
  -d '{"roomId":"11111111-1111-1111-1111-111111111111","start":"2026-12-01T09:00:00Z","end":"2026-12-01T10:00:00Z","bookedBy":"alice@example.com"}'
```

## Testing

```bash
dotnet test
```

- `HexagonalArchitecture.Core.Tests` — domain rules and the use case, against fake adapters.
- `HexagonalArchitecture.ArchitectureTests` — the Dependency Rule enforced by reflection, plus a test that fails the build if an outbound port's signature exposes `IQueryable` — a leaky port in disguise.

## License

MIT
