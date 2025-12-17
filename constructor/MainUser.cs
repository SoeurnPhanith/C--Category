using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.constructor
{
    internal class MainUser
    {
        public static void Mainx(String[] args)
        {
            Users user = new Users(1, "Nith", "nith@gmial.com", "1234", "admin");

            Console.WriteLine(user);
            Console.WriteLine(user);
        }
    }
}
