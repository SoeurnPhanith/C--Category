using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.inheritance.multilevel
{
    //derived class 1
    internal class YoungerBrother : EdlerBrther
    {
        protected void ShowMoney()
        {
            base.Money();
        }
        protected void Moto()
        {
            Console.WriteLine("Motobike");
        }
    }
}
