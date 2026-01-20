using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.polymorphism
{
    //base class
    internal class Animals
    {
        public virtual void sound()
        {
            Console.WriteLine("Animals sound!");
        }
    }

    //sub class
    class Cat : Animals
    {
        public override void sound()
        {
            base.sound();
            Console.WriteLine("Cat sound is : Moew ");
        }
        public void test()
        {
            Console.WriteLine("........");
        }
        public static void Mainx(String[] args)
        {
            Cat cat = new Cat();
            cat.sound();
            cat.test();

            //reference of object
            Animals cat2 = new Cat();
            cat2.sound();
           
        }
    }


}
