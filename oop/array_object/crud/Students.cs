using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json; //Install Newtonsoft to convert object toJson
namespace C__PrepareLesson.array_object.crud
{
    internal class Students
    {
        //When u want to convert object to Json propoties must be public
        private int id;
        private string name;
        private int age;
        private string subject;
        private double gpa;

        public Students()
        {
            this.id = 0;
            this.name = "unknown";
            this.age = 0;
            this.subject = "unknown";
            this.gpa = 0.0;
        }
        //createStudents
        public void CreateStudents()
        {
            while (true)
            {
                //check on id
                Console.Write("Enter student Id : ");
                string input = Console.ReadLine();
                if(!Regex.IsMatch(input, @"^[0-9]+$"))
                {
                    Console.WriteLine("Invalid input! Please enter numbers only.");
                }
                else
                {
                    id = int.Parse(input); //convert to integer
                    break;
                }

                //check on name
                Console.Write("Enter name : ");
                name = Console.ReadLine();
                if(!Regex.IsMatch(name, @"^[A-Za-z ]+$"))
                {
                    Console.WriteLine("Name input!Please enter only character");
                }
                else
                {
                    break;
                }

                //check student age
                Console.Write("Enter student age : ");
                age = int.Parse(Console.ReadLine());
                if(age < 0)
                {
                    Console.WriteLine("Age can't be less than zero");
                }
                else{ break ;}

                //check subject type
                Console.Write("Enter student subject : ");
                subject = Console.ReadLine();
                if (!Regex.IsMatch(subject, @"^[A-Za-z ]+$"))
                {
                    Console.WriteLine("Subject input!Please enter only character");
                }
                else { break; }

                //check on GPA type
                Console.Write("Enter GPA : ");
                string inputGpa = Console.ReadLine();
                if(!Regex.IsMatch(inputGpa, @"^[0-9]+$"))
                {
                    Console.WriteLine("Gpa only number to input");
                }
                else
                {
                    gpa = double.Parse(inputGpa);
                    if(!(gpa<0.0 && gpa > 4.0))
                    {
                        Console.WriteLine("GPA must be between 0.0 and 4.0");
                    }
                    else{break;}
                }
            }    
        }
        public void GetStudents()
        {
            //for result to Json format
            string jsonFormat = JsonConvert.SerializeObject(this, Formatting.Indented);

            Console.WriteLine(jsonFormat);
        }
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
            set { age = value; }

        }
        public string Subject
        {
            get { return subject; }
            set { subject = value; }
        }
        public double GPA
        {
            get { return gpa; }
            set { gpa = value; }
        }
    }
}
