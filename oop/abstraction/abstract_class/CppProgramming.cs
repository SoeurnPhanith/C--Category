using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.abstract_class
{
    internal class CppProgramming : Programming
    {
        public override void Compiler()
        {
            Console.WriteLine("Compile name is : GCC (g++)");
        }

        public override string ShowLangaugeName(string langaugName)
        {
            return langaugName;
        }

        public override void Syntax()
        {
            Console.WriteLine("Syntax : \n" +
                "cout << \"Hello\" ");
        }
    }
}
