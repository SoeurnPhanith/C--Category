using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.encapsulation
{
    //Encapsulation
    internal class Products
    {
        private int proId;
        private string proName;
        private string proDescription;

        //propoties setter & getter
        public int ProId
        {
            set { proId = value; }
            get { return proId; }
        }
        public string ProName
        {
            get { return proName; }
            set { proName = value; }
        }
        public string ProDesc
        {
            get { return proDescription; }
            set { proDescription = value; }
        }
        public void Input()
        {
            Console.Write("Enter id : ");
            proId = int.Parse(Console.ReadLine());

            Console.Write("Enter name : ");
            proName = Console.ReadLine();

            Console.Write("Enter desc : " );
            proDescription = Console.ReadLine();
        }
        public void Output()
        {
            Console.WriteLine("Product id : " + proId);
            Console.WriteLine("Name : " + proName);
            Console.WriteLine("Desc : " + proDescription);
        }



    }
}
