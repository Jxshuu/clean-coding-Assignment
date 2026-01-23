using System;

namespace Assignment
{
    public class ConsoleReader
    {
        public static int ReadInteger(string prompt)
        {
            while (true)
            {
                Console.Write(prompt + ": > ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                    return value;

                Console.WriteLine("Invalid number. Please enter an integer.");
            }
        }

        public static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt + ": > ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out double value))
                    return value;

                Console.WriteLine("Invalid number. Please enter a number.");
            }
        }

        public static string ReadString(string prompt)
        {
            Console.Write(prompt + ": > ");
            return Console.ReadLine();
        }
    }
}