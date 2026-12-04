namespace Steg3_Arena.Weapons;

/// <summary>En spell. För arenan är den bara ännu ett vapen, och det är hela poängen.</summary>
public sealed class Fireball : IMageWeapon
{
    public string Name => "Eldklot";
    public int BaseDamage => 15;
}
