using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.collection.list
{
    class Student
    {
        public int id;
        public string name;
        public string gender;

        public Student(int id, string name, string gender)
        {
            this.id = id;
            this.name = name;
            this.gender = gender;
        }
        
       
    }
    internal class ListObject
    {
       public static void Mainx(String[] args)
        {
            List<Student> sortList = new List<Student>();
            List<Student> studentsList = new List<Student>()
            {
                new Student(1, "Sophal", "male"),
                new Student(2, "Vimean", "femlae"),
                new Student(5, "Phary", "male"), 
                new Student(4, "Sopha", "male"), 
                new Student(3, "SOk", "male")
            };

            //output
            for (int i=0; i<studentsList.Count; i++)
            {
                Console.WriteLine(
                    studentsList[i].id + "\t\t" +
                    studentsList[i].name + "\t\t" + 
                    studentsList[i].gender
                );
            }

            //sort
            sortList = studentsList.OrderBy(stList => stList.id).ToList();
            Console.WriteLine("After sort studenet(ASC) : ");
            foreach(Student s in sortList)
            {
                Console.WriteLine($"{s.id}\t\t{s.name}\t\t{s.gender}");
            }

            Console.WriteLine("Sort DESC :"); 
            studentsList = studentsList.OrderByDescending(list => list.name).ToList();
            foreach (Student s in studentsList)
            {
                Console.WriteLine($"{s.id}\t\t{s.name}\t\t{s.gender}");
                    
                studentsList.Find(find => find.id == s.id);
            }

            
        }      
    }
}
