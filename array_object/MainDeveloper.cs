using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__PrepareLesson.array_object
{
    internal class MainDeveloper
    {
        public static void Mainx(String[] args)
        {
            //Syntax to declare array object
            Developer[] dev = new Developer[5];

            //in c# array object must reference to object can not set value to object ptal
            dev[0] = new Developer();
            dev[1] = new Developer();

            dev[0].AddDeveloper();
            dev[1].AddDeveloper();

            dev[1].ShowDeveloperInformation();
            dev[0].ShowDeveloperInformation();

            Console.WriteLine("\n");
            //create new Array object using loop
            Developer[] developers = new Developer[5];

            for (int i = 0; i < 3; i++)
            {
                //reference to object
                developers[i] = new Developer();

                developers[i].AddDeveloper();
            }

            for(int i=0; i<3; i++)
            {
                developers[i].ShowDeveloperInformation();
            }
        }
    }
}
