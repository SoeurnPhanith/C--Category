using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace C__PrepareLesson.array_object.crud
{
    internal class MainStudents
    {
        // Create Array object
        static Students[] student = new Students[10];
        static int totalStudents = 0;

        static void Menu()
        {
            Console.WriteLine("-----------Crud Student-------------\n" +
                "0. Exit\n" +
                "1. Create student\n" +
                "2. Show Students\n" +
                "3. Search Students\n" +
                "4. Update Students\n" +
                "5. Remove Students\n" +
                "6. Sort Students\n" +
                "7. Add Students\n"
            );
        }
        static void ClearConsole()
        {
            Console.WriteLine("Press Enter or any key to continue....");
            Console.ReadKey();  // wait for user
            Console.Clear();    // clear screen
        }
        static void CreateStudents()
        {
            Console.WriteLine("----------->>> Create Student <<<-----------");
            Console.Write("How many student you want to insert? : ");
            totalStudents = int.Parse(Console.ReadLine());

            for (int i = 0; i < totalStudents; i++)
            {
                // reference to object
                student[i] = new Students();

                Console.WriteLine($"\n### Student {i + 1}");
                student[i].CreateStudents();
            }

            Console.WriteLine("....>>> Create student success !");
            ClearConsole();
        }
        static void ViewStudents()
        {
            Console.WriteLine("------>>> View Student <<<-----------");
            if (totalStudents.Equals(0))
            {
                Console.WriteLine("....>>>>> No student record!!!");
            }
            for (int i = 0; i < totalStudents; i++)
            {
                student[i].GetStudents();
            }
            ClearConsole();
        }
        static void FindStudents()
        {
            Console.WriteLine("---------->>> Find Students <<<-----------");
            int searchIdStudent;
            bool check = false;

            Console.Write("Enter student id to search : ");
            searchIdStudent = int.Parse(Console.ReadLine());

            for (int i = 0; i < totalStudents; i++)
            {
                if (searchIdStudent.Equals(student[i].Id))
                {
                    //Show students
                    student[i].GetStudents();
                    check = true;
                    break;
                }
            }
            if (!check)
            {
                Console.WriteLine("Student ID not found!");
            }
            ClearConsole();
        }
        static void EditeStudents()
        {
            Console.WriteLine("--------->>> Update Students <<<-------------");
            int updateStudents;
            bool check = false;
            string ans;
            Console.Write("Enter student id for update : ");
            updateStudents = int.Parse(Console.ReadLine());

            for(int i =0; i< totalStudents; i++)
            {
                if (updateStudents.Equals(student[i].Id))
                {
                    Console.WriteLine("Old Information of this students -->>>>>");
                    student[i].GetStudents();

                    Console.Write("Do you want to update? [Y/N]: ");
                    ans = Console.ReadLine();
                    if(ans.Equals("n", StringComparison.OrdinalIgnoreCase)){
                        Console.WriteLine("Yes nevermind!");
                        break;
                    }
                    Console.WriteLine("---------->>> Update Detail <<<--------------");
                    Console.WriteLine("1.   update on name\n" +
                                      "2.   update on age\n" +
                                      "3.   update on subject\n" +
                                      "4.   update on gpa");
                    Console.Write("Enter your choice : ");
                    int updateDetailChoice = int.Parse(Console.ReadLine());
                    switch (updateDetailChoice)
                    {
                        case 1:
                            Console.Write("Enter new name : ");
                            string name = Console.ReadLine();
                            student[i].Name = name;
                            check = true; break;
                        case 2:
                            Console.Write("Enter new age : ");
                            int age = int.Parse(Console.ReadLine());
                            student[i].Age = age;
                            check = true; break;
                        case 3:
                            Console.Write("Enter new subject : ");
                            string subject = Console.ReadLine();
                            check = true;
                            student[i].Subject = subject;break;
                          
                        case 4:
                            Console.Write("Enter new gpa : ");
                            double gpa = double.Parse(Console.ReadLine());
                            if(gpa<0 || gpa > 4.0)
                            {
                                Console.WriteLine("Gpa must be only between 0.0 and 4.0");
                            }
                            else
                            {
                                student[i].GPA = gpa;
                                check = true;
                            }
                                break;
                        default: Console.WriteLine("Invalid field to update!");break;

                    }

                }
            }
            Console.WriteLine((check)? "update success" :  "Can't not updaet");
        }
        static void RemoveStudents()
        {
            Console.WriteLine("------------>>> Remove Students <<<--------------");
            int removeStudentbyId;
            bool check = false;

            Console.Write("Enter student id to remove from class : ");
            removeStudentbyId = int.Parse(Console.ReadLine());

            for(int i=0; i<totalStudents; i++)
            {
                if (removeStudentbyId.Equals(student[i].Id))
                {
                    for(int j = i; j< totalStudents -1; j++)
                    {
                        student[j] = student[j+1];
                    }
                    --totalStudents;
                    check = true;
                }
            }
            Console.WriteLine((check)? "remove student success" : "student id not ");
        }
        public static void Mainx(String[] args)
        {
            int option;
          
            do
            {
                Menu();
                Console.Write("Enter your option : ");
                option = int.Parse(Console.ReadLine());

                switch (option)
                {
                    case 0: Console.WriteLine("Exiting program..."); break;
                    case 1: CreateStudents(); break;
                    case 2: ViewStudents(); break;
                    case 3: FindStudents(); break;
                    case 4: EditeStudents(); break;
                    case 5: RemoveStudents(); break;    
                    default:Console.WriteLine("Invalid option! Please try again."); ClearConsole(); break;
                }

            } while (option != 0);
        }
    }
}
