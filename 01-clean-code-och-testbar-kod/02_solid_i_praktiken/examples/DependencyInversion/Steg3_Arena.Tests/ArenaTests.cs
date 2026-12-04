using Steg3_Arena.Characters;
using Steg3_Arena.Fighting;
using Steg3_Arena.Weapons;

namespace Steg3_Arena.Tests;

public class ArenaTests
{
    [Fact]
    public void Fight_WithFixedDice_IsTheSameEveryTime()
    {
        // Troll level 2: 60 hp, slår 11 + 8 + 3 = 22. Mage level 2: 60 hp, slår 15 + 2 + 3 = 20.
        // Trollet slår först: 60 → 38 → 16 → 0 för magikern på runda 5. Magikern hinner två slag: trollet har 20 kvar.
        var arena = new Arena(new FixedDice(3));
        var grok = new Troll("Grok", level: 2, new Club());
        var merlin = new Mage("Merlin", level: 2, new Fireball());

        FightResult result = arena.Fight(grok, merlin);

        Assert.Same(grok, result.Winner);
        Assert.Equal(5, result.Rounds);
        Assert.Equal(20, grok.Health);
    }

    [Fact]
    public void Fight_RestoresHealthBeforeStarting()
    {
        var arena = new Arena(new FixedDice(3));
        var grok = new Troll("Grok", level: 2, new Club());
        var merlin = new Mage("Merlin", level: 2, new Fireball());

        arena.Fight(grok, merlin);
        FightResult rematch = arena.Fight(grok, merlin);

        Assert.Equal(5, rematch.Rounds);
    }

    [Fact]
    public void Fight_LogStartsWithBothFightersAndEndsWithWinner()
    {
        var arena = new Arena(new FixedDice(3));

        FightResult result = arena.Fight(new Troll("Grok", 2, new Club()), new Mage("Merlin", 2, new Fireball()));

        Assert.StartsWith("Grok (Troll, level 2, Klubba) möter Merlin (Mage, level 2, Eldklot)!", result.Log[0]);
        Assert.Equal("Grok vinner efter 5 rundor!", result.Log[^1]);
    }

    [Fact]
    public void RandomDice_IsASingleton()
    {
        Assert.Same(RandomDice.Instance, RandomDice.Instance);
    }

    [Fact]
    public void RandomDice_RollsOneToSix()
    {
        IDice dice = RandomDice.Instance;

        IEnumerable<int> rolls = Enumerable.Range(0, 1000).Select(_ => dice.Roll());

        Assert.All(rolls, roll => Assert.InRange(roll, 1, 6));
    }
}
