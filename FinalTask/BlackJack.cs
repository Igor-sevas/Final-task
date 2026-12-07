namespace Final_Task
{
    public enum Suit
    {
        Hearts, //Червы
        Diamonds, //Бубны
        Clubs, //Трефы
        Spades //Пики
    }
           
    public enum Rank
    {
        Six,
        Seven,
        Eight,
        Nine,
        Ten,
        Jack,
        Queen,
        King,
        Ace
    }

    public readonly struct Card
    {
        public Suit Suit { get; }
        public Rank Rank { get; }

        public Card(Suit suit, Rank rank)
        {
            Suit = suit;
            Rank = rank;
        }


    }


}