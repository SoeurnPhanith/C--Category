using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.polymorphism
{
    internal class FindArea
    {
      //Overloading method or Overloading function
      static void Area() //area of circle
     {
          double r= 15.5;
          double pi = 3.14;

          Console.WriteLine("Area = " + Math.Pow(r,2) * pi);
     }
     static void Area(double width, double height)
     {
           double result;

           result = width * height;
           Console.WriteLine("Area = " + result);
     }
     static double Area(double width, int height)
     {
            return (width * height) / 2;
     }
     public static void Mainx(String[] args)
     {
            Area();
            Area(2.3, 5.5);
            Area(2.0, 6.6);
            Console.WriteLine(Area(2.5, 8));
      }


    }
}
