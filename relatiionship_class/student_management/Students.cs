using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.relatiionship_class.student_management
{
    internal class Students
    {
        private int studentId;
        private string name;
        private int age;
        private Teacher teacher;
        private double gpa;
        private Address address;

        public Students(
            int id, string name, int age,
            Teacher teacher, double gpa, Address address
        )
        {
            this.studentId = id;
            this.name = name;
            this.age = age;
            this.teacher = teacher;
            this.gpa = gpa;
            this.address = address;
        }
        public void OutputStudent()
        {
            Console.WriteLine("------------>>> Student Information <<<--------------");
            Console.WriteLine($"Student id : {this.studentId}");
            Console.WriteLine($"Name       : {this.name}");
            Console.WriteLine($"Age        : {this.age}");
            Console.WriteLine($"GPA        : {this.gpa}");
            Console.WriteLine($"Learn subject : {this.teacher.Subject.SubjectName}");
            Console.WriteLine($"Teacher by    : {this.teacher.Name} ");
            Console.WriteLine($"Address       : {this.address.Province}");
        }
    }
}
