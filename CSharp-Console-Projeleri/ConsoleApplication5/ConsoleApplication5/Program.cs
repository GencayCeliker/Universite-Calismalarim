using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Bir Sayı Giriniz");
            int N = int.Parse(Console.ReadLine());
            int tt=0;
            int tc = 1;
            int ckt = 0;
            for (int i = 1; i <=N; i++)
            {
                if (i %2==0)
                {
                    ckt = ( i * i)+ckt;
                }
                else
                {
                    tt = tt + i;
                    tc = tc * i;
                }
            
            }
            Console.WriteLine("Tek Sayıların Toplamı:"+tt);
            Console.WriteLine("Tek Sayıların Çarpımı:"+tc);
            Console.WriteLine("Çift Sayıların Karelerinin Toplamı:"+ckt);
            Console.ReadLine();
        }
    }
}
