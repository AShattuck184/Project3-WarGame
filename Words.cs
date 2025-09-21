/**
*--------------------------------------------------------------------
* File name: Words.cs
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
    internal class Words
    {
        /// <summary>
        /// Greets the user and displays the game's rules
        /// </summary>
        public static void Begin()
        {
            Console.WriteLine("Hello, User! Welcome to the card game, War!");
            Console.WriteLine("\nRules:");
            Console.WriteLine("-Each player will play 1 card from their deck.");
            Console.WriteLine("-Whichever card has a higher value will win.");
            Console.WriteLine("-Each time you win, you add all played cards to your deck.");
            Console.WriteLine("-The one with all of the cards at the end wins!");
            Console.WriteLine("\nPress [ENTER] to begin...");
            Console.ReadLine();
            Console.Clear();
        }

        /// <summary>
        /// Creates the template for the names, round num, card total, and wins to fit in
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <param name="round"></param>
        public static void Template(Player p1, Player p2, int round)
        {
            // Shows player names and round number
            int distance = 20; //distance between 1st name and round number
            distance -= p1.name.Length;
            distance = distance / 2;
            Console.Write("{0} wins = {1}", p1.name, p1.wins);
            while (distance > 0)
            {
                Console.Write(" ");
                distance--;
            }
            Console.Write("R{0}", round);
            distance = 20; //distance between round number and 2nd name
            distance -= p1.name.Length;
            distance = distance / 2;
            while (distance > 0)
            {
                Console.Write(" ");
                distance--;
            }
            Console.Write("{0} wins = {1}", p2.name, p2.wins);

            // Shows the current total of cards in hand
            Console.Write("\n{0} cards = {1}", p1.name, p1.cardTotal);
            distance = 20; //distance between each players' number of total cards
            distance -= p1.name.Length;
            if (p1.name.Length % 2 == 0)
            {
                distance += 1;
                while (distance > 0)
                {
                    Console.Write(" ");
                    distance--;
                }
            }
            else if (p1.name.Length % 2 != 0)
            {
                while (distance > 0)
                {
                    Console.Write(" ");
                    distance--;
                }
            }
            Console.Write("{0} cards = {1}", p2.name, p2.cardTotal);

            Console.WriteLine();
            Console.WriteLine();
            p1.currentCard.PrintCard();
            distance = 20; //distance between p1's card and 'vs'
            distance -= p1.name.Length;
            distance = distance / 2;
            while (distance > 0)
            {
                Console.Write(" ");
                distance--;
            }
            Console.Write("vs");
            distance = 20; //distance between 'vs' and p2's card
            distance -= p1.name.Length;
            distance = distance / 2;
            while (distance > 0)
            {
                Console.Write(" ");
                distance--;
            }
            p2.currentCard.PrintCard();
        }

        /// <summary>
        /// Displays who the winner is
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        public static void LastWords(Player p1, Player p2)
        {
            Console.WriteLine("That's all of the cards!");
            Console.WriteLine("\nThe final score: {0} = {1} wins, {2} cards left and {3} = {4} wins, {5} cards left", p1.name, p1.wins, p1.cardTotal, p2.name, p2.wins, p2.cardTotal);

            if (p1.wins > p2.wins)
            {
                Console.WriteLine($"Congratulations! {p1.name} has beaten {p2.name} by wins!");
            }
            else if (p2.wins > p1.wins)
            {
                Console.WriteLine($"Congratulations! {p2.name} has beaten {p1.name} by wins!");
            }
            else
            {
                Console.WriteLine("Oh! Its a draw.");
            }

            if (p1.cardTotal > p2.cardTotal)
            {
                Console.WriteLine($"Congratulations! {p1.name} has beaten {p2.name} by cards!");
            }
            else if (p2.cardTotal > p1.cardTotal)
            {
                Console.WriteLine($"Congratulations! {p2.name} has beaten {p1.name} by cards!");
            }
            else
            {
                Console.WriteLine("Oh! Its a draw.");
            }
        }
    }
}
