using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace narsist2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i, j, k;
            for ( i = 9; i >= 1; i--)
            {
                for ( j = 9; j >= 0; j--)
                {
                    for ( k = 9; k >= 0; k--)
                    {
                        int sayi = i * 100 + j * 10 + k;
                        if (sayi == (i*i*i + j*j*j + k*k*k))
                        {
                            Console.WriteLine("En Bbüyük Narsist Sayı= " + sayi);
                            k = -1; j = -1; i = -1;
                        }
                    }
                }
            }
            Console.ReadLine();
        }
    }
}
