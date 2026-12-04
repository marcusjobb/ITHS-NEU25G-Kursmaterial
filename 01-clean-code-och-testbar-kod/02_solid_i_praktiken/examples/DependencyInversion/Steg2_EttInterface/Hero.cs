namespace Steg2_EttInterface;

/// <summary>
/// Samma hjälte som i steg 1, med en enda skillnad: vapnet kommer in genom konstruktorn
/// (constructor injection). Hero vet inte längre vilket vapen det är, bara att det är ett IWeapon.
/// </summary>
public class Hero
{
    private const int StrengthPerLevel = 2;

    private readonly IWeapon weapon;

    public Hero(string name, int level, IWeapon weapon)
    {
        Name = name;
        Level = level;
        this.weapon = weapon;
    }

    public string Name { get; }
    public int Level { get; }

    public int Strength => Level * StrengthPerLevel;

    public int Attack() => weapon.BaseDamage + Strength;

    public string Describe() => $"{Name} (level {Level}) slår med {weapon.Name} för {Attack()} i skada.";
}
