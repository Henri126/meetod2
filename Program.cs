namespace meetod_kak
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tervitus();
            string kasutajaNimi = "";
            kasutajaNimi = NimeKüsimine(kasutajaNimi);

            Console.WriteLine("Mis on sinu nädalane eelarve?");
            float eelarve = 0.00f;
            bool kaskasutajanõusutub = false;
            kaskasutajanõusutub = Eelarve(kasutajaNimi, eelarve, kaskasutajanõusutub);

        }

        private static bool Eelarve(string kasutajaNimi, float eelarve, bool kaskasutajanõusutub)
        {
            while (kaskasutajanõusutub != true)
            {
                Console.WriteLine($"Praegune eelarve on {eelarve}, kas see on õige?");
                Console.WriteLine("Vasta kas ja või ei:");
                string mistaütles = Console.ReadLine();

                if (mistaütles == "jah")
                {
                    kaskasutajanõusutub = true;
                }
            }
            Console.WriteLine($"{kasutajaNimi} sinu eelarve on:{SinuEelarvePäevas(eelarve)}");
            return kaskasutajanõusutub;
        }

        private static string NimeKüsimine(string kasutajaNimi)
        {
            while (kasutajaNimi == "")
            {
                Tervitus();
                Console.WriteLine("Palun sisesta oma kasutajanimi");
                kasutajaNimi = Console.ReadLine();
            }

            return kasutajaNimi;
        }

        public static void Tervitus()
        {
            Console.WriteLine("`ommik");
        }

        public static int SinuEelarvePäevas(float eelarve)
        {
            double eelarvepäevas = eelarve / 7;
            return (int)eelarvepäevas;
        } 
    }
}
