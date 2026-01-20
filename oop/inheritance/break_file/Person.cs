using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.inheritance.break_file
{
    //Base class
    internal class Person
    {
        protected string name;
        protected int age;
        protected string gender;

        protected void ShowName()
        {
            Console.WriteLine(name);
        }
    }
}
