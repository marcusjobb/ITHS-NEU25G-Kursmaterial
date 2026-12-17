namespace AnkSingleton;

// "Så slipper jag skicka runt kundvagnen." I Blazor Server delas den av ALLA besökare.
public static class StaticCart
{
    public static List<string> Items { get; } = [];
}
