using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.relatiionship_class
{
    internal class MainOfThis
    {

        public static void Mainx(String[] args)
        {
            //Way 1
            Category cat = new Category(1, "Bread");
            Products p = new Products(
                1, "Pizza", 5.7, 4, cat
            );
            Console.WriteLine(p);

            //Way2 
            Products pro = new Products(
                2, "Coffee", 2.5, 1, new Category(2, "Drink")
            );

            Console.WriteLine(pro);
        }

    }
}
