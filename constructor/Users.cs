using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.constructor
{
    //This class i using Paramaterized Constructor
    internal class Users
    {
        //propoties
        public int userId;
        public string username;
        public string email;
        public string password;
        public string role;

        //paramaterized constructor
        public Users(
            int userId, string username, string email, 
            string password, string role
        )
        {
            this.userId = userId;
            this.username = username;
            this.email = email;
            this.password = password;
            this.role = role;
        }
        public void input()
        {
            Console.WriteLine("Input id : ");
            userId = int.Parse(Console.ReadLine());

            Console.WriteLine("Input username : ");
            username = Console.ReadLine();
        }
        public override string ToString()
        {
            return userId + "\t" + username + "\t" + 
                   email + "\t" + password + "\t" + role;
        }
    }
}
