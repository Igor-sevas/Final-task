namespace FinalTask.Primitives
{
    readonly struct Dice
    {
        private readonly int _min;
        private readonly int _max;
        private static readonly Random _random = new Random();
        public int Number { get => _random.Next(_min, _max + 1); }

        public Dice(int min, int max)
        {
            if (min < 1) throw new WrongDiceNumberException($"Invalid min value = {min}. Allowed range: from 1 to {int.MaxValue}.");
            if (max == int.MaxValue) throw new WrongDiceNumberException($"Invalid max value = {max}. Maximum allowed value is {int.MaxValue - 1}.");
            if (max < 1) throw new WrongDiceNumberException($"Invalid max value = {max}. Allowed range: from 1 to {int.MaxValue}.");
            if (min > max) throw new WrongDiceNumberException($"min = {min} cannot be greater than max = {max}.");
            _min = min;
            _max = max;
        }
    }
}
