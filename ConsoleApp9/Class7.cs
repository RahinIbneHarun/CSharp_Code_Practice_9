using System;

namespace CombinedProgram
{
    public class NumberChecker
    {
        public void CheckEvenOdd(int number)
        {
            if (number % 2 == 0)
                Console.WriteLine("The number is Even.");
            else
                Console.WriteLine("The number is Odd.");
        }
    }
}
