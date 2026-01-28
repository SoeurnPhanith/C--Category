using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__PrepareLesson.basic.method
{
    internal class ReturnFunction
    {
        //return function with no param
        static int Number()
        {
            return 100;
        }
        //return function with parameter
        static int Sum(int a, int b)
        {
            return 10 + 70 + Number();
        }
        public static void Mainx(String[] args)
        {
            Console.WriteLine(Number());
            Console.WriteLine(Sum(10,20));
        }
    }
}
