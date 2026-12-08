Console.OutputEncoding = System.Text.Encoding.UTF8;

IPresent[] presents =
[
    new Toy("Docka", 1m),
    new Toy("Tåg", 4m),
    new GiftCard("Presentkort")
];

try
{
    Console.WriteLine($"Släden bär {Sleigh.TotalWeight(presents)} kg");
}
catch (NotSupportedException e)
{
    Console.WriteLine($"Släden kan inte lastas: {e.Message}");
}

// Det kompilerade, men en subtyp (GiftCard) höll inte basens löfte.
// Se Steg4_LspFix för två sätt att laga det.
