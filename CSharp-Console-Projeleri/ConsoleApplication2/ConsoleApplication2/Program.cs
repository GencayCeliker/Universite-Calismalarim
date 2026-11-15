using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication2
{
    class Program
    {
        static void Main(string[] args)
        {
            int t1 = 1, t2 = 2;
            for (int i = 1; i <=5; i += 3)
            {
                for (int j = 3; j  <=-1; j -= 3)
                {
                    t1 = t1 + i + j;
                    t2 = t2 + t1 + i + j;
                  
                }

                
            }

            Console.WriteLine(t1);
            Console.WriteLine(t2);
            Console.ReadLine();
        }
    }
}
