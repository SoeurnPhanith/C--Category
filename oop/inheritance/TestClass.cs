using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Using Single inheritance in same file
namespace OOP.inheritance
{
 
    //Super class
    class Animals
    {
        protected string name;
        protected string color;
        public string gender;
    }
    
    //sub class
    class Cat : Animals
    {
        protected void Sound()
        {
            Console.WriteLine("Moew Moew!!!");

            base.gender = Console.ReadLine();
        }
        protected void ShowName()
        {
            Console.WriteLine("Cat name : " + base.name);
        }      
        protected void ShowColor()
        {
            Console.WriteLine("Color  = " + base.color);
        }
        public static void Mainx(String[] args)
        {
            Cat cat = new Cat();
            cat.name = "Bu Bu";
            cat.color = "white";

            cat.ShowName();
            cat.ShowColor();
            cat.Sound();

            Console.WriteLine("Gender : " + cat.gender);
        }
    }
}
