namespace Implementacja_algorytmow
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int temperatura = 20;
            //bool wodaSieGotuje=false;
            Helper.Powitanie();
            Helper.PrzygotujGarnek();
            Helper.NalejWody();
            Helper.OdpalPalnik();
            //while (!wodaSieGotuje)
            //{
            //    wodaSieGotuje = Helper.PomiarTempWody(ref temperatura);
            //    Console.WriteLine($"Aktualna temperatura wody: {temperatura}°C, Woda się gotuje - {wodaSieGotuje}");
            //}
            Helper.SymulacjaGotowaniaWody();
            Helper.GotujJajko();
            Helper.NalejWody();
        }

    }
}
