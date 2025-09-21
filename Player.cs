/**
*--------------------------------------------------------------------
* File name: Player.cs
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
    internal class Player
    {
        public string name = "CPU";
        public Card currentCard = new Card(); // Current card being played
        public int wins = 0, drawCount = 0;

        public int cardTotal = 26;

        public Deck p1Deck = new Deck();

        /// <summary>
        /// Draws a card for the deck to use each round
        /// </summary>
        public void DrawOne()
        {
            currentCard = p1Deck.CurrentlyInDeck[drawCount];
            drawCount++;
            if (drawCount == 52)
            {
                drawCount = 0;
            }
        }

        /// <summary>
        /// Sets Player 1's name
        /// </summary>
        public void SetName1()
        {
            while (name == "CPU" || name == "")
            {
                Console.WriteLine("What is Player 1's name?");
                name = Console.ReadLine();
                if (name == "CPU" || name == "")
                {
                    Console.WriteLine("Invalid name. Please try again.");
                    Console.ReadLine();
                }
            }
        }

        /// <summary>
        /// Sets Player 2's name
        /// </summary>
        public void SetName2()
        {
            while (name == "CPU" || name == "")
            {
                Console.WriteLine("What is Player 2's name?");
                name = Console.ReadLine();
                if (name == "CPU" || name == "")
                {
                    Console.WriteLine("Invalid name. Please try again.");
                    Console.ReadLine();
                }
                Console.Clear();
            }
        }
    }
}
