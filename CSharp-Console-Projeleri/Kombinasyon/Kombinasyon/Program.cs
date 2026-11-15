using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kombinasyon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("N SAYISINI GİRİNİZ:");          
            float n=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("R SAYISINI GİRİNİZ:");
            float r=Convert.ToInt32(Console.ReadLine());

            float f1 = faktoriyel(n);//120
            float f2 = faktoriyel(r);//120
            float f3 = faktoriyel(n-r);//0

            float k = f1 / (f2 * f3);
            Console.WriteLine("KOMBİNASYON DEĞERİ="+k);
            Console.ReadLine();
        }

        private static float faktoriyel(float x)
        {
            float z = 1;
            for (int y = 1; y <= x; y++)
            {
                z = z * y;
            }
            return z;
        }
    }
}
