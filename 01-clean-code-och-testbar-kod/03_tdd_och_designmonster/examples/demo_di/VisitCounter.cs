namespace DiDemo;

// Singleton: en enda instans för hela programmet, så räknaren minns mellan "förfrågningar".
public class VisitCounter : IVisitCounter
{
    private int _count;

    public int Next() => ++_count;
}
