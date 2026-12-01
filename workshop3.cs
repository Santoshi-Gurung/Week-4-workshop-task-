using System;

class Operators
{
    public static void Addition(int a, int b)
    {
        Console.WriteLine("Addition: " + (a + b));
    }

    public static void Subtraction(int a, int b)
    {
        Console.WriteLine("Subtraction: " + (a - b));
    }

    public static void Multiplication(int a, int b)
    {
        Console.WriteLine("Multiplication: " + (a * b));
    }

    public static void Division(int a, int b)
    {
        Console.WriteLine("Division: " + (a / b));
    }

    public static void OddEvenCheck(int number)
    {
        string result = (number % 2 == 0)
            ? "Even Number"
            : "Odd Number";

        Console.WriteLine(number + " is " + result);
    }
}

class NullOperations
{
    // Ternary Operator
    public static void PerformNullChecks()
    {
        string? username = null;

        string result = (username == null)
            ? "Username is not available"
            : username;

        Console.WriteLine(result);
    }

    // Null-Coalescing Operator
    public static void PerformNullCoalescing()
    {
        string? username = null;

        string result = username ?? "Username is not available";

        Console.WriteLine(result);
    }

    public static void PerformNullCoalescingAssignment()
    {
        string? username = null;
        username ??= "Guest";
        Console.WriteLine("Updated Username: " + username);
    }
}

class IfElse
{
    public static void CheckAge()
    {
        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        if (age < 0)
        {
            Console.WriteLine("Invalid age.");
        }
        else if (age <= 13)
        {
            Console.WriteLine("You are a child.");
        }
        else if (age <= 19)
        {
            Console.WriteLine("You are a teenager.");
        }
        else if (age <= 59)
        {
            Console.WriteLine("You are an adult.");
        }
        else
        {
            Console.WriteLine("You are a senior.");
        }
    }
}

class SwitchCase
{
    public static void CheckDay()
    {
        Console.Write("Enter a number (1-7): ");

        if (!int.TryParse(Console.ReadLine(), out int dayNumber))
        {
            Console.WriteLine("Invalid day number");
            return;
        }

        switch (dayNumber)
        {
            case 1:
                Console.WriteLine("Sunday");
                break;
            case 2:
                Console.WriteLine("Monday");
                break;
            case 3:
                Console.WriteLine("Tuesday");
                break;
            case 4:
                Console.WriteLine("Wednesday");
                break;
            case 5:
                Console.WriteLine("Thursday");
                break;
            case 6:
                Console.WriteLine("Friday");
                break;
            case 7:
                Console.WriteLine("Saturday");
                break;
            default:
                Console.WriteLine("Invalid day number");
                break;
        }
    }
}