using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__PrepareLesson.basic.method
{
    internal class NonReturnMethod
    {
        //non return has no parameter
        static void Test()
        {
            Console.WriteLine("Good Afternoon!");
        }

        //non return having parameter
        static void User(string username,string password)
        {
            Console.WriteLine("username : " + username);
            Console.WriteLine("password : " + password);
        }
        public static void Mainx(String[] args)
        {
            Test();

            User("soeurn phanith", "admin@1293");
        }
    }
}
