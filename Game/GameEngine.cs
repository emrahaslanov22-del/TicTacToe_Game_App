using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe_Game_App.Game
{
    public class GameEngine
    {
        public string[,] Board = new string[3, 3];

        public bool CheckWin(string p)
        {
            for (int i = 0; i < 3; i++)
            {
                if (Board[i, 0] == p && Board[i, 1] == p && Board[i, 2] == p)
                {
                    return true;
                }

                if (Board[0, i] == p && Board[1, i] == p && Board[2, i] == p)
                {
                    return true;
                }
            }

            if (Board[0, 0] == p && Board[1, 1] == p && Board[2, 2] == p)
            {
                return true;
            }

            if (Board[0, 2] == p && Board[1, 1] == p && Board[2, 0] == p)
            {
                return true;
            }

            return false;
        }

        public bool ApplyMove(string player, int pos)
        {
            int r = (pos - 1) / 3;
            int c = (pos - 1) % 3;

            if (Board[r, c] != null)
            {
                return false;
            }

            Board[r, c] = player;

            if (CheckWin(player))
            {
                Console.Clear();
                Show();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{player} Win...");
                Console.ResetColor();
            }

            return true;
        }
        public void Show()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(Board[i, j] ?? "-");
                }
                Console.WriteLine();
            }
        }
    }
}
