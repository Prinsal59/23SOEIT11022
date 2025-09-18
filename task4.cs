using System;

namespace _23SOEIT11022
{
    class Product
    {
        int pCode;
        string pName;
        string mName;

        // Default constructor
        public Product()
        {
            pCode = 0;
            pName = "";
            mName = "";
        }

        // Parameterized constructor
        public Product(int pCode, string pName, string mName)
        {
            this.pCode = pCode;
            this.pName = pName;
            this.mName = mName;
        }

        // Method to set details (for default constructor case)
        public void SetDetails(int code, string name, string manufacturer)
        {
            pCode = code;
            pName = name;
            mName = manufacturer;
        }

        // Method to display details
        public void Display()
        {
            Console.WriteLine("Product Code: " + pCode);
            Console.WriteLine("Product Name: " + pName);
            Console.WriteLine("Manufacturer: " + mName);
        }
    }

    class ProductDemo
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enrollment No: 23SOEIT11022");
            Console.WriteLine("Name: PRINSAL\n");

            Product P1;

            if (args.Length == 3)  
            {
                int code = Convert.ToInt32(args[0]);
                string name = args[1];
                string manufacturer = args[2];

                P1 = new Product(); 
                P1.SetDetails(code, name, manufacturer);
            }
            else   
            {
                P1 = new Product(101, "Laptop", "Dell");
            }

            P1.Display();

            Console.ReadLine();
        }
    }
}
