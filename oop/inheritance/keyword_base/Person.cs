using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.inheritance.keyword_base
{
    //Base class
    internal class Person
    {
        protected string name;
        protected int age;
        protected char gender;

        //constructor with parameter
        public Person(string name, int age, char gender)
        {
            this.name = name;
            this.age = age;
            this.gender = gender;
        }
        public void Show()
        {
            Console.WriteLine($"Name : {this.name}");
            Console.WriteLine($"Age  : {this.age}");
            Console.WriteLine($"Gender : {this.gender}");
        }
    }
}
