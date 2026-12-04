using Steg3_Arena.Weapons;

namespace Steg3_Arena.Characters;

/// <summary>Starkast per level, men tar bara ett ITrollWeapon. Ett svärd går inte ens att skicka in.</summary>
public sealed class Troll(string name, int level, ITrollWeapon weapon) : Character(name, level, weapon)
{
    protected override int StrengthPerLevel => 4;
}
