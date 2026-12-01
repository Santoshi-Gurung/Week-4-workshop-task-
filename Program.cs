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
        }
    }
}