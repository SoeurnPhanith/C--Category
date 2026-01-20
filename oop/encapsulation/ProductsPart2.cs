using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OOP.encapsulation
{
    internal class ProductsPart2
    {
        private int id;
        private string name;
        private string description;

        //propities setter
        public void SetId(int id)
        {
            if(id <= 0)
            {
                Console.WriteLine("Id must be more than zero");
            }
            else if(id > 100)
            {
                Console.WriteLine("Id must be less than 100");
            }
            else
            {
                this.id = id;
            }
        }
        public void SetName(string name)
        {
            //check user input must be charater
            bool checkCharater = Regex.IsMatch(name, @"^[A-Za-z ]+$");
            if (checkCharater)
            {
                if (name.Length < 6)
                {
                    Console.WriteLine("Name must be more than 6 character");
                }
                else
                {
                    this.name = name;
                }
            }
            else
            {
                Console.WriteLine("Name must be only character");
            }
        }
        public void SetDesc(string desc)
        {
            this.description = desc;
        }

        //propoties getter
        public int GetId()
        {
            return this.id;
        }
        public string GetName()
        {
            return this.name;
        }
        public string GetDescription()
        {
            return this.description;
        }

    }
}
