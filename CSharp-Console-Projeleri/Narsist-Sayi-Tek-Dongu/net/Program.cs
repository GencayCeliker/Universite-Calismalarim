using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int yz, nl, br;
            for (int i = 999; i >= 100; i--) 
            {
                yz = i / 100; //9
                nl = (i - (yz * 100)) / 10; //9
                br = i - (yz * 100) - (nl * 10);

                if (i == (yz*yz*yz + nl*nl*nl + br*br*br))
                {
                    Console.WriteLine("En Büyük Narsist Sayı= " + i);
                    break;
                }
                //Console.WriteLine("i="+ i + " yuzler=" + yuzler + " onlar=" + onlar + " birler=" + birler);
            }
            Console.ReadLine();
        }
    }
}
