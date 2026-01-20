using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.polymorphism
{
    internal class ToDoCalculate
    {
        //Create Overloading method
        public int Calculate()
        {
            return 10 + 50;
        }
        public int Calculate(int a , int b)
        {
            return a + b;
        }
        public double Calculate(double a , double b)
        {
            return a + b;
        }
        public float Calculate(float a , float b)
        {
            return a + b;
        }
        public double Calculate(double a , double b, double c)
        {
            return a + b + c;
        }
    }
}
