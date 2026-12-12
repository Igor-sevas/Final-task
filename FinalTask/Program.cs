using System;
using FinalTask.Primitives;
namespace FinalTask
{ 

    internal class Program
    {
        static void Main(string[] args)
        {
            var random = new Random();

            CardSuit[] suits = Enum.GetValues<CardSuit>();
            CardRank[] ranks = Enum.GetValues<CardRank>();

            var card = new Card(
                suits[random.Next(suits.Length)],
                ranks[random.Next(ranks.Length)]);

            Console.WriteLine($"The card is the {card.Rank} of {card.Suit}");
        }
    }
}