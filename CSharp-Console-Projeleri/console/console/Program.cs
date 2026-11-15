using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace console
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Klavyeden Girilen 3 Sayının Ortalamasını Yapan Ve Yazdıran Program");
            Console.Write("Birinci Sayıyı Gir: ");
            double sayi1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("İkinci Sayıyı Gir: ");
            double sayi2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Üçüncü Sayıyı Gir: ");
            double sayi3 = Convert.ToDouble(Console.ReadLine());
            double ort = (sayi1 + sayi2 + sayi3) / 3;
            Console.WriteLine("ort:"+ort);
            Console.ReadLine();
        }
    }
}
