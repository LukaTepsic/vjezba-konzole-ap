using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Task 1: Read user input and display the smallest and largest number
        List<int> numbers = new List<int>();
        string input;

        Console.WriteLine("Please enter numbers (type 'exit' to finish):");
        while ((input = Console.ReadLine()) != "exit")
        {
            if (int.TryParse(input, out int number))
            {
                numbers.Add(number);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }

        if (numbers.Count > 0)
        {
            Console.WriteLine($"Smallest number: {numbers.Min()}");
            Console.WriteLine($"Largest number: {numbers.Max()}");
        }
        else
        {
            Console.WriteLine("No numbers were entered.");
        }

        // Task 2: Read positive numbers until a word is entered
        List<int> positiveNumbers = new List<int>();

        Console.WriteLine("Please enter positive numbers (type 'stop' to finish):");
        while ((input = Console.ReadLine()) != "stop")
        {
            if (int.TryParse(input, out int positiveNumber) && positiveNumber > 0)
            {
                positiveNumbers.Add(positiveNumber);
            }
            else if (input != "stop")
            {
                Console.WriteLine("Invalid input. Please enter a positive number.");
            }
        }

        if (positiveNumbers.Count > 0)
        {
            Console.WriteLine($"Sum of positive numbers: {positiveNumbers.Sum()}");
        }
        else
        {
            Console.WriteLine("No positive numbers were entered.");
        }
    }
}
