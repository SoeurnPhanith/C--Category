using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.polymorphism
{
    internal class Student
    {
        public int id;
        public string name;
        public int age;
        public int bhd;
        public string address;

        //Overlaoding Constructor
        public Student(int id, string name, int age, int bhd, string address)
        {
            this.id = id;
            this.age = age; 
            this.name = name;
            this.bhd = bhd;
            this.address = address;
        }
        public Student()
        {
            this.id = 0;
            this.name = "Unknonwn";
            this.age = 0; 
            this.bhd = 0;
            this.address = "unknown";
        }
        public Student(int age , string name)
        {
            this.name = name;
            this.age = age;
        }
        public Student(int id, int age , string name)
        {
            this.id = id;
            this.name = name;
            this.age = age;
        }
        

        public override string ToString()
        {
            return "Id    : " + id + "\n" +
                   "Name  : " + name + "\n" +
                   "Age   : " + age + "\n" +
                   "BHD   : " + bhd + "\n" +
                   "Address : " + address; 
        }

    }
}
