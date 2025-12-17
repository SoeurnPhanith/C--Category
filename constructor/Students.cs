using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.constructor
{
    //This class i using default constructor
    internal class Students
    {
        //constructor is a special function.

        //Attribute of constructor 
        //1.Same of class
        //2.Constructor automatically invoking when create object
        //3.constructor no need return type

        //Type of contructor 
        //1.Default constructor 
        //2.Paramaterized Constructor


        public int id;
        public String name;
        public int age;

        //default constructor
        public Students(){
            //this.id = 0;
            //this.name = "unknown"; 
            //this.age = 0;
            Console.WriteLine("Hello Constructor");
        }

    }
}
