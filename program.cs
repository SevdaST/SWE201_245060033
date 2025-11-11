using System;

namespace SWE201_245060033
{
    class Program
    {
        static void Main(string[] args)
        {
            // Using the default constructor
            Student s1 = new Student();
            s1.PrintInfo();

            // Using the parameterized constructor
            Student s2 = new Student("Sevda ST", 245060033);

            // Modifying a property
            s2.Age = 48;

            // Using the ToString() function
            Console.WriteLine(s2.ToString());

            // Preventing the console from closing immediately
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
