using Steg2_EttInterface;

// Composition root: här, och bara här, bestäms vilka konkreta klasser som används.
var heroes = new[]
{
    new Hero("Ylva", level: 3, new Sword()),
    new Hero("Grok", level: 3, new Club()),
    new Hero("Tilde", level: 3, new Bow()),
};

foreach (Hero hero in heroes)
{
    Console.WriteLine(hero.Describe());
}

// Hero.cs ändrades inte en enda gång för att få tre olika vapen.
// Men: just nu kan vem som helst bära vad som helst. Det fixar steg 3.
