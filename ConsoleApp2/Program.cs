namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double cisloDesetine = 10.9999;
            int cislo1 = (int)cisloDesetine;
            Console.WriteLine(cislo1);
            Random random = new Random();
            int hadaneCislo = random.Next(0,11);
            int cislo = -1;
            Console.WriteLine(hadaneCislo);
            while ( cislo != hadaneCislo)
            {
                Console.WriteLine("Zadejte číslo: ");
                cislo = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Hráč uhodl číslo");
        }
    }
}