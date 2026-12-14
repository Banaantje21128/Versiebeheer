namespace Versiebeheer_22
{
    internal class Program
    {
        const decimal kortingsgrenzen = 100m;
        const decimal kortingspersentage = 0.10m;
        const decimal btw_percentage = 0.21m;
        public static decimal BerekenSubtotaal(decimal prijsPerStuk, int aantal)
        {
            return prijsPerStuk * aantal;
        }
        public static decimal BerekenKorting(decimal korting)
        {

            return korting * kortingspersentage;
        }
        public static decimal BerekenBTW(decimal teBetalen)
        {

            return teBetalen * btw_percentage;
        }
        public static decimal BerekenTotaal(decimal teBetalen, decimal btw)
        {
            return teBetalen + btw;
        }
        public static decimal kassabon(decimal subtotaal, decimal korting, decimal btw, decimal totaal, string productNaam, decimal prijsPerStuk, int aantal)
        {
            Console.WriteLine();
            Console.WriteLine("==========================");
            Console.WriteLine("         KASSABON");
            Console.WriteLine("==========================");
            Console.WriteLine("Product: " + productNaam);
            Console.WriteLine("Prijs per stuk: " + prijsPerStuk.ToString("C"));
            Console.WriteLine("Aantal: " + aantal);
            Console.WriteLine("Subtotaal: " + subtotaal.ToString("C"));
            Console.WriteLine("Korting: " + korting.ToString("C"));
            Console.WriteLine("BTW: " + btw.ToString("C"));
            Console.WriteLine("--------------------------");
            Console.WriteLine("Te betalen: " + totaal.ToString("C"));
            Console.WriteLine("==========================");
            return totaal;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("=== Kassa ===");

            try
            {
                Console.Write("Productnaam: ");
                string productNaam = Console.ReadLine() ?? "";

                Console.Write("Prijs per stuk: ");
                decimal prijsPerStuk = decimal.Parse(Console.ReadLine() ?? "");
                if (prijsPerStuk < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(prijsPerStuk), "Prijs mag niet negatief zijn.");
                }

                Console.Write("Aantal: ");
                int aantal = int.Parse(Console.ReadLine() ?? "");
                if (aantal < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(aantal), "Aantal mag niet negatief zijn.");
                }

                decimal subtotaal = BerekenSubtotaal(prijsPerStuk, aantal);
                decimal korting = 0;

                if (subtotaal >= 100)
                {
                    korting = subtotaal * 0.10m;
                }
                else if (subtotaal >= 50)
                {
                    korting = subtotaal * 0.05m;
                }

                decimal teBetalen = subtotaal - korting;
                decimal btw = teBetalen * btw_percentage;
                decimal totaal = teBetalen + btw;

                kassabon(subtotaal, korting, btw, totaal, productNaam, prijsPerStuk, aantal);
            }
            catch (FormatException)
            {
                Console.WriteLine("Ongeldige invoer: vul een geldig getal in.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Het ingevulde getal is te groot of te klein.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("Ongeldige invoer: " + ex.Message);
            }
        }
    }
}
