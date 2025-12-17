using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OOP
{
    internal class CheckUserInput
    {

        public static void Mainx(String [] args)
        {
            //check user must be input only character
            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            bool isValid = Regex.IsMatch(name, @"^[A-Za-z ]+$");

            if (isValid)
                Console.WriteLine("Valid name!");
            else
                Console.WriteLine("Name must contain only letters.");


            //check user must be input number Way1
            Console.Write("Enter number: ");
            string input = Console.ReadLine();

            bool isNumeric = input.All(char.IsDigit);

            if (isNumeric)
            {
                Console.WriteLine("Valid number!");
            }
            else
            {
                Console.WriteLine("Only digits allowed!");
            }



            //check user must be input number Way2
            Console.Write("Enter number: ");
            string num = Console.ReadLine();

            if (int.TryParse(num, out int number))
            {
                Console.WriteLine("Valid number!");
            }
            else
            {
                Console.WriteLine("Input must be numeric!");
            }

        }

    }
}
