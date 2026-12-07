using System;

namespace FinalTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var random = new Random();

            Suit[] suits = Enum.GetValues<Suit>();
            Rank[] ranks = Enum.GetValues<Rank>();

            var card = new Card(
                suits[random.Next(suits.Length)],
                ranks[random.Next(ranks.Length)]);

            Console.WriteLine($"The card is the {card.Rank} of {card.Suit}");
        }
    }
}