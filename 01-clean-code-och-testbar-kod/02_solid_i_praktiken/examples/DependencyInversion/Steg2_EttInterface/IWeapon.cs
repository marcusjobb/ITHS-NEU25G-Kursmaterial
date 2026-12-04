namespace Steg2_EttInterface;

/// <summary>
/// Abstraktionen. Hero beror på den här, och vapnen implementerar den.
/// Båda pilarna pekar nu mot abstraktionen: det är Dependency Inversion.
/// </summary>
public interface IWeapon
{
    string Name { get; }
    int BaseDamage { get; }
}
