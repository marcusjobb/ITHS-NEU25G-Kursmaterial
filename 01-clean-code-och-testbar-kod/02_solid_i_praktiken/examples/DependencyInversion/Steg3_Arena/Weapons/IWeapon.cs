namespace Steg3_Arena.Weapons;

/// <summary>Allt som går att slå eller skjuta med, även en spell.</summary>
public interface IWeapon
{
    string Name { get; }
    int BaseDamage { get; }
}
