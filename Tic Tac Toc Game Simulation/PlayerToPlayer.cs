using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tic_Tac_Toc_Game_Simulation
{
    internal class PlayerToPlayer
    {
        char[,] board = new char[3, 3];
        
        public PlayerToPlayer(char[,] board) { 
            this.board = board;
        }
        public void Play()
        {
            Utils utils = new Utils(board);
            bool isWin = false;
            int count = 0;
            int curr_player = 1;
            utils.PrintBoard(board);
            do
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

                if (curr_player == 1)
                {
                    board[x, y] = 'X';
                }
                else
                {
                    board[x, y] = 'O';
                }
                    count++;
                utils.PrintBoard(board);
                if (utils.CheckWins(board,curr_player==1?'X':'O'))
                {
                    Console.WriteLine("player " + curr_player + " is Winning !!!");
                    isWin = true;
                }
                if (curr_player == 1)
                {
                    curr_player = 2;
                }
                else
                {
                    curr_player = 1;
                }
            } while (count<9 && !isWin);
            if (count >= 9 && !isWin)
            {
                Console.WriteLine("Match is Tie !!!");
            }
        }

    }
}
