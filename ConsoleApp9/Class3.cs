using System;

namespace CombinedProgram
{
    public class DoWhileLoopPrinter
    {
        public void Print()
        {
            Console.WriteLine("Do While Loop:");
            int i = 1;
            do
            {
                Console.WriteLine(i);
                i++;
            } while (i <= 10);
        }
    }
}
