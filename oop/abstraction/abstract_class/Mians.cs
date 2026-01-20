using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.abstract_class
{
    internal class Mians
    {
        public static void Mainx(String [] args)
        {
            Programming cpp = new CppProgramming();
            cpp.Compiler();
            Console.WriteLine("Language name : " +  cpp.ShowLangaugeName("Cpp Programming Language"));
            cpp.Syntax();
            Console.WriteLine();

            Programming java = new JavaProgramming();
            java.Compiler();
            java.Syntax();
            Console.WriteLine("Language name : " + java.ShowLangaugeName("Java Programming"));
            Console.WriteLine();

            Programming cs = new C_Programming();
            cs.Compiler();
            cs.Syntax();
            Console.WriteLine("Lanauge name : " + cs.ShowLangaugeName("C# Programming"));
        }
    }
}
