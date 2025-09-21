/**
*--------------------------------------------------------------------
* File name: Create.cs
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
    internal class Create
    {
        /// <summary>
        /// Sets the players' names
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        public static void Name(Player a, Player b)
        {
            a.SetName1();
            b.SetName2();
        }

        /// <summary>
        /// Generates the deck for the players
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        public static void TheirDecks(Player p1, Player p2)
        {
            p1.p1Deck.GenerateDeck();
            p2.p1Deck.GenerateDeck();

            //p1.myDeck.Shuffle();
            //p2.myDeck.Shuffle();
        }
    }
}
