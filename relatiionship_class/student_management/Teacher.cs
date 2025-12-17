using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.relatiionship_class.student_management
{
    internal class Teacher
    {

        private int id;
        private string name;
        private double salary;
        private Subject subject;
        private Address address;

        public Teacher(
            int id, string name, double salary,
            Subject subject, Address address
        )
        {
            this.id = id;
            this.name = name;
            this.salary = salary;
            this.subject = subject;
            this.address = address;
        }
        //auto-implement set & get
        public int Id
        {
            get { return this.id; }
            set { this.id = value; }
        }
        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }
        public double Salary
        {
            get { return this.salary; }
            set { this.salary = value; }
        }
        public Subject Subject
        {
            get { return this.subject; }
            set { this.subject = value; }
        }
        public Address Address
        {
            get { return this.address; }
            set { this.address = value; }
        }
    }
}
