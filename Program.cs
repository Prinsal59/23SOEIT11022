using System;

namespace _23SOEIT11022
{
    class Demo
    {
        private int n1;
        public static int n2 = 20;

        public Demo(int value)
        {
            n1 = value;
        }

        public int N1
        {
            get { return n1; }
            set { n1 = value; }
        }
    }

    class DemoImplemented
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enrollment No: 23SOEIT11022");
            Console.WriteLine("Name: PRINSAL \n");

            Demo obj = new Demo(10);

            int addition = obj.N1 + Demo.n2;
            int multiplication = obj.N1 * Demo.n2;

            Console.WriteLine("Value of n1: " + obj.N1);
            Console.WriteLine("Value of n2: " + Demo.n2);
            Console.WriteLine("Addition (n1 + n2) = " + addition);
            Console.WriteLine("Multiplication (n1 * n2) = " + multiplication);

            Console.ReadLine(); // <- Keeps window open
        }
    }
}
