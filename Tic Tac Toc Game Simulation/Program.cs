using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tic_Tac_Toc_Game_Simulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                char[,] board = new char[3, 3];
                Console.WriteLine("Lets Play a Tic Tac Toc Game >>>>>>>>>");
                Console.WriteLine("1. Player to Player");
                Console.WriteLine("2. Player to Computer");
                int choice;

                while (true)
                {
                    Console.Write("Enter your Choice : ");

                    if (int.TryParse(Console.ReadLine(), out choice))
                    {
                        if (choice == 1 || choice == 2)
                            break;
                    }

                    Console.WriteLine("Invalid input! Please enter 1 or 2.");
                }
                switch (choice)
                {
                    case 1:
                        PlayerToPlayer play = new PlayerToPlayer(board);
                        play.Play();
                        break;
                    case 2:
                        PlayerToComputer play1 = new PlayerToComputer(board);
                        play1.Play();
                        break;
                    default:
                        Console.WriteLine("Wrong Input !!!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Something went wrong: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Thanks for playing!");
            }
            
        }
    }
}
