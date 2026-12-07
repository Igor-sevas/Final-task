namespace FinalTask
{
    public class WrongDiceNumberException : Exception
    {
        public WrongDiceNumberException() { }
        public WrongDiceNumberException(string message) : base(message) { }
    }
}
