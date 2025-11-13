using System;

namespace CombinedProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("===== TASK MENU =====");
                Console.WriteLine("1. LoopProject - For Loop Print");
                Console.WriteLine("2. LoopProject - While Loop Print");
                Console.WriteLine("3. LoopProject - Do While Loop Print");
                Console.WriteLine("4. LoopProject - Exercise2 Print Statements");
                Console.WriteLine("5. Diamond Pattern Printer");
                Console.WriteLine("6. Student Grade Calculator");
                Console.WriteLine("7. Even or Odd Number Checker");
                Console.WriteLine("8. Person Info Demo");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        new ForLoopPrinter().Print();
                        break;
                    case "2":
                        new WhileLoopPrinter().Print();
                        break;
                    case "3":
                        new DoWhileLoopPrinter().Print();
                        break;
                    case "4":
                        new Exercise2PrintStatements().Show();
                        break;
                    case "5":
                        new DiamondPattern().Print();
                        break;
                    case "6":
                        RunStudentGradeCalculator();
                        break;
                    case "7":
                        RunEvenOddChecker();
                        break;
                    case "8":
                        var person = new Person { Name = "John Doe", Age = 30 };
                        Console.WriteLine($"Name: {person.Name}");
                        Console.WriteLine($"Age: {person.Age}");
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Exiting program...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to return to menu...");
                    Console.ReadKey();
                }
            }
        }

        static int GetPositiveIntFromUser(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
                {
                    return n;
                }
                Console.WriteLine("Invalid input. Please enter a positive integer.");
            }
        }

        static void RunStudentGradeCalculator()
        {
            Console.WriteLine("Student Grade Calculator");
            Console.WriteLine("------------------------");

            try
            {
                Console.Write("Enter your score (0-100): ");
                int score = int.Parse(Console.ReadLine());

                char grade = GradeCalculator.GetGrade(score);
                string message = GradeCalculator.GetGradeMessage(grade);

                Console.WriteLine($"\nGrade: {grade}");
                Console.WriteLine($"Message: {message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid numeric score.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        static void RunEvenOddChecker()
        {
            Console.Write("Enter an integer: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                new NumberChecker().CheckEvenOdd(number);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }
    }
}
