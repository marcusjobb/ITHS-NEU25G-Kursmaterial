Console.OutputEncoding = System.Text.Encoding.UTF8;

IPresent[] presents =
[
    new Toy("Docka", 1m),
    new Toy("Tåg", 4m),
    new GiftCard("Presentkort")
];

Console.WriteLine($"Släden bär {Sleigh.TotalWeight(presents)} kg");
