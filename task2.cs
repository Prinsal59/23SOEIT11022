using System;

namespace _23SOEIT11022
{
    class PatternProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enrollment No: 23SOEIT11022");
            Console.WriteLine("Name: PRINSAL\n");

            int number = 1;   
            int rows = 4;    

            for (int i = 1; i <= rows; i++)   // loop for rows
            {
                for (int j = 1; j <= i; j++)  
                {
                    Console.Write(number + " ");
                    number++;
                }
                Console.WriteLine(); 
            }

            Console.ReadLine();
        }
    }
}
