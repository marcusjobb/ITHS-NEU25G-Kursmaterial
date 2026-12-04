using Steg3_Arena.Characters;
using Steg3_Arena.Weapons;

namespace Steg3_Arena.Tests;

public class CharacterTests
{
    [Theory]
    [InlineData(1, 4)]
    [InlineData(5, 20)]
    public void Troll_StrengthGrowsWithLevel(int level, int expectedStrength)
    {
        var troll = new Troll("Grok", level, new Club());

        Assert.Equal(expectedStrength, troll.Strength);
    }

    [Fact]
    public void Attack_IsWeaponPlusStrengthPlusDice()
    {
        var troll = new Troll("Grok", level: 3, new Club());
        var target = new Archer("Tilde", level: 3, new Bow());

        int damage = troll.Attack(target, new FixedDice(4));

        Assert.Equal(11 + 12 + 4, damage);
        Assert.Equal(70 - 27, target.Health);
    }

    [Fact]
    public void Mage_CanUseSwordAndSpells()
    {
        var target = new Troll("Grok", level: 1, new Club());

        int withSword = new Mage("Sigrid", level: 2, new Sword()).Attack(target, new FixedDice(1));
        int withSpell = new Mage("Merlin", level: 2, new Fireball()).Attack(target, new FixedDice(1));

        Assert.Equal(8 + 2 + 1, withSword);
        Assert.Equal(15 + 2 + 1, withSpell);
    }

    [Fact]
    public void Health_NeverGoesBelowZero()
    {
        var troll = new Troll("Grok", level: 10, new Club());
        var target = new Mage("Merlin", level: 1, new Fireball());

        troll.Attack(target, new FixedDice(6));

        Assert.Equal(0, target.Health);
        Assert.False(target.IsAlive);
    }

    [Fact]
    public void Level_MustBeAtLeastOne()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Archer("Tilde", level: 0, new Bow()));
    }
}
