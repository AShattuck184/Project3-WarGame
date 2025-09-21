/**
*--------------------------------------------------------------------
* File name: Card.cs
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
    internal class Card
    {
        public Suit suit;
        public Rank rank;

        /// <summary>
        /// Displays the rank and suit of a card
        /// </summary>
        public void PrintCard()
        {
            Console.Write("{0} of {1}", rank, suit);
        }
    }
}
