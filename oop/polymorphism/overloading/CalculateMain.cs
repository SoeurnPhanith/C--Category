using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.polymorphism
{
    internal class CalculateMain
    {
        public static void Mainx(string[] args)
        {
            ToDoCalculate cal = new ToDoCalculate();

            int r = cal.Calculate();
            Console.WriteLine("Result = " + r);

            int r1 = cal.Calculate(1,2);
            Console.WriteLine("Result = " + r1);

            double r2 = cal.Calculate(5.5, 7.99);
            Console.WriteLine("Result = " +r2);

            float r3 = cal.Calculate(1.2f, 5.55f);
            Console.WriteLine("Result = " + r3);

            double r4 = cal.Calculate(50, 60, 77);
            Console.WriteLine("Result = " + r4);
        }
    }
}
