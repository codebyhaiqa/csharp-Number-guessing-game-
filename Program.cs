using System;
namespace SN_Day2
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Welcome to Haiqa's Number Guessing Game.");
            Console.WriteLine("You have just 3 attempts to guess a number.");
            Console.Write("Enter any Key to start a game...");
            Console.ReadLine();
            int guess, i = 1;
            Random rnd=new Random();
            int Original_num = rnd.Next(1, 100);
            while (i <=3)
            {
                Console.Write("Guess a Number between 1 to 100: ");
                guess = int.Parse(Console.ReadLine());
                if (guess > Original_num)
                    Console.WriteLine("Too High! Try a lower number.");
                else if (guess < Original_num)
                    Console.WriteLine("Too Low! Try a higher number.");
                else if (guess == Original_num)
                    Console.WriteLine("Congratulations! You guess the correct number.");
                if (i == 3 && guess != Original_num)
                {
                    Console.WriteLine("Game Over.");
                    Console.WriteLine($"Guessed Number was: {Original_num}");
                }
                    i++;
            }
        }
    }
}