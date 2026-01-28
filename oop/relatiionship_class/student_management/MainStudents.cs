using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.relatiionship_class.student_management
{
    internal class MainStudents
    {
        public static void Mainx(String[] args)
        {
            //create object from class Students
            Students stu = new Students(
                   1, "Soeurn Phanith", 20,
                   new Teacher(
                       1, "Bora", 550,
                       new Subject(1, "C# Programming"), 
                       new Address("Preas nipean", "Kong pisey", "KPS", "Cambodai")
                   ), 
                   3.9,
                   new Address("Preas nipean", "Kong pisey", "KPS", "Cambodai")
            );

            stu.OutputStudent();
        }

    }
}
