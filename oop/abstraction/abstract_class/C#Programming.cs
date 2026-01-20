using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.abstract_class
{
    internal class C_Programming : Programming
    {
        public override void Compiler()
        {
            string name = "CSC";
            Console.WriteLine("Compiler name : " +name + " and runtime is .NET");
        }

        public override string ShowLangaugeName(string langaugName)
        {
            return langaugName;
        }

        public override void Syntax()
        {
            Console.WriteLine("Syntax : \n" +
                "1. Console.WriteLine(\"Hello World\"); \n" +
                "2. Console.Write(\"Hello, World!!!\");");
        }
    }
}
