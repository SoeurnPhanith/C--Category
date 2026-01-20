using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.abstract_class
{
    internal abstract class Animals
    {
        int id; 
        public Animals()
        {
            this.id = 0;
        }
        protected abstract void Eat();
        public abstract void Sound();
        public void Sleep()
        {
            Console.WriteLine("Animal is sleeping");
        }
    }
    class Dog : Animals
    {
        protected override void Eat()
        {
            throw new NotImplementedException();
        }
        public override void Sound()
        {
            throw new NotImplementedException();
        }
    }
    class Mains
    {
        public static void Mainx(string[] args)
        {
          
        }
    }
}
