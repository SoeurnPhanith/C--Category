using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//this class using about single inheritace 
namespace OOP.inheritance
{
    //base class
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

    //derived class
    class Teacher : Person
    {
        //using keyword base to get data in Super class
        private string username;
        private int idCard;
        private string subject;
        private double salary;
        protected void InputTeacher()
        {
            Console.Write("Input id card : ");
            idCard = Convert.ToInt32(Console.ReadLine());

            Console.Write("Input name : ");
        
            Console.Write("Input gender : ");
            base.gender = Console.ReadLine();

            Console.Write("Input age : ");
            base.age = int.Parse(Console.ReadLine());

            Console.Write("Input major : ");
            subject = Console.ReadLine();

            Console.Write("Input salary : ");
            salary = Convert.ToDouble(Console.ReadLine());
        }
        public void ShowNameInTeacher()
        {
            base.ShowName();
        }
        public override string ToString()
        {
            return $"Id card : {idCard}\n" +
                   $"Name    : {base.name}\n" +
                   $"Gender  : {base.gender}\n" +
                   $"Age     : {base.age}\n" +
                   $"Major   : {subject}\n" +
                   $"Salalry : {salary}";
        }
        public static void Mainx(String[] args)
        {
            Teacher teacher = new Teacher();

            teacher.InputTeacher();
            Console.WriteLine(teacher.ToString());
        }
    }
}
