namespace HexagonalArchitecture.Core.Domain;

public sealed record TimeRange
{
    public DateTimeOffset Start { get; private set; }
    public DateTimeOffset End { get; private set; }

    public TimeRange(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start)
        {
            throw new ArgumentException("End must be after start.", nameof(end));
        }

        Start = start;
        End = end;
    }

    private TimeRange()
    {
    }

    public bool OverlapsWith(TimeRange other) =>
        Start < other.End && other.Start < End;
}
