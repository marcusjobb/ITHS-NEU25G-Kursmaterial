namespace Steg3_Arena.Weapons;

/// <summary>Svärdet kan bäras av både magiker och bågskytt, därför implementerar det båda gränssnitten.</summary>
public sealed class Sword : IMageWeapon, IArcherWeapon
{
    public string Name => "Svärd";
    public int BaseDamage => 8;
}
