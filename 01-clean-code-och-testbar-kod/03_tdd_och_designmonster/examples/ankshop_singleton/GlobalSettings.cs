namespace AnkSingleton;

// Klassisk Singleton: exakt en instans, global ingång. Och föränderlig, vilket är det som ställer till det.
public sealed class GlobalSettings
{
    private GlobalSettings() { }

    public static GlobalSettings Instance { get; } = new();

    public decimal FreeShippingFrom { get; set; } = 500m;
}
