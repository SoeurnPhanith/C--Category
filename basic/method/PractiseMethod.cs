using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__PrepareLesson.basic.method
{
    internal class PractiseMethod
    {
        //SelfInformation
        static void SelfInfo(
            string id,
            string fullName,
            int age,
            string gender,
            string major,
            string phone
        )
        {
            Console.WriteLine("ID     : " + id);
            Console.WriteLine("Name   : " + fullName);
            Console.WriteLine("Age    : " + age);
            Console.WriteLine("Gender : " + gender);
            Console.WriteLine("Major  : " + major);
            Console.WriteLine("Phone  : " + phone);
        }

        //CalculateGrade
        static string CalculateGrade(int score1, int score2, int score3)
        {
            int total = score1 + score2 + score3;
            double average = total / 3.0;

            if (average >= 90) return "A";
            else if (average >= 80) return "B";
            else if (average >= 70) return "C";
            else if (average >= 60) return "D";
            else return "F";
        }

        //findArea
        static double RectangleArea(double width, double height)
        {
            return width * height;
        }

        //Login
        static void WifiLogin(string wifi_name, string password)
        {
            // Check empty wifi name
            if (string.IsNullOrWhiteSpace(wifi_name))
            {
                Console.WriteLine("Wifi name is required");
            }
            else
            {
                // Check empty password
                if (string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine("Password is required");
                }
                else
                {
                    // Check wifi name
                    if (wifi_name != "School_Wifi")
                    {
                        Console.WriteLine("Wifi name not found");
                    }
                    else
                    {
                        // Check password
                        if (password != "12345678")
                        {
                            Console.WriteLine("Wrong password");
                        }
                        else
                        {
                            Console.WriteLine("Wifi connected successfully");
                        }
                    }
                }
            }
        }

        //5.FinxMax
        static int FindMax(int a, int b, int c)
        {
            int max = (a > b && a > c) ? a :
                      (b > a && b > c) ? b : c;

            return max;
        }

        //6.FIndMix
        static int FindMin(int a, int b, int c)
        {
            int min = (a < b && a < c) ? a :
                      (b < a && b < c) ? b : c;

            return min;
        }

       
        static void FindSumOfLoop(int n)
        {
            int sum = 0;

            for (int i = 1; i <= n; i++)
            {
                sum += i;

                // Print sequence
                if (i < n)
                    Console.Write(i + " + "); // print "1 + 2 + 3 + ..."
                else
                    Console.Write(i); // last number, no plus
            }

            Console.WriteLine(" = " + sum); // print total
        }

        //7.SumofLoop2()
        static void FindSumOfMultiplesOf3()
        {
            Console.Write("Enter a number (n): ");
            int n = int.Parse(Console.ReadLine()); // get user input
            int sum = 0;

            // Loop multiples of 3 up to n
            for (int i = 3; i <= n; i += 3)
            {
                sum += i;

                // Print sequence
                if (i + 3 <= n)
                    Console.Write(i + " + ");
                else
                    Console.Write(i);
            }

            Console.WriteLine(" = " + sum);
        }
        //8.Find only event number
        static void FindOnlyEvenNumber()
        {
            int n;

            while (true) // infinite loop until user enter even number
            {
                Console.Write("Enter a number (even only): ");
                n = int.Parse(Console.ReadLine());

                if (n % 2 == 0)
                {
                    Console.WriteLine("You entered an even number: " + n);
                    break; // exit loop when even number is entered
                }
                else
                {
                    Console.WriteLine("Not an even number! Please try again.");
                }
            }
        }

        //9.findTheWinnder
        static void FindTheVoteWinner()
        {
            int flutter = 0;
            int spring_boot = 0;
            int laravel = 0;
            string option = "";

            do
            {
                Console.WriteLine("=============Vote============\n" +
                    "1. Flutter\n" +
                    "2. Spring Boot\n" +
                    "3. Laravel\n" +
                    "Type 'stop' to finish voting\n");

                Console.Write("Please vote: ");
                option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                    case "flutter":
                    case "Flutter":
                        flutter++;
                        Console.WriteLine("You voted for Flutter\n");
                        break;
                    case "2":
                    case "spring boot":
                    case "Spring Boot":
                        spring_boot++;
                        Console.WriteLine("You voted for Spring Boot\n");
                        break;
                    case "3":
                    case "laravel":
                    case "Laravel":
                        laravel++;
                        Console.WriteLine("You voted for Laravel\n");
                        break;
                    case "stop":
                        // do nothing, exit loop
                        break;
                    default:
                        Console.WriteLine("Invalid option! Please try again.\n");
                        break;
                }

            } while (option.ToLower() != "stop");

            // Print total votes
            Console.WriteLine("=============Total Result============");
            Console.WriteLine("Flutter: " + flutter + " votes");
            Console.WriteLine("Spring Boot: " + spring_boot + " votes");
            Console.WriteLine("Laravel: " + laravel + " votes");

            // Find winner
            int maxVote = Math.Max(flutter, Math.Max(spring_boot, laravel));
            if (maxVote == 0)
            {
                Console.WriteLine("No votes were cast!");
            }
            else
            {
                Console.Write("Winner: ");
                if (flutter == maxVote) Console.Write("Flutter ");
                if (spring_boot == maxVote) Console.Write("Spring Boot ");
                if (laravel == maxVote) Console.Write("Laravel ");
                Console.WriteLine("with " + maxVote + " votes!");
            }
        }


        public static void Mainx(string[] args)
        {
            //1.call method self info
            SelfInfo(
                "S001","Soeurn Phanith",20,"Male",
                "Software Engineering","012345678"
            );


            Console.WriteLine();
            //2.Calling method calculateGrafe
            string grade = CalculateGrade(85, 90, 88);
            Console.WriteLine("Grade: " + grade);


            Console.WriteLine();
            //3.Calling ReactangleArea
            double area = RectangleArea(50, 6.6);
            Console.WriteLine("Area of Rec : " + area);


            Console.WriteLine();
            //4.Calling wifiLogin
            WifiLogin("", ""); // Output: Wifi name is required
            WifiLogin("School_Wifi", ""); // Output: Password is required
            WifiLogin("Home_Wifi", "12345678"); // Output: Wifi name not found
            WifiLogin("School_Wifi", "11111111"); // Output: Wrong password
            WifiLogin("School_Wifi", "12345678"); // Output: Wifi connected successfully


            Console.WriteLine();
            //5.calling FindMax
            int result = FindMax(10, 25, 15);
            Console.WriteLine("Max value: " + result);


            Console.WriteLine();
            //6.calling findMin
            int minValue = FindMin(10, 25, 5);
            Console.WriteLine("Min value: " + minValue);


            Console.WriteLine();
            //7.calling FindSumOfLoop
            FindSumOfLoop(10);


            Console.WriteLine();
            //calling FInsUmOfLoop2
            FindSumOfMultiplesOf3();


            Console.WriteLine();
            //calling FIndEventNumber
            FindOnlyEvenNumber();


            Console.WriteLine();
            //calling findTheWinner
            FindTheVoteWinner();

        }
    }
}
