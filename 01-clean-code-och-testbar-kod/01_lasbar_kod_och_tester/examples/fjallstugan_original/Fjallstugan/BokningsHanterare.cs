namespace Fjallstugan;

public class BokningsHanterare
{
    public static List<string> bokningar = new List<string>();

    public decimal Boka(string n, DateTime d, int a, int t, bool f)
    {
        decimal tot = 0;
        for (int i = 0; i < a; i++)
        {
            decimal p = 0;
            if (t == 1) p = 895;
            else if (t == 2) p = 1295;
            else if (t == 3) p = 2450;

            var dag = d.AddDays(i);
            if (dag.DayOfWeek == DayOfWeek.Friday || dag.DayOfWeek == DayOfWeek.Saturday)
                p = p * 1.25m;
            tot += p;
        }
        if (a >= 7) tot = tot * 0.9m; // veckorabatt
        if (f) tot = tot - 150;
        bokningar.Add(n + ";" + d.ToShortDateString() + ";" + a + ";" + tot);
        Console.WriteLine("Bokat: " + n + " " + tot + " kr");
        return tot;
    }
}
