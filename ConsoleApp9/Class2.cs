using System;

namespace CombinedProgram
{
    public class WhileLoopPrinter
    {
        public void Print()
        {
            Console.WriteLine("While Loop:");
            int i = 1;
            while (i <= 10)
            {
                Console.WriteLine(i);
                i++;
            }
        }
    }
}
