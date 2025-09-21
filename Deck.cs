/**
*--------------------------------------------------------------------
* File name: Deck.cs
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
    class Deck
    {
        public List<Card> CurrentlyInDeck;
        public List<int> p1Hand = new List<int>();
        public List<int> p2Hand = new List<int>();

        /// <summary>
        /// Creates the deck then shuffles it
        /// </summary>
        public void GenerateDeck()
        {
            CurrentlyInDeck = new List<Card>(52);
            int place = 0; // tracks the index num within CurrentlyInDeck
            for (int i = 0; i < 4; i++)
            {
                for (int f = 0; f < 13; f++)
                {
                    Card card = new Card();
                    CurrentlyInDeck.Add(card);
                    CurrentlyInDeck[place].suit = (Suit)i;
                    CurrentlyInDeck[place].rank = (Rank)f;
                    place++;
                }
            }
            Extensions.Shuffle(CurrentlyInDeck);
        }
        
        // All instances of the Hearts suit
        int h2 = 2;
        int h3 = 3;
        int h4 = 4;
        int h5 = 5;
        int h6 = 6;
        int h7 = 7;
        int h8 = 8;
        int h9 = 9;
        int h10 = 10;
        int hJ = 11;
        int hQ = 12;
        int hK = 13;
        int hA = 14;

        // All instances of the Spades suit
        int s2 = 2;
        int s3 = 3;
        int s4 = 4;
        int s5 = 5;
        int s6 = 6;
        int s7 = 7;
        int s8 = 8;
        int s9 = 9;
        int s10 = 10;
        int sJ = 11;
        int sQ = 12;
        int sK = 13;
        int sA = 14;

        // All instances of the Diamonds suit
        int d2 = 2;
        int d3 = 3;
        int d4 = 4;
        int d5 = 5;
        int d6 = 6;
        int d7 = 7;
        int d8 = 8;
        int d9 = 9;
        int d10 = 10;
        int dJ = 11;
        int dQ = 12;
        int dK = 13;
        int dA = 14;

        // All instances of the Clubs suit
        int c2 = 2;
        int c3 = 3;
        int c4 = 4;
        int c5 = 5;
        int c6 = 6;
        int c7 = 7;
        int c8 = 8;
        int c9 = 9;
        int c10 = 10;
        int cJ = 11;
        int cQ = 12;
        int cK = 13;
        int cA = 14;

        /// <summary>
        /// Prints the cards within the deck (used for testing)
        /// </summary>
        public void PrintDeck()
        {
            foreach (var card in CurrentlyInDeck)
            {
                card.PrintCard();
            }
        }
    }
    static class Extensions
    {
        private static Random rand = new Random();

        /// <summary>
        /// Shuffles the deck of cards
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="toShuffle"></param>
        public static void Shuffle<T>(this IList<T> toShuffle)
        {
            int n = toShuffle.Count;
            while (n > 1)
            {
                n--;
                int k = rand.Next(n + 1);
                T value = toShuffle[k];
                toShuffle[k] = toShuffle[n];
                toShuffle[n] = value;
            }
        }
    }
}
