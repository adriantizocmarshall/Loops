using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Guess a number!");
            string input = Console.ReadLine();
            int number;

            // While loop to validate user input is a number
            while (!int.TryParse(input, out number))
            {
                Console.WriteLine("That's not a valid response. Please try again.");
                input = Console.ReadLine();
            }

            bool isGuessed = number == 12;

            do // Loops until the user guesses the correct number
            {
                switch (number) // Specific cases for each number guessed by the user, including the correct number
                {
                    case 62: // If the user guessed 62
                        Console.WriteLine("You guessed 62. Try again!");
                        Console.WriteLine("Guess a number!");
                        number = Convert.ToInt32(Console.ReadLine()); 
                        break; // Breaks the loop
                    case 29: // If the user guessed 29
                        Console.WriteLine("You guessed 29. Try again!");
                        Console.WriteLine("Guess a number!");
                        number = Convert.ToInt32(Console.ReadLine());
                        break;
                    case 55: // If the user guessed 55
                        Console.WriteLine("You guessed 55. Try again!");
                        Console.WriteLine("Guess a number!");
                        number = Convert.ToInt32(Console.ReadLine());
                        break;
                    case 12: // If the user guessed 12
                        Console.WriteLine("You guessed the number 12. That is correct!");
                        isGuessed = true;
                        break;
                    default: // If the user guessed any other number
                        Console.WriteLine("You are wrong.");
                        Console.WriteLine("Guess a number!");
                        number = Convert.ToInt32(Console.ReadLine());
                        if (number != 12)
                        {
                            input = Console.ReadLine();
                            while (!int.TryParse(input, out number))
                            {
                                Console.WriteLine("That's not a valid response. Please try again.");
                                input = Console.ReadLine();
                            }
                        }
                        break;
                    }
                }
                while (!isGuessed); // Loops until the user guesses the correct number in collaboration with the do loop

                Console.Read();
            }
        }
    }
