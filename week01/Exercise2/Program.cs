using System;

class Program
{
    static void Main(string[] args)
    {
        // Ask the user for their grade percentage
        Console.Write("What is your grade percentage? ");
        string answer = Console.ReadLine();
        int grade = int.Parse(answer);

        // Variables to store the letter grade and sign
        string letter = "";
        string sign = "";

        // Determine the letter grade
        if (grade >= 90)
        {
            letter = "A";
        }
        else if (grade >= 80)
        {
            letter = "B";
        }
        else if (grade >= 70)
        {
            letter = "C";
        }
        else if (grade >= 60)
        {
            letter = "D";
        }
        else
        {
            letter ="F";
        }

        // Determine the + or - sign
        int lastDigit = grade % 10;

        if (letter == "A")
        {
            // A can only have A-
            if (grade < 100 && lastDigit < 3)
            {
                sign = "-";
            }
        }
        else if (letter == "F")
        {
            // F will never have a + or -
            sign = "";
        }
        else
        {
            if (lastDigit >= 7)
            {
                sign = "+";
            }
            else if (lastDigit < 3)
            {
                sign = "-";
            }
        }

        // Display the final letter grade
        Console.WriteLine($"Your grade is {letter}{sign}");
        // Determine if the student passed
        if (grade >= 60)
        {
            Console.WriteLine("Congratulations! You passed the course.");
        }
        else
        {
            Console.WriteLine("Don't give up! Keep trying and you'll do better next time.");
        }
    }
}
