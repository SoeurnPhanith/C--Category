using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.collection.list.crud
{
    internal class Products
    {
        private int id;
        private string name;
        private int quantity;
        private double price;

        public Products(int id, string name , int qty, double price)
        {
            this.id = id;
            this.name = name;
            this.quantity = qty;
            this.price = price;
        }

        public double FindTotal()
        {
            return price * quantity;
        }
    }
}
