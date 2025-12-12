using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tic_Tac_Toc_Game_Simulation
{
    internal class PlayerToComputer
    {
        char[,] board;
        Utils utils;
        public PlayerToComputer(char[,] board)
        {
            this.board = board;
            utils = new Utils(board);
        }
        public void Play()
        {
            
            bool isWin = false;
            int count = 0;
            int curr_player = 1;
            utils.PrintBoard(board);
            do
            {
                if(curr_player == 1)
                {
                    int move = utils.GetInput(curr_player);
                    int x = (move - 1) / 3;
                    int y = (move - 1) % 3;
                    while (!utils.validMove(new int[] { x, y }))
                    {
                        Console.WriteLine("Enter a Valid move !!!");
                        move = utils.GetInput(curr_player);
                        x = (move - 1) / 3;
                        y = (move - 1) % 3;

                    }
                    board[x, y] = 'X';
                    
                    count++;
                    utils.PrintBoard(board);
                    if (utils.CheckWins(board, 'X'))
                    {
                        Console.WriteLine("player " + curr_player + " is Winning !!!");
                        isWin = true;
                    }
                    
                    curr_player = 2;
                    
                }
                else
                {
                    int[] win = winningMove(board);
                    if (win[0] != -1)
                    {
                        board[win[0], win[1]] = 'O';
                    }
                    else
                    {
                        int[] block = blockingMove(board);
                        if (block[0] != -1)
                        {
                            board[block[0], block[1]] = 'O';
                        }
                        else
                        {
                            int[] random = RandomMove(board);
                            board[random[0], random[1]] = 'O';
                        }
                    }
                    count++;
                    Console.WriteLine("\nComputer Move is : ");
                    utils.PrintBoard(board);
                    if (utils.CheckWins(board, 'O'))
                    {
                        Console.WriteLine("Computer is a Winner !!!");
                        isWin = true;
                    }

                    curr_player = 1;
                }
                
            } while (count < 9 && !isWin);
            if (count >= 9 && !isWin)
            {
                Console.WriteLine("Match is Tie !!!");
            }
        }
        public int[] winningMove(char[,] board)
        {
            for(int i = 0; i < board.GetLength(0); i++)
            {
                for(int j = 0; j < board.GetLength(1); j++)
                {
                    if(board[i,j] == '\0')
                    {
                        board[i, j] = 'O';
                        if (utils.CheckWins(board, 'O')){
                            return new int[] { i, j };
                        }
                        board[i, j] = '\0';
                    }
                }
            }
            return new int[] { -1, -1 };
        }

        public int[] blockingMove(char[,] board)
        {
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    if (board[i, j] == '\0')
                    {
                        board[i, j] = 'X';
                        if (utils.CheckWins(board, 'X'))
                        {
                            return new int[] { i, j };
                        }
                        board[i, j] = '\0';
                    }
                }
            }
            return new int[] { -1, -1 };
        }
        public int[] RandomMove(char[,] board)
        {
            while (true)
            {
                Random rand = new Random();
                int x = rand.Next(3);
                int y = rand.Next(3);
                if(utils.validMove(new int[] { x, y }))
                {
                    return new int[] { x, y };
                }
            }
            
        }
    }
}
