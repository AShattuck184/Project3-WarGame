/**
*--------------------------------------------------------------------
* File name: GameFlow.cs
* Project name: P3 CA
* Solution name: P3 CA
*--------------------------------------------------------------------
* Author’s name and email: Alexandria Shattuck, shattuckam@etsu.edu
* Course-Section: CSCI 1260-001
* Creation Date: March 20, 2024
* Modified Date: March 31, 2024
* -------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P3_CA
{
    internal class GameFlow
    {
        /// <summary>
        /// Displays the welcome message, creates the players' deck, and sets the players' names
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        static public void Start(Player p1, Player p2) //Creates initial situation 
        {
            Words.Begin();
            Create.TheirDecks(p1, p2);
            Create.Name(p1,p2);
        }

        /*static public void ShuffleDecks(Player p1, Player p2)
        {
            p1.myDeck.Shuffle();
            p2.myDeck.Shuffle();
        }*/

        /// <summary>
        /// Draws a card to use for the round
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        static public void DrawCards(Player p1, Player p2)
        {
            p1.DrawOne();
            p2.DrawOne();
        }

        /// <summary>
        /// Draws the card for the round, lists the round number, players' names, wins, and card totals, then displays the winner
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <param name="round"></param>
        static public void Gameplay(Player p1, Player p2, int round) // The normal gameplay loop
        {
            GameFlow.DrawCards(p1, p2);
            Words.Template(p1, p2, round);
            GameFlow.CheckWin(p1, p2);
        }

        /// <summary>
        /// Displays the winner and the 'play again?' message
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        static public void Ending(Player p1, Player p2) // Once all the cards have been played
        {
            string answer = "";
            bool correctForm = false;
            Words.LastWords(p1, p2);
            
            // Asks user if they want to play again until they give a y/Y or n/N
            while (!correctForm)
            {
                Console.WriteLine("\nWould you like to play again?: (Y/N)");
                answer = Console.ReadLine();
                answer = answer.ToLower();

                if (answer != "y" && answer != "n")
                {
                    Console.WriteLine("Invalid input.");
                    Console.WriteLine("Press [ENTER] to continue...");
                    Console.ReadLine();
                    Console.Clear();
                    Words.LastWords(p1, p2);
                }

                if (answer == "y" || answer == "n")
                {
                    correctForm = true;
                }
            }

            if (answer == "y")
            {
                PlayingAgain(p1, p2);
                Console.Clear();
            }

            if (answer == "n")
            {
                Console.WriteLine("Thanks for playing!");
                Console.WriteLine("Press [ENTER] to exit.");
                Environment.Exit(0);
            }
        }
        /// <summary>
        /// Resets the wins and card totals for each player before each game
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        static public void PlayingAgain(Player p1, Player p2)
        {
            //ShuffleDecks(p1, p2);             MAKE THIS SHUFFLE, SO EACH ROUND IS DIFFERENT?
            p1.wins = 0;
            p2.wins = 0;
            p1.cardTotal = 26;
            p2.cardTotal = 26;
        }

        /// <summary>
        /// Figures out which player wins each round or if they have a tie
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        static public void CheckWin(Player p1, Player p2)
        {
            Console.WriteLine("");
            if ((int)p1.currentCard.rank > (int)p2.currentCard.rank)
            {
                p1.wins++;
                p1.cardTotal++;
                p2.cardTotal--;
                Console.WriteLine($"\nPlayer 1 ({p1.name}) wins this round!");
                Console.WriteLine("Press [ENTER] to keep going...");
                Console.ReadLine();
                Console.Clear();
            }
            else if ((int)p1.currentCard.rank < (int)p2.currentCard.rank)
            {
                p2.wins++;
                p2.cardTotal++;
                p1.cardTotal--;
                Console.WriteLine($"\nPlayer 2 ({p2.name}) wins this round!");
                Console.WriteLine("Press [ENTER] to keep going...");
                Console.ReadLine();
                Console.Clear();
            }
            else
            {
                Console.WriteLine("\nIts a draw!");
                Console.WriteLine("Press [ENTER] to keep going...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
}
