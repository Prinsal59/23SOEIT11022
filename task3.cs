using System;

namespace _23SOEIT11022
{
    class ArraySearch
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enrollment No: 23SOEIT11022");
            Console.WriteLine("Name: PRINSAL\n");

           
            int[] arr = { 10, 20, 30, 40, 50 };

            Console.Write("Enter element to search: ");
            int searchElement = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            // Linear search
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == searchElement)
                {
                    found = true;
                    break;
                }
            }

            if (found)
                Console.WriteLine("1");  
            else
                Console.WriteLine("0");  

            Console.ReadLine();
        }
    }
}
