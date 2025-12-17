using System;
using Newtonsoft.Json;

namespace C__PrepareLesson.array_object
{
    internal class Developer
    {
        //When use JsonSerailizer propoties must public
        public int Id { get; set; }
        public string Name { get; set; }
        public string Skill { get; set; }
        public string Role { get; set; }
        public double Salary { get; set; }

        public Developer()
        {
            Id = 0;
            Name = "unknown";
            Skill = "unknown";
            Role = "unknown";
            Salary = 0.0;
        }

        public void AddDeveloper()
        {
            Console.Write("Enter developer id : ");
            Id = int.Parse(Console.ReadLine());

            Console.Write("Enter name : ");
            Name = Console.ReadLine();

            Console.Write("Enter skill : ");
            Skill = Console.ReadLine();

            Console.Write("Enter role : ");
            Role = Console.ReadLine();

            Console.Write("Enter salary : ");
            Salary = double.Parse(Console.ReadLine());
        }

        //derby convert object to json ban trov mean library muy (Newtonsoft.Json)
        public void ShowDeveloperInformation()
        {
        
            //this line is convert object to Json format
            string json = JsonConvert.SerializeObject(this, Formatting.Indented);

            Console.WriteLine(json);
        }

    }
}
