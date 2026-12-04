using Steg3_Arena.Weapons;

namespace Steg3_Arena.Characters;

/// <summary>Mittemellan i styrka. Bär svärd eller pilbåge.</summary>
public sealed class Archer(string name, int level, IArcherWeapon weapon) : Character(name, level, weapon)
{
    protected override int StrengthPerLevel => 2;
}
