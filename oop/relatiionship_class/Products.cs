using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.relatiionship_class
{
    internal class Products
    {
        private int proId;
        private string name;
        private double price;
        private int quantity;
        private Category category;

        public Products(int id, string name, double price, int qty, Category category)
        {
            this.proId = id;
            this.name = name;
            this.price = price;
            this.quantity = qty;
            this.category = category;
        }

        public override string ToString()
        {
            return proId + "\t" + name + "\t" + price + "\t" + quantity + "\t" + category;
        }
    }
}
