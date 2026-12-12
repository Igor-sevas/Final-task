using System;
using System.Collections.Generic;
using FinalTask.Primitives;
namespace FinalTask.Games
{

    internal class BlackjackGame : CasinoGameBase
    {

        private static readonly Random _random = new Random();
        private Queue<Card> _deck = new Queue<Card>();
        private readonly List<Card> _playerHand = new List<Card>();
        private readonly List<Card> _dealerHand = new List<Card>();

        private int _bet;

        private static readonly Dictionary<CardRank, int> _rankValues = new Dictionary<CardRank, int>
        {
            { CardRank.Six,   6 },
            { CardRank.Seven, 7 },
            { CardRank.Eight, 8 },
            { CardRank.Nine,  9 },
            { CardRank.Ten,  10 },
            { CardRank.Jack, 10 },
            { CardRank.Queen,10 },
            { CardRank.King, 10 },
            { CardRank.Ace,  11 }
        };
        public BlackjackGame(int cardCount) : base(cardCount) 
        {

            if (cardCount < 8)
                throw new ArgumentOutOfRangeException($"Invalid card count = {cardCount}. Minimum allowed value is 8.", nameof(cardCount));
        }
        public void SetBet(int bet)
        {
            if (bet <= 0)
                throw new ArgumentOutOfRangeException(nameof(bet), "The rate must be greater than zero.");
            _bet = bet;
        }
        protected override void FactoryMethod()
        {
            int count = (int)_parameters[0];
            var cards = new List<Card>(count);

            while (cards.Count < count)
            {
                var suit = (CardSuit)_random.Next(0, 4); 
                var rank = (CardRank)_random.Next(0, 9);
                cards.Add(new Card(suit, rank));
            }

            Shuffle(cards);
        }

        private void Shuffle(List<Card> cards)
        {
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                Card tmp = cards[i];
                cards[i] = cards[j];
                cards[j] = tmp;
            }

            _deck.Clear();
            foreach (var c in cards)
                _deck.Enqueue(c);
        }
        public override void PlayGame()
        {
            _playerHand.Clear();
            _dealerHand.Clear();

            _playerHand.Add(_deck.Dequeue());
            _playerHand.Add(_deck.Dequeue());
            _dealerHand.Add(_deck.Dequeue());
            _dealerHand.Add(_deck.Dequeue());

            int playerScore = CalculateScore(_playerHand);
            int dealerScore = CalculateScore(_dealerHand);
            if (playerScore > dealerScore)
            {
                OnWinInvoke(new GameResultEventArgs(_bet, $"The player won: {playerScore} vs. {dealerScore}."));
                return;
            }
            if (playerScore < dealerScore)
            {
                OnLooseInvoke(new GameResultEventArgs(_bet, $"The computer won: {dealerScore} vs. {playerScore}."));
                return;
            }
            _playerHand.Add(_deck.Dequeue());
            _dealerHand.Add(_deck.Dequeue());
            playerScore = CalculateScore(_playerHand);
            dealerScore = CalculateScore(_dealerHand);

            if (playerScore == dealerScore && playerScore < 21)
            {
                _playerHand.Add(_deck.Dequeue());
                _dealerHand.Add(_deck.Dequeue());
                playerScore = CalculateScore(_playerHand);
                dealerScore = CalculateScore(_dealerHand);
            }
            if (playerScore <= 21 && (dealerScore > 21 || dealerScore < playerScore))
            {
                OnWinInvoke(new GameResultEventArgs(_bet, $"The player won: {playerScore} vs. {dealerScore}."));
                return;
            }
            if (dealerScore <= 21 && (playerScore > 21 || playerScore < dealerScore))
            {
                OnLooseInvoke(new GameResultEventArgs(_bet, $"The computer won: {dealerScore} vs. {playerScore}."));
                return;
            }

            OnDrawInvoke(new GameResultEventArgs(_bet, $"Draw: {playerScore} vs. {dealerScore}"));
        }

        private int CalculateScore(List<Card> hand)
        {
            int total = 0;
            int aces = 0;

            foreach (var card in hand)
            {
                total += _rankValues[card.Rank];
                if (card.Rank == CardRank.Ace)
                    aces++;
            }

            while (total > 21 && aces > 0)
            {
                total -= 10;
                aces--;
            }

            return total;
        }
    }
}