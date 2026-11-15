using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ödev_algoritma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("birinci sayıyı giriniz.");

            double a = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("ikinci sayıyı giriniz.");

            double b = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("üçüncü sayıyı giriniz.");

            double c = Convert.ToDouble(Console.ReadLine());

            double delta = (b * b) - 4 * a * c;

            if (delta==0)
            {
                double x = -b / (2 * a); // tek kök: x = -b / 2a
                Console.WriteLine("bir tane kökü var " + x);
            }
            else if (delta >0)
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2*a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                Console.WriteLine("2 tane kökü vardır."+"x1="+x1+"x2="+x2);
            }
            else if (delta<0)
            {
                Console.WriteLine("Sanal kökü yoktur.");
            }

            Console.ReadLine();
        }
    }
}
