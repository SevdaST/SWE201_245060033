using System;

namespace SWE201_245060033
{
    class Student
    {
        // Member variables (fields)
        private string name;
        private int age;

        // Properties (get/set)
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value >= 0)
                    age = value;
                else
                    Console.WriteLine("Age cannot be negative!");
            }
        }

        // Empty constructor
        public Student()
        {
            name = "Unknown";
            age = 0;
        }

        // Constructor with parameters
        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        // Member function
        public void PrintInfo()
        {
            Console.WriteLine($"Student Name: {name}, Age: {age}");
        }

        // ToString() override
        public override string ToString()
        {
            return $"[ToString] Name: {name}, Age: {age}";
        }
    }
}
