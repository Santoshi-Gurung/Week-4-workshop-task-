// class Program
// {
//     static void Main(string[] args)
//     {
//         // Operators class methods
//         Operators.Addition(20, 6);
//         Operators.Subtraction(20, 6);
//         Operators.Multiplication(20, 6);
//         Operators.Division(20, 6);
//         Operators.OddEvenCheck(20);

//         // NullOperations method
//         NullOperations.PerformNullChecks();
//         NullOperations.PerformNullCoalescing();
//         NullOperations.PerformNullCoalescingAssignment();

//         // IfElse class methods
//         IfElse.CheckAge();

//         // Switch class method
//         SwitchCase.CheckDay();
//     }
// }

using System;

namespace Week4Workshop
{
    class Program
    {
        static void Main(string[] args)
        {
            // ===== Task 1 =====
            // Object 1
            Student s1 = new Student();
            s1.name = "Ujwal";
            s1.age = 22;
            s1.course = "BBA";

            // Object 2
            Student s2 = new Student();
            s2.name = "Ram";
            s2.age = 23;
            s2.course = "BIT";

            // Display
            Console.WriteLine($"Student 1: {s1.name}, {s1.age}, {s1.course}");
            Console.WriteLine($"Student 2: {s2.name}, {s2.age}, {s2.course}");

            // Static field lai class ko naam bata access garne
            Console.WriteLine($"College: {Student.collegeName}");

            // ===== Task 2 =====
            Console.WriteLine("\n===== Task 2 =====");
            Calculator calc = new Calculator();

            calc.PrintWelcome();

            int sum = calc.Add(5, 3);
            Console.WriteLine($"Add(5, 3): {sum}");

            int product = calc.Multiply(4, 5);
            Console.WriteLine($"Multiply(4, 5): {product}");

            int product2 = calc.Multiply(4);
            Console.WriteLine($"Multiply(4): {product2}");

            // ===== Task 3 =====
            Console.WriteLine("\n===== Task 3 =====");
            ParameterDemo demo = new ParameterDemo();

            //ref 
            int number = 5;
            Console.WriteLine($"Before Increase: {number}");
            demo.Increase(ref number);
            Console.WriteLine($"After Increase: {number}");

            //out
            demo.GetFullName(out string fullName);
            Console.WriteLine($"Full Name: {fullName}");

            //params
            int total = demo.SumAll(1, 2, 3, 4, 5);
            Console.WriteLine($"Sum of all numbers: {total}");

            // ===== task 4 =====
            Console.WriteLine("\n===== Task 4 =====");

            //Default constructor
            Player p1 = new Player ();

            //Patareterized constructor
            Player p2 = new Player("Ujwal", 5, 100);

            Console.WriteLine($"Player 1: {p1.playerName}, Level: {p1.level}, Health: {p1.health}");
            Console.WriteLine($"Player 2: {p2.playerName}, Level: {p2.level}, Health: {p2.health}");

            // ===== task 5 =====
            Console.WriteLine("\n===== Task 5 =====");

            // Enum
            Console.WriteLine("Enter a day type (Example: Sunday):");
            string day  = Console.ReadLine() ?? "";

            DayType type;
            if (day == "Friday" || day == "Saturday")
            {
                type = DayType.weekend;
                
            }
            else
            {
                type = DayType.weekday;
            }
            Console.WriteLine($"Day Type: {type}");

            // Record
            Book book1 = new Book("C# Basics", "John Smith", 500);

            // with
            Book book2 = book1 with { title = "Advanced C#", price = 800 };

            
            Console.WriteLine(book1);

            // Deconstruct
            var (title, author, price) = book2;
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Price: {price}");
        }


    }
}