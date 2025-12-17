using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.relatiionship_class
{
    internal class Category
    {

        private int categoryId;
        private string categoryName;

        public Category(int cId, string cName)
        {
            this.categoryId = cId;
            this.categoryName = cName;
        }

        public override string ToString()
        {
            return categoryName;
        }
    }
}
