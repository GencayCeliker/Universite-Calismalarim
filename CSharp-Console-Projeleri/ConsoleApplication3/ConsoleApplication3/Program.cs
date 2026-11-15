using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication3
{
    class Program
    {
        static void Main(string[] args)
        {
            

            Console.WriteLine("Haneleri toplamı tek olan sayılar (1-99 arası):");

            for (int sayi = 1; sayi <= 99; sayi++)
            {
                int birlerBasamagi = sayi % 10;           // Sayının birler basamağı
                int onlarBasamagi = sayi / 10;            // Sayının onlar basamağı
                int toplam = birlerBasamagi + onlarBasamagi; // Hanelerin toplamı

                if (toplam % 2 != 0) // Haneler toplamı tek mi?
                {
                    Console.WriteLine(sayi); // Eğer tekse sayıyı ekrana yazdır
                }
            }
            Console.ReadKey();
        }
    }
}
