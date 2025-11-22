namespace Implementacja_algorytmow
{
    public static class Helper
    {
        public static void Powitanie()
        {
            Console.WriteLine("Witaj w programie Implementacja_algorytmow!");
        }

        public static void PrzygotujGarnek()
        {
            Console.WriteLine("Wyciągnij garnek z szafki");

        }

        public static void NalejWody()
        {
            Console.WriteLine("Napełnij garnek wodą");
        }

        public static void OdpalPalnik()
        {
            Console.WriteLine("Odpal palnik pod garnkiem");
            Console.WriteLine("Gotuj wodę do wrzenia");
        }

        ///<summary>
        ///Gotuj wode, zwiększamy temperaturę od 1 do 100 stopni
        ///Funkcja zwraca True gdy woda osiągnie 100 stopni
        ///</summary>
        public static bool PomiarTempWody(ref int temperatura)
        {
            Random rand = new Random();
            temperatura += rand.Next(1, 10); // Zwiększamy temperaturę o losową wartość od 1 do 10
            if (temperatura >= 100)
            {
                temperatura = 100; // Ustawiamy maksymalną temperaturę na 100
                return true; // Woda osiągnęła wrzenie
            }
            return false; // Woda jeszcze nie wrze
        }


        /// <summary>
        /// Procedura do ugotowania jajka na miękko po minucie
        /// aż wylosujemy, że jajko jest ugotowane
        /// </summary>
        public static void GotujJajko()
        {
            Console.WriteLine("Włóż jajko do wrzącej wody");
            Console.WriteLine("Czekaj 3 minuty");
            bool jajkoUgotowane = false;

            while (!jajkoUgotowane)
            {
                Console.WriteLine("Gotuj minute.");
                jajkoUgotowane = CzyJajkoUgotowaneLosowo();

                if (jajkoUgotowane)
                {
                    Console.WriteLine("Jajko jest ugotowane na miękko bo się kręci!");
                }
                else
                {
                    Console.WriteLine("Jajko nie jest jeszcze ugotowane, kontynuuj gotowanie.");
                }
            }
        }

        static bool CzyJajkoUgotowaneLosowo()
        {
            int wartosc = new Random().Next(0, 2);
            return wartosc == 1;
        }

        public static void SymulacjaGotowaniaWody()
        {
            // Parametry fizyczne
            double waterMass = 1.5;               // kg
            double potMass = 1;                 // kg (stalowy garnek)
            double cWater = 4180;                 // J/(kg·°C)
            double cSteel = 500;                  // J/(kg·°C)
            double power = 1500;                  // W (średnia moc grzania)
            double efficiency = 0.85;             // sprawność indukcji
            double pEffective = power * efficiency;

            // Warunki początkowe
            double temperature = 21.38;            // °C
            double boilTemperature = 100.0;       // °C
            int timestep = 30;                     // sekundy

            // Całkowita pojemność cieplna
            double heatCapacity = waterMass * cWater + potMass * cSteel;

            Console.WriteLine("Symulacja gotowania wody.\n");
            Console.WriteLine($"Masa wody: {waterMass} kg");
            Console.WriteLine($"Masa garnka: {potMass} kg");
            Console.WriteLine($"Efektywna moc grzania: {pEffective} W\n");
            Console.WriteLine("Czas (s)\tTemperatura (°C)");

            int time = 0;

            while (temperature < boilTemperature)
            {
                Console.WriteLine($"{time}\t\t{temperature:F2}");

                // Ilość energii dostarczonej w tej sekundzie
                double Q = pEffective * timestep;

                // Przyrost temperatury
                double dT = Q / heatCapacity;

                temperature += dT;
                if (temperature > boilTemperature)
                    temperature = boilTemperature;

                Thread.Sleep(1000); // odświeżanie co 1 s
                time += timestep;
            }

            Console.WriteLine($"{time}\t\t{temperature:F2}");
            Console.WriteLine("\nWoda osiągnęła temperaturę wrzenia!");
        }


    }

}