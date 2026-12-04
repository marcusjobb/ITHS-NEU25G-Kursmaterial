using Steg3_Arena.Weapons;

namespace Steg3_Arena.Characters;

/// <summary>Svagast i armarna, men kan kasta spells. Svärd går bra, pilbåge ger kompileringsfel.</summary>
public sealed class Mage(string name, int level, IMageWeapon weapon) : Character(name, level, weapon)
{
    protected override int StrengthPerLevel => 1;
}
