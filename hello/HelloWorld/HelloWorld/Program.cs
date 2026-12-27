using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld
{
    internal class Program
    {
        static void  Main(string[] args)
        {
            //Console.WriteLine("Hello Raushan");   
            //Console.Write("Write in same line");
            //Console.ReadLine();
            //take input
            //Console.WriteLine("ENter your name...");
            //string name = Console.ReadLine();
            //Console.WriteLine("Hey hello " + name);

            Console.WriteLine("How many candies do you want?");
            string can = Console.ReadLine();
            Console.WriteLine("You will get 4 more candies " + (Convert.ToInt32(can) + 4) );


        }
    }
}
