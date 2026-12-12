namespace FinalTask.Games
{
    public abstract class CasinoGameBase
    {
        protected object[] _parameters;
        public event EventHandler<GameResultEventArgs> OnWin;
        public event EventHandler<GameResultEventArgs> OnLoose;
        public event EventHandler<GameResultEventArgs> OnDraw;
        protected CasinoGameBase(params object[] parameters)
        {
            if (parameters == null) throw new ArgumentNullException(nameof(parameters));
            _parameters = parameters;
            FactoryMethod();
        }
        public abstract void PlayGame();
        protected abstract void FactoryMethod();
        protected void OnWinInvoke(GameResultEventArgs args) => OnWin?.Invoke(this, args);
        protected void OnLooseInvoke(GameResultEventArgs args) => OnLoose?.Invoke(this, args);
        protected void OnDrawInvoke(GameResultEventArgs args) => OnDraw?.Invoke(this, args);

        protected void PrintResult(GameResultEventArgs args)
        {
            Console.WriteLine(args.Message);
        }
    }
}

