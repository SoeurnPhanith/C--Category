using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.interf
{
    internal interface Show
    {
        void Test();
        void Greeting();
    }
    class Showing : Show
    {
        public void Greeting()
        {
            Console.WriteLine("Good morning!!");
        }
        public void Test()
        {
            Console.WriteLine("Hello ! ");
        }
    }
    class Mains
    {
        public static void Mainx(string[] args)
        {
            Showing s = new Showing();
            s.Test();
            s.Greeting();

            Console.WriteLine();
            Show show = new Showing();
            show.Greeting();
            show.Test();
        }
    }
}
