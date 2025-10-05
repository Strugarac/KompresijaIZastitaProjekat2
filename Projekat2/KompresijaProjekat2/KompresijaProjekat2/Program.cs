using KompresijaProjekat2.Services;

class Program
{
    static void Main(string[] args)
    {
        int n = 15, m = 9, wr = 5, wc = 3, seed = 12345;

        var gen = new LDPCGenerator();
        var matrix = gen.Generate(n, m, wr, wc, seed);
        Console.WriteLine("MATRICA H: ");
        matrix.Print();

        var syndromGen = new SyndromTableGenerator(matrix);
        var table = syndromGen.GenerateSyndromeTable(maxWeight: 5);

        syndromGen.PrintTable(table);

        int dmin = syndromGen.FindCodeDistance(table);
        Console.WriteLine($"Minimalno kodno rastojanje dmin = {dmin}");

        Console.WriteLine("Pokrećem Gallager-B test...");

        var gallager = new GalagerBTester(matrix);

        double th = 0.5;
        int maxIter = 50;
        int maxSearchWeight = 6;

        var result = gallager.FindMinimalFailingError(
            maxSearchWeight: maxSearchWeight,
            thFraction: th,
            maxIter: maxIter
        );

        if (result.error != null)
        {
            Console.WriteLine($"Pronađena greška koju Gallager-B NE uspeva da ispravi:");
            Console.WriteLine($"Težina greške: {result.weight}");
            Console.WriteLine($"Pozicije jedinica: " +
                string.Join(", ", result.error.Select((b, i) => b == 1 ? i.ToString() : null)
                                                .Where(s => s != null)));
        }
        else
        {
            Console.WriteLine($"Sve greške do težine {maxSearchWeight} su uspešno ispravljene.");
        }

        Console.WriteLine($"Uporedi rezultate:");
        Console.WriteLine($"Kodno rastojanje dmin = {dmin}");
        if (result.weight != -1)
            Console.WriteLine($"Najmanja neispravljiva greška (Gallager-B) = {result.weight}");
        else
            Console.WriteLine($"Gallager-B uspeva da ispravi sve greške do težine {maxSearchWeight}.");
    }
}
