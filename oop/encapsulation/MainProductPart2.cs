using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.encapsulation
{
    internal class MainProductPart2
    {
        public static void Mainx(String[] args)
        {
            ProductsPart2 p = new ProductsPart2();

            int id;
            string name;

            Console.Write("Enter id : ");
            id = int.Parse(Console.ReadLine());

            Console.Write("Enter name : ");
            name = Console.ReadLine();

            p.SetId(id);
            p.SetName(name);

            Console.WriteLine("Id : " + p.GetId());
            Console.WriteLine("Name : " + p.GetName());
        }
    }
}
