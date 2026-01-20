using OOP.abstract_class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.collection.list
{
    internal class DemoList
    {
       
        public static void Mainx(String[] args)
        {
            //declaration on list
            //List<datatype> list_name = new List<datatype>();
            List<int> intList = new List<int>();

            //input value to list
            intList.Add(10);
            intList.Add(50);
            intList.Add(90);
            intList.Add(80);

            //input to much value
            intList.AddRange(new int[] { 99, 25, 66, 79 });

            //output using foreach loop
            foreach(int list in intList)
            {
                Console.WriteLine("Value of list = " + list);
            }

            Console.WriteLine();
            //output using lamda expression
            intList.ForEach(value => Console.Write(value + "  "));

            //sort asc
            intList.Sort(); //ASC
            //normal loop to output
            Console.WriteLine("-------After sort asc  : ");
            for (int i = 0; i < intList.Count; i++)
            {
                Console.WriteLine($"Value of list [{i}] = {intList[i]}");
            }

            //sort desc
            Console.WriteLine("after sort desc : ");
            intList.Reverse();
            foreach (int list in intList)
            {
                Console.WriteLine("Value of list = " + list);
            }

            //find or search
            Console.WriteLine(intList.Contains(90));
            Console.WriteLine(intList.Contains(101));
            if (intList.Contains(80))
            {
                Console.WriteLine("Yes it is 80");
            }
            else
            {
                Console.WriteLine("No it not");
            }

            //delete data from lists
            intList.Remove(50); //remove value
            intList.Remove(79);

            intList.RemoveAt(2); //remove index
            intList.RemoveAt(4);

            intList.RemoveRange(1, 3);

            intList.RemoveAll(l => !(l%2==0));        
            foreach (int list in intList)
            {
                Console.WriteLine("Value of list = " + list);
            }
        }      
    }
}
