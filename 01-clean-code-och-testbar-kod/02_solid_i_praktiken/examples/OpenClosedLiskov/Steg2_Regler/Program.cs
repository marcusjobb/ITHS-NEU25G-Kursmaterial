Console.OutputEncoding = System.Text.Encoding.UTF8;

// Den enda platsen där man bestämmer vilka regler som gäller.
// Ta bort RocketRule från raden och raketen slutar fungera, precis som i Steg 1.
var calculator = new WrappingCalculator([new DollRule(), new TrainRule(), new BookRule(), new RocketRule()]);

Gift[] gifts =
[
    new("Kalle", GiftType.Train, 4m),
    new("Lisa", GiftType.Doll, 1m),
    new("Olle", GiftType.Rocket, 10m)
];

foreach (var gift in gifts)
{
    Console.WriteLine($"{gift.Child}: {gift.Type} kostar {calculator.CostFor(gift)} kr att slå in");
}
