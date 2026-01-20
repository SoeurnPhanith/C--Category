using System;
namespace OOP.inheritance.keyword_base
{
    internal class Staff : Person
    {
        protected double salary;

        public Staff(double salary, string name, int age, char gender) 
                    : base(name, age, gender)
        {
            this.salary = salary;
        }
        public void ShowStaff()
        {
            base.Show();
            Console.WriteLine("Salary : " + salary);
        }
        public static void Mainx(String[] args)
        {
            //object of class Staff
            Staff staff = new Staff(550, "Chantha", 22, 'M');
            staff.ShowStaff();

            Staff staff1 = new Staff(1200, "Sophak", 20, 'M');
            staff1.ShowStaff();

            //object Person
            Person p = new Person("Dara", 25, 'M');
            p.Show();
        }
    }
}
