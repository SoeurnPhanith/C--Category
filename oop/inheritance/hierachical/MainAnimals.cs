using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.inheritance.hierachical
{
  
    internal class MainAnimals
    {
        static Animals animals = new Animals();

        public void input()
        {
            Console.WriteLine("Input name : ");
            string name = Console.ReadLine();

            Console.WriteLine("Input Age : ");
            int age = int.Parse(Console.ReadLine());

            if(name.Length < 4)
            {
                Console.WriteLine("Erorr");
            }
            else
            {
                animals.Name = name;
            }
              
            animals.Age = age;
        }
        public void Check()
        {
            if (animals.Name.Equals("cat", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Yes it's cat");
            }
        }
        public void CehckAge()
        {
            if (animals.Age.Equals(3))
            {
                Console.WriteLine("......");
            }
        }
        public static void Mainx(String[] args)
        {
            Animals an = new Animals();

            an.Name = "Cat";
            an.Age = 2;

            Console.WriteLine("Name : " + an.Name);
            Console.WriteLine("Age  : " + an.Age);

            
        }
    }
}
