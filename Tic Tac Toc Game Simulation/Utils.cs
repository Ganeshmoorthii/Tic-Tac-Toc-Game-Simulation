using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tic_Tac_Toc_Game_Simulation
{
    internal class Utils
    {
        char[,] board;
        public Utils(char[,] board) {
            this.board = board;
        }
        public bool validMove(int[] mo_arr)
        {
            int x = mo_arr[0];
            int y = mo_arr[1];
            if (x > 2 || x < 0)
            {
                return false;
            }
            if (y > 2 || y < 0)
            {

                return false;
            }
            if (board[x, y] == 'X' || board[x, y] == 'O')
            {
                return false;
            }
            return true;
        }
        public void PrintBoard(char[,] board)
        {
            Console.WriteLine("\nNow Board ");
            Console.WriteLine("__________");
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    Console.Write(board[i, j] + " | ");
                }
                Console.WriteLine("\n__________");
            }

        }
        public int GetInput(int player_no)
        {
            int move;
            while (true)
            {
                Console.Write("Enter player " + player_no + " move (1-9): ");

                if (!int.TryParse(Console.ReadLine(), out move))
                {
                    Console.WriteLine("Invalid input! Please enter a number between 1 and 9.");
                    continue;
                }

                if (move < 1 || move > 9)
                {
                    Console.WriteLine("Move must be between 1 and 9!");
                    continue;
                }

                return move;
            }
        }
        public bool CheckWins(char[,] board, char curr)
        {
            bool isWin = false;
            for (int i = 0; i < board.GetLength(0); i++)
            {
                if (board[i, 0] == curr && board[i, 1] == curr && board[i, 2] == curr)
                {
                    isWin = true;
                }
                if (board[0, i] == curr && board[1, i] == curr && board[2, i] == curr)
                {
                    isWin = true;
                }
                //for(int j = 0; j < board.GetLength(1); j++)
                //{

                //}
            }
            if (board[0, 0] == curr && board[1, 1] == curr && board[2, 2] == curr)
            {
                isWin = true;
            }
            if (board[0, 2] == curr && board[1, 1] == curr && board[2, 0] == curr)
            {
                isWin = true;
            }
            return isWin;

        }
    }
}
