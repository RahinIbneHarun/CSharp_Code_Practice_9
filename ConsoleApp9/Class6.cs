using System;

namespace CombinedProgram
{
    public static class GradeCalculator
    {
        public static char GetGrade(int score)
        {
            switch (score)
            {
                case int n when (n >= 90 && n <= 100):
                    return 'A';
                case int n when (n >= 80 && n < 90):
                    return 'B';
                case int n when (n >= 70 && n < 80):
                    return 'C';
                case int n when (n >= 60 && n < 70):
                    return 'D';
                case int n when (n >= 0 && n < 60):
                    return 'F';
                default:
                    throw new ArgumentException("Invalid score. Score must be between 0 and 100.");
            }
        }

        public static string GetGradeMessage(char grade)
        {
            return grade switch
            {
                'A' => "Excellent! You got an A!",
                'B' => "Good job! You got a B!",
                'C' => "Not bad! You got a C.",
                'D' => "You passed, but try harder next time.",
                'F' => "Unfortunately, you failed. Please try again.",
                _ => "Unknown grade value.",
            };
        }
    }
}
