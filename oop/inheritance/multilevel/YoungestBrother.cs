using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.inheritance.multilevel
{
    //derived class2
    internal class YoungestBrother : YoungerBrother
    {

        //Main function
        public static void Mainx(String[] args)
        {
            YoungestBrother ysb = new YoungestBrother();

            ysb.ShowMoney();
            ysb.Moto();
            ysb.Computer();
            ysb.Phone();

            
        }
    }
   
}
