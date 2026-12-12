using FinalTask.Primitives;

namespace FinalTask.Games
{
    public class DiceGame : CasinoGameBase
    {
        private List<Dice> _dice = new List<Dice>();
        private int _bet;

        public DiceGame(int diceCount, int min, int max)
            : base(ValidateCount(diceCount), min, max)
        {
        }

        protected override void FactoryMethod()
        {
            int diceCount = (int)_parameters[0];
            int min = (int)_parameters[1];
            int max = (int)_parameters[2];

            _dice = new List<Dice>(diceCount);
            for (int i = 0; i < diceCount; i++)
                _dice.Add(new Dice(min, max));
        }

        public void SetBet(int bet)
        {
            if (bet <= 0)
                throw new ArgumentOutOfRangeException(nameof(bet), bet,
                    "The rate must be greater than zero.");
            _bet = bet;
        }

        public override void PlayGame()
        {
            if (_bet <= 0)
                throw new InvalidOperationException("The bet is not set. Call SetBet before PlayGame().");

            int playerSum = RollAll();
            int computerSum = RollAll();

            if (playerSum > computerSum)
                OnWinInvoke(new GameResultEventArgs(_bet, $"Player won: {playerSum} vs {computerSum}"));
            else if (playerSum < computerSum)
                OnLooseInvoke(new GameResultEventArgs(_bet, $"Computer won: {computerSum} vs {playerSum}"));
            else
                OnDrawInvoke(new GameResultEventArgs(_bet, $"Draw: {playerSum} vs {computerSum}"));
        }

        private int RollAll()
        {
            int sum = 0;
            foreach (var dice in _dice)
                sum += dice.Number;
            return sum;
        }

        private static int ValidateCount(int diceCount)
        {
            if (diceCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(diceCount), diceCount,
                    "The number of cubes must be greater than zero.");
            return diceCount;
        }
    }
}