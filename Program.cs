using System;

namespace immutableID
{
    class Student
    {
        public int Id { get; init; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Student()
        {
            Id = 0;
            FirstName = "";
            LastName = "";
        }

        public Student(int i, string first, string last)
        {
            Id = i;
            FirstName = first;
            LastName = last;
        }

        public Student(int i)
        {
            Id = i;
            FirstName = "";
            LastName = "";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Student student1 = new Student(101);
            student1.FirstName = "Eric";
            student1.LastName = "Andre";

            Student student2 = new Student(102, "Jeremy", "Camp");

            Console.WriteLine("Student 1:");
            Console.WriteLine($"ID: {student1.Id}, First Name: {student1.FirstName}, Last Name: {student1.LastName}\n");

            Console.WriteLine("Student 2:");
            Console.WriteLine($"ID: {student2.Id}, First Name: {student2.FirstName}, Last Name: {student2.LastName}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}