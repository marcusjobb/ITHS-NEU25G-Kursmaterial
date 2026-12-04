namespace Steg3_Arena.Fighting;

/// <summary>
/// En klassisk Singleton: privat konstruktor och en enda instans via <see cref="Instance"/>.
/// Lazy&lt;T&gt; skapar instansen första gången den behövs och är trådsäker.
///
/// Det viktiga: ingen annan klass skriver RandomDice.Instance. Bara Program.cs (composition root) gör det,
/// och skickar sedan in den som ett IDice. Därför kan testerna använda en fejkad tärning i stället.
/// En Singleton som anropas direkt inifrån Arena hade varit ett dolt beroende, precis som new Sword() i steg 1.
/// </summary>
public sealed class RandomDice : IDice
{
    private const int Sides = 6;

    private static readonly Lazy<RandomDice> instance = new(() => new RandomDice());

    private RandomDice()
    {
    }

    public static RandomDice Instance => instance.Value;

    public int Roll() => Random.Shared.Next(1, Sides + 1);
}
