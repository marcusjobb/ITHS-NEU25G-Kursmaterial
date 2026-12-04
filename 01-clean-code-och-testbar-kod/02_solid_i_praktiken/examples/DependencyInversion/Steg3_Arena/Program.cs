using Steg3_Arena.Characters;
using Steg3_Arena.Fighting;
using Steg3_Arena.Weapons;

// Composition root: det enda stället som känner till de konkreta klasserna.
// Singletonen hämtas här, en gång, och skickas in som ett IDice.
var arena = new Arena(RandomDice.Instance);

var grok = new Troll("Grok", level: 4, new Club());
var merlin = new Mage("Merlin", level: 5, new Fireball());
var tilde = new Archer("Tilde", level: 4, new Bow());
var sigrid = new Mage("Sigrid", level: 4, new Sword());

Print(arena.Fight(grok, merlin));
Print(arena.Fight(tilde, sigrid));
Print(arena.Fight(merlin, tilde));

// Avkommentera raderna nedan och bygg. Kompilatorn stoppar dem, ingen if-sats behövs:
// var fel1 = new Mage("Merlin", level: 5, new Bow());     // en magiker kan inte använda pilbåge
// var fel2 = new Troll("Grok", level: 4, new Sword());    // ett troll har bara klubba

static void Print(FightResult result)
{
    foreach (string line in result.Log)
    {
        Console.WriteLine(line);
    }

    Console.WriteLine();
}
