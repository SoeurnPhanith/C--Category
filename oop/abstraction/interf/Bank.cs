using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.interf
{
    internal class Bank : Deposit, WithDraw
    {
        //data member
        private double balance;

        public Bank()
        {
            this.balance = 0.0;
        }
        public void DepositAmount(double amount)
        {
            balance += amount;
            Console.WriteLine($"Deposit amount {amount} $ success.....");
        }
        public void WithDrawAmount(double amount)
        {
            if(amount > balance)
            {
                Console.WriteLine("Can't withdraw!!!!!");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"withdraw amount {amount} $ success!!");
            }
        }

        //main function
        public static void Mainx(String[] args)
        {
            Bank bank = new Bank();

            int op;

            do
            {
                Console.WriteLine("-----------My Banking--------------\n" +
                "1. Deposit money\n" +
                "2. Withdraw money\n" +
                "3. Check Balance\n" +
                "4. Close App");
                Console.Write("Choose your option : ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        {
                            Console.WriteLine("----------Deposit money----------");
                            double amount;

                            Console.Write("How many money to deposit in bank? : ");
                            amount = double.Parse(Console.ReadLine());
                            bank.DepositAmount(amount);
                            break;
                        }
                    case 2:
                        {
                            Console.WriteLine("-------------Withdraw money-----------");
                            double amount;

                            Console.Write("How many money to withdraw in bank? : ");
                            amount = double.Parse(Console.ReadLine());
                            bank.WithDrawAmount(amount);
                            break;
                        }
                    case 3:
                        {
                            Console.WriteLine("---------Check balance-----------");
                            Console.WriteLine("Balance = " + bank.balance);
                            break;
                        }
                    case 4:
                        {
                            Console.WriteLine("Bye");
                            break;
                        }
                }

            } while (op != 4);
        }
    }
}
