using System;

namespace CombinedProgram
{
    public class Exercise2PrintStatements
    {
        public void Show()
        {
            double doubleNumber = 10.12345;

            Console.Write("Console.Write (no newline): ");
            Console.Write(doubleNumber);

            Console.WriteLine();

            Console.WriteLine("Console.WriteLine:");
            Console.WriteLine(doubleNumber);

            Console.WriteLine("Concatenation: The number is " + doubleNumber);

            Console.WriteLine($"Interpolation: The number is {doubleNumber}");

            Console.WriteLine(String.Format("String.Format: The number is {0}", doubleNumber));
        }
    }
}
