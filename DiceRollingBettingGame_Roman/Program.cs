using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DiceRollingBettingGame_Roman
{
    internal class Program
    {
        static int bank = 100;
        static int mult = 4;
        static int streak = 1;
        static Random rand = new Random();
        
        static void Main(string[] args)
        {
            Menu();
        }

        static void Menu()
        {
            Console.WriteLine("Dice Betting Game");
            Console.WriteLine("1. Start Game");
            Console.WriteLine("2. Rules");
            Console.WriteLine("3. Exit Game");
            Console.WriteLine();
            Console.WriteLine("Choose an option by writing 1 to 3:");
            string optionStr = Console.ReadLine();
            Console.Clear();
            if (optionStr == "1" || optionStr == "2" || optionStr == "3")
            {
                int option = int.Parse(optionStr);
                if (option == 1)
                {
                    Game();
                }
                else if (option == 2)
                {
                    Rules();
                }
                else if (option == 3)
                {
                    Environment.Exit(0);
                }
            }
            else
            {
                Console.WriteLine("Wrong Input");
                Console.WriteLine();
                Menu();
                
            }
            
        }
        
        static void Rules()
        {
            Console.WriteLine("Rules:");
            Console.WriteLine("You have $100, bet some amount");
            Console.WriteLine("We roll the dice, if you guess it right, you win.");
            Console.WriteLine("Game ends when you run out of money.");
            Console.WriteLine();
            Console.WriteLine("Press any key to continue. . .");
            Console.ReadKey(true);
            Console.Clear();
            Menu();
        }

        static void Game()
        {
            while (bank > 0)
            {
                Console.WriteLine($"Your bank: {bank}");
                Console.WriteLine("Enter the betting amount: ");
                string betStr = Console.ReadLine();
                Console.WriteLine();
                if (betStr == null)
                {
                    continue;
                }
                else
                {
                    int bet = int.Parse(betStr);
                    if (bet > bank)
                    {
                        Console.WriteLine("You don't have that much money in your bank.");
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Guess Dice number from 1 to 6");
                        string diceStr = Console.ReadLine();
                        if (diceStr == null)
                        {
                            continue;
                        }
                        else
                        {
                            Console.WriteLine();
                            int dice = int.Parse(diceStr);
                            if (dice > 6 || dice < 1)
                            {
                                Console.WriteLine("You made an input out of range.");
                                continue;
                            }
                            else
                            {
                                int randDice = rand.Next(1, 7);
                                Console.WriteLine($"Dice rolled {randDice}.");
                                if (randDice == dice)
                                {
                                    bank += bet * mult * streak;
                                    Console.WriteLine();
                                    Console.WriteLine($"You guessed right! Your streak is {streak}! You get {bet * mult * streak} money and now your bank is {bank}.");
                                    streak++;
                                    Console.WriteLine();
                                    Console.ReadKey(true);
                                    Console.Clear();
                                }
                                else
                                {
                                    bank -= bet;
                                    streak = 1;
                                    Console.WriteLine();
                                    Console.WriteLine($"You guessed wrong. Now your bank is {bank}.");
                                    Console.WriteLine();
                                    Console.ReadKey(true);
                                    Console.Clear();
                                }
                            }
                        }
                        
                    }
                }
                
            }
            Console.WriteLine("You are out of money. Game Over.");
            Menu();
        }
    }
}
