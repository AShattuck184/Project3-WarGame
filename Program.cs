/**
*--------------------------------------------------------------------
* File name: Program.cs
* Project name: P3 CA
* Solution name: P3 CA
*--------------------------------------------------------------------
* Author’s name and email: Alexandria Shattuck, shattuckam@etsu.edu
* Course-Section: CSCI 1260-001
* Creation Date: March 20, 2024
* Modified Date: March 31, 2024
* -------------------------------------------------------------------
*/
using System.Numerics;

namespace P3_CA
{
    internal class Program
    {
        public static bool isPlaying = true;
        public static Player player1 = new Player();
        public static Player player2 = new Player();
        public static int round = 1;
        
        static void Main(string[] args)
        {
            // Starts the game
            GameFlow.Start(player1, player2);
            while (isPlaying)
            {
                for (int i = 0; i < 52; i++)
                {
                    GameFlow.Gameplay(player1, player2, round);
                    round++;
                }

                round = 1;
                GameFlow.Ending(player1, player2);
            }
        }
    }
}
