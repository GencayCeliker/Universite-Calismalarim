using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication4
{
    class Program
    {
        static void Main(string[] args)
        {
            int top = 0;
            for (int i = 1; i <=10; i++)
            {
                Console.Write(i + ".Sayı Giriniz");
                int sayi = int.Parse(Console.ReadLine());
               top=top+ sayi;

            }
            double ort = (double)top / 10;
            
            Console.WriteLine("Girilen 10 Sayının Ortalaması:" + ort);
            Console.ReadLine();
        }
    }
}
