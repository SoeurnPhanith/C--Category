using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.generic
{
    internal class DemoGeneric <T>
    {
        //data member
        public T content;

        public void setData(T content)
        {
            this.content = content;
        }
        public T showCotent()
        {
            return content;
        }
    }

    class Student
    {
        public int id;
        public string name;
        public int age;

        public Student(int id, string name, int age){
            this.id = id;
            this.name = name;
            this.age = age;
        }
        public override string ToString()
        {
            return id + "\t" + name + "\t" + age;
        }
    }
    class Mains
    {
        public static void Mainx(string[] args)
        {
            DemoGeneric<int> g1 = new DemoGeneric<int>();
            g1.content = 100;
            Console.WriteLine("Content 1 = " + g1.showCotent());

            DemoGeneric<String> g2 = new DemoGeneric<String>();
            g2.content = "Good Morning!!!";
            Console.WriteLine("Content 2 = " + g2.showCotent());

            //class Type
            DemoGeneric<Student> g3 = new DemoGeneric<Student>();
            g3.setData(new Student(1, "Jame Sok", 69));
            Console.WriteLine("Content 3 = "+ g3.showCotent() );

        }
    }
}
