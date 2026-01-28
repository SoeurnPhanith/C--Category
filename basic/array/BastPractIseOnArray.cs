using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__PrepareLesson.basic.array
{
    
    internal class BastPractIseOnArray
    {
        //i will store it in non return method
        static void InputOnlyEventNumber()
        {
            //declare array
            int[] number = new int[10];
            int size;

            Console.Write("How many data to input in array? : ");
            size = int.Parse(Console.ReadLine());

            for(int i=0; i<size; i++)
            {
                while (true)
                {
                    Console.WriteLine($"Input value of array[{i}]");
                    int num = int.Parse(Console.ReadLine());

                    if(num %2 != 0)
                    {
                        Console.WriteLine("Please input only event number!!");
                        continue;
                    }
                    else
                    {
                        number[i] = num;
                        break;
                    }
                }
            }
        }
        static void ResourceNotDuplicateValue()
        {
            //declare array
            int[] number = new int[10];
            int size;

            Console.Write("How many data to input in array? : ");
            size = int.Parse(Console.ReadLine());

            for(int i=0; i < size; i++)
            {
                while (true)
                {
                    Console.WriteLine($"Input value of array[{i}]");
                    int num = int.Parse(Console.ReadLine());

                    // check duplicate
                    bool isDuplicate = false;
                    for (int j = 0; j < i; j++)
                    {
                        if (number[j] == num)
                        {
                            isDuplicate = true;
                            break;
                        }
                    }

                    if (isDuplicate)
                    {
                        Console.WriteLine("This number already exists! Please enter another number.");
                    }
                    else
                    {
                        number[i] = num;
                        break; // exit while loop
                    }
                }
            }
        }

        //not duplicate + only event or odd number
        static void CheckNotDupilcateAndEventValue(){
            int [] event = new int [10];
            int size;

            Console.Write("How many data you wanna input in array ? : ");
            size = int.Parse(Console.ReadLine());

            for(int i=0; i<size; i++){
                while(true){
                    Console.Write($"Input value of array [{i}] : "); 
                    int number = int.Parse(Console.ReadLine());

                    //check event or odd value
                    if(number%2 != 0){
                        Console.WriteLine("Please input event number!✅"); 
                        continue;
                    }

                    //check dupicate value
                    bool dupicate = false;
                    for(int j=0; j<i; j++){
                        if(event[j] == number){
                            dupicate = true;
                        }
                    }

                    if(dupicate){
                        Console.WriteLine("This value is already exists");
                    }
                    else{
                        event[i] = number;
                        break;
                    }
                }
            }
        }

        public static void Mainx(String[] args)
        {
            CheckNotDupilcateAndEventValue();
        }
    }
}
