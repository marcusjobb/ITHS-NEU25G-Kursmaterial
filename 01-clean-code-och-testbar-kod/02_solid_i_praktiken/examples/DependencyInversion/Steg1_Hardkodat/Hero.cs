namespace Steg1_Hardkodat;

/// <summary>
/// Hjälten skapar sitt eget svärd. Det ser oskyldigt ut, men Hero beror nu på en konkret klass (Sword).
/// Vill vi ge hjälten en klubba måste vi ändra i Hero. Vill vi testa en attack med ett vapen som
/// alltid gör 1 i skada går det inte. Pilen pekar åt fel håll: högnivåklassen beror på detaljen.
/// </summary>
public class Hero
{
    private const int StrengthPerLevel = 2;

    private readonly Sword sword = new(); // <-- beroendet sitter här, inbakat

    public Hero(string name, int level)
    {
        Name = name;
        Level = level;
    }

    public string Name { get; }
    public int Level { get; }

    public int Strength => Level * StrengthPerLevel;

    public int Attack() => sword.BaseDamage + Strength;

    public string Describe() => $"{Name} (level {Level}) slår med {sword.Name} för {Attack()} i skada.";
}
