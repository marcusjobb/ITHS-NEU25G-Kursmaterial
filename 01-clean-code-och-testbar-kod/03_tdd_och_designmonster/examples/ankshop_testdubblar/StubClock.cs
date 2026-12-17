namespace AnkDoubles;

// STUB: klockan står still.
public sealed class StubClock(DateOnly today) : IClock
{
    public DateOnly Today => today;
}
