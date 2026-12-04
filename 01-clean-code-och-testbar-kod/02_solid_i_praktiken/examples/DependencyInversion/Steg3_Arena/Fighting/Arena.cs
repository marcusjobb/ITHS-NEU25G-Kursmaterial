using Steg3_Arena.Characters;

namespace Steg3_Arena.Fighting;

/// <summary>
/// Låter två figurer slåss tills en faller. Arenan skriver inte ut något själv, den returnerar en logg.
/// Tärningen kommer utifrån (IDice), så en strid kan spelas upp exakt likadant i ett test.
/// </summary>
public sealed class Arena(IDice dice)
{
    public FightResult Fight(Character first, Character second)
    {
        first.RestoreHealth();
        second.RestoreHealth();

        List<string> log = [$"{Describe(first)} möter {Describe(second)}!"];
        Character attacker = first;
        Character defender = second;
        int round = 0;

        while (first.IsAlive && second.IsAlive)
        {
            round++;
            int damage = attacker.Attack(defender, dice);
            log.Add($"Runda {round}: {attacker.Name} träffar med {attacker.WeaponName} för {damage}. {defender.Name} har {defender.Health} kvar.");
            (attacker, defender) = (defender, attacker);
        }

        Character winner = first.IsAlive ? first : second;
        log.Add($"{winner.Name} vinner efter {round} rundor!");
        return new FightResult(winner, round, log);
    }

    private static string Describe(Character character) =>
        $"{character.Name} ({character.GetType().Name}, level {character.Level}, {character.WeaponName})";
}
