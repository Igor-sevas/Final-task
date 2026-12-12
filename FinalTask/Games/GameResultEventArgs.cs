using System;

namespace FinalTask.Games
{
    public class GameResultEventArgs : EventArgs
    {
        public int Amount { get; }
        public string Message { get; }

        public GameResultEventArgs(int amount, string message)
        {
            Amount = amount;
            Message = message;
        }

    }
}