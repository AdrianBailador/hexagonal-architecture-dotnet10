using HexagonalArchitecture.Core.Domain;
using Xunit;

namespace HexagonalArchitecture.Core.Tests;

public class TimeRangeTests
{
    private static readonly DateTimeOffset Nine = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Ten = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Eleven = new(2026, 12, 1, 11, 0, 0, TimeSpan.Zero);

    [Fact]
    public void End_must_be_after_start()
    {
        Assert.Throws<ArgumentException>(() => new TimeRange(Ten, Nine));
    }

    [Fact]
    public void Identical_ranges_overlap()
    {
        var a = new TimeRange(Nine, Ten);
        var b = new TimeRange(Nine, Ten);

        Assert.True(a.OverlapsWith(b));
    }

    [Fact]
    public void Partially_overlapping_ranges_overlap()
    {
        var a = new TimeRange(Nine, Ten);
        var b = new TimeRange(Nine.AddMinutes(30), Eleven);

        Assert.True(a.OverlapsWith(b));
    }

    [Fact]
    public void Back_to_back_ranges_do_not_overlap()
    {
        // 9:00-10:00 and 10:00-11:00 share an instant, not a conflict.
        // An early draft used `<=` here and rejected every back-to-back booking.
        var morning = new TimeRange(Nine, Ten);
        var nextHour = new TimeRange(Ten, Eleven);

        Assert.False(morning.OverlapsWith(nextHour));
        Assert.False(nextHour.OverlapsWith(morning));
    }

    [Fact]
    public void Disjoint_ranges_do_not_overlap()
    {
        var morning = new TimeRange(Nine, Ten);
        var afternoon = new TimeRange(Ten.AddHours(3), Eleven.AddHours(3));

        Assert.False(morning.OverlapsWith(afternoon));
    }
}
