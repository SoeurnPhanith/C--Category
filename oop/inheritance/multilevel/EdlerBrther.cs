using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.inheritance.multilevel
{
    //Multilevel inheritace

    //Base class
    internal class EdlerBrther
    {
        protected void Computer()
        {
            Console.WriteLine("Computer model ROG");
        }
        protected void Phone()
        {
            Console.WriteLine("Phone's");
        }
        public void Money()
        {
            Console.WriteLine("Having money");
        }
    }
}
