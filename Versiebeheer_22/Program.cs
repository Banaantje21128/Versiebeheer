namespace Versiebeheer_22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Kassa ===");

            Console.Write("Productnaam: ");
            string a = Console.ReadLine() ?? "";

            Console.Write("Prijs per stuk: ");
            decimal b = decimal.Parse(Console.ReadLine() ?? "");

            Console.Write("Aantal: ");
            int c = int.Parse(Console.ReadLine() ?? "");

            decimal d = b * c;
            decimal e = 0;

            if (d >= 100)
            {
                e = d * 0.10m;
            }
            else if (d >= 50)
            {
                e = d * 0.05m;
            }

            decimal f = d - e;
            decimal g = f * 0.21m;
            decimal h = f + g;

            Console.WriteLine();
            Console.WriteLine("==========================");
            Console.WriteLine("         KASSABON");
            Console.WriteLine("==========================");
            Console.WriteLine("Product: " + a);
            Console.WriteLine("Prijs per stuk: " + b.ToString("C"));
            Console.WriteLine("Aantal: " + c);
            Console.WriteLine("Subtotaal: " + d.ToString("C"));
            Console.WriteLine("Korting: " + e.ToString("C"));
            Console.WriteLine("BTW: " + g.ToString("C"));
            Console.WriteLine("--------------------------");
            Console.WriteLine("Te betalen: " + h.ToString("C"));
            Console.WriteLine("==========================");
        }
    }
}
