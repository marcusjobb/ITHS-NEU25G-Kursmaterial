using Steg3_Arena.Fighting;
using Steg3_Arena.Weapons;

namespace Steg3_Arena.Characters;

/// <summary>
/// Gemensamt för alla figurer i arenan. Figuren får sitt vapen utifrån och vet bara att det är ett IWeapon.
/// Vilka vapen som är tillåtna bestämmer subklassens konstruktor.
/// </summary>
public abstract class Character
{
    private const int BaseHealth = 40;
    private const int HealthPerLevel = 10;

    private readonly IWeapon weapon;

    protected Character(string name, int level, IWeapon weapon)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);

        Name = name;
        Level = level;
        this.weapon = weapon;
        Health = MaxHealth;
    }

    public string Name { get; }
    public int Level { get; }
    public int MaxHealth => BaseHealth + Level * HealthPerLevel;
    public int Health { get; private set; }
    public bool IsAlive => Health > 0;
    public string WeaponName => weapon.Name;

    /// <summary>Styrkan växer med level. Hur mycket bestämmer varje klass.</summary>
    public int Strength => Level * StrengthPerLevel;

    protected abstract int StrengthPerLevel { get; }

    public int Attack(Character target, IDice dice)
    {
        int damage = weapon.BaseDamage + Strength + dice.Roll();
        target.TakeDamage(damage);
        return damage;
    }

    public void RestoreHealth() => Health = MaxHealth;

    private void TakeDamage(int damage) => Health = Math.Max(Health - damage, 0);
}
