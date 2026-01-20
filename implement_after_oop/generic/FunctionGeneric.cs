using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.generic
{
    internal class FunctionGeneric
    {
        public int number()
        {
            return 100; 
        }
        public Payload<String> show()
        {
            return new Payload<String>(
                true, "Success",
                "Show Data Success"
            );
        }

        public Payload<Student> show2()
        {
            return new Payload<Student>(
                   false, "unsuccess", 
                   new Student(1, "Jame Sok", 70)
            );
        }
    }

    class Payload <T>
    {
        bool success;
        string message;
        T data;

        public Payload(bool s, string m , T d)
        {
            this.success = s;
            this.message = m;
            this.data = d;
        }
    }
}
