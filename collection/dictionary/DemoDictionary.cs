using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace OOP.collection.dictionary
{
    internal class DemoDictionary
    {
        public static void Mainx(string[] args)
        {
            //declare dictionary
            Dictionary<int, dynamic> data = new Dictionary<int, dynamic>();

            //insert data
            data.Add(1, "Pizza");
            data.Add(2, "Coca");
            data.Add(7, 10);
            
            //output
            foreach(var d in data)
            {
                Console.WriteLine($"{d.Key} \t : {d.Value}");
            }

            //update with key
            data[1] = "Burger";
            foreach (var d in data)
            {
                Console.WriteLine($"{d.Key} \t : {d.Value}");
            }

            //remove with key
            data.Remove(2);

            data.Add(2, "Milk");
            //check exists data with key
            if (data.ContainsKey(2))
            {
                Console.WriteLine("Key 2 is already exists");
            }

            data.Add(3, "Coffee");
            data.Add(4, "Pizza");
           
            //check exists with value
            if (data.ContainsValue("Pizza"))
            {
                Console.WriteLine("This name already exists");
            }
            else
            {
                data.Add(5, "Pizza");
            }

            foreach (var d in data)
            {
               Console.WriteLine($"{d.Key} \t : {d.Value}");
            }
        }
    }
}