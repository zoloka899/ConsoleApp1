using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HonapokApp
{
    public class EvszakKiszamolo
    {
        public static string Evszak(int honap)
        {
            if (honap < 1 || honap > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(honap), "A hónap számának 1 és 12 között kell lennie.");
            }
            switch (honap)
            {
                case 3:
                case 4:
               case 5:
                    return "tavasz";
                case 6:
                case 7:
                case 8:
                    return "nyár";
                case 9:
                case 10:
                case 11:
                    return "ősz";
                case 12:
                case 1:
                case 2:
                    return "tél";

                default:
                    return "ismeretlen";


            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                int honapSzam;
                bool siker;

                do
                {
                    Console.Write("Kérem egy hónap számát (1-12): ");
                    string bemenet = Console.ReadLine();
                    siker = int.TryParse(bemenet, out honapSzam) && honapSzam >= 1 && honapSzam <= 12;

                    if (!siker)
                    {
                        Console.WriteLine("Hiba! Kérlek 1 és 12 közötti számot adj meg.");
                    }

                } while (!siker);

                string evszak = EvszakKiszamolo.Evszak(honapSzam);
                Console.WriteLine($"A(z) {honapSzam}. hónap az alábbi évszakhoz tartozik: {evszak}");
                Console.ReadKey();
            }
            
        }
        
    }
}












