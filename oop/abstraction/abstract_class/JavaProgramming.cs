using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.abstract_class
{
    internal class JavaProgramming : Programming
    {
        public override void Compiler()
        {
            string cName = "Javac";
            Console.WriteLine("Compiler name is : " + cName);
        }

        public override string ShowLangaugeName(string langaugName)
        {
            return langaugName;
        }

        public override void Syntax()
        {
            Console.WriteLine("Syntax : \n" +
                "1. System.out.println(\"Hello, World\");\n" +
                "2. System.out.print(\"Hello Java\");");
        }
    }
}
