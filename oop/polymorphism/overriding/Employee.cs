using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.polymorphism
{
    internal class Employee
    {
        private string name;
        private double baseSalary;

        public Employee(string name, double baseSalary)
        {
            this.name = name;
            this.baseSalary = baseSalary;
        }
        public virtual double TotalSalary()
        {
            return baseSalary;
        }
        public void display()
        {
            Console.WriteLine($"emp name : {name}");
            Console.WriteLine($"Total Salary : {TotalSalary()}");
        }
        class FullTimeEmpoyee : Employee
        {
            private double bonus;

            public FullTimeEmpoyee(double bonus, string name, double baseSalary)
                   : base(name, baseSalary)
            {
                this.bonus = bonus;
            }
            public override double TotalSalary()
            {
                return base.TotalSalary() + bonus;
            }
        }
        
        class PartTimeEmployee : Employee
        {
            private int hour;
            private double rate;
            
            public PartTimeEmployee(int hour, double rate, string name)
                   : base(name, 0)
            {
                this.hour = hour;
                this.rate = rate;
            }
            public override double TotalSalary()
            {
                return hour * rate;
            }

            public static void Mainx(String[] args)
            {
                Employee fullTimeEmp = new FullTimeEmpoyee(25, "Dara", 400);
                fullTimeEmp.display();

                Employee partTime = new PartTimeEmployee(15, 2.5, "Chantha");
                partTime.display();

            }
        }
    }
}
