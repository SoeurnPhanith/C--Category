using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.constructor
{
    internal class MainStudents
    {
        public static void Mainx(String[] args)
        {
            Students students = new Students();

            students.id = 1;
            students.name = "test";
            students.age = 20;

            Console.WriteLine(students);
        }
    }
}
