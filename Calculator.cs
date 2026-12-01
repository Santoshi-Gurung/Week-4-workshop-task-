using System;

namespace Week4Workshop
{
    public class Calculator
    {
        // void = kei return gardaina
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // int return garchha
        public int Add(int numOne, int numTwo)
        {
            return numOne + numTwo;
        }

        // numTwo optional ho, pathayena bhane default 1
        public int Multiply(int numOne, int numTwo = 1)
        {
            return numOne * numTwo;
        }
    }
}