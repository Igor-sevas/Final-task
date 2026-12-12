namespace FinalTask.Primitives
{
    [Serializable]
    public class WrongDiceNumberException : Exception
    {
        public WrongDiceNumberException() { }
        public WrongDiceNumberException(string message) : base(message) { }
    }
}
