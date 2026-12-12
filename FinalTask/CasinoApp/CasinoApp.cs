using System;
using FinalTask.Games;
using FinalTask.Profile;
using FinalTask.Services;
using FinalTask.Interfaces;

namespace FinalTask.CasinoApp
{
    public class Casino : IGame
    {
        private readonly FileSystemSaveLoadService _saveLoadService;
        private readonly BlackjackGame _blackjackGame;
        private readonly DiceGame _diceGame;

        private PlayerProfile _profile;
        private int _currentBet;

        public Casino(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Path must not be empty.", nameof(path));

            _saveLoadService = new FileSystemSaveLoadService(path);
            _blackjackGame = new BlackjackGame(36);
            _diceGame = new DiceGame(2, 1, 6);

            _blackjackGame.OnWin += OnWinHandler;
            _blackjackGame.OnLoose += OnLooseHandler;
            _blackjackGame.OnDraw += OnDrawHandler;

            _diceGame.OnWin += OnWinHandler;
            _diceGame.OnLoose += OnLooseHandler;
            _diceGame.OnDraw += OnDrawHandler;
        }

        public void StartGame()
        {
            Greet();
            LoadOrCreateProfile();

            CasinoGameBase game = ChooseGame();

            if (game == null)
            {
                SaveProfile();
                SayGoodbye();
                return;
            }

            if (_profile.Bank <= 0)
            {
                Console.WriteLine("No money? Kicked!");
                SaveProfile();
                SayGoodbye();
                return;
            }

            MakeBet();
            Play(game);
            SaveProfile();
            SayGoodbye();
        }

        private void Greet()
        {
            Console.WriteLine("=== Welcome to the Casino ===");
        }

        private void LoadOrCreateProfile()
        {
            string raw = _saveLoadService.LoadData("profile");
            bool loaded = false;

            if (!string.IsNullOrWhiteSpace(raw))
            {
                try
                {
                    _profile = PlayerProfile.Parse(raw);
                    loaded = true;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Save file is corrupted. Creating a new profile.");
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("Save file is invalid. Creating a new profile.");
                }
            }

            if (!loaded)
            {
                Console.Write("Enter your name: ");
                string name = Console.ReadLine();
                _profile = new PlayerProfile(name, 100);
            }

            if (loaded && _profile.Bank > PlayerProfile.MaxBank)
            {
                _profile.Bank /= 2;
                Console.WriteLine("Half the money went to the bar!");
            }

            Console.WriteLine($"Hello, {_profile.Name}! Your bank: {_profile.Bank}");
        }

        private CasinoGameBase ChooseGame()
        {
            while (true)
            {
                Console.WriteLine("Choose a game:");
                Console.WriteLine("  1 - Blackjack");
                Console.WriteLine("  2 - Dice");
                Console.WriteLine("  0 - Exit");
                Console.Write("> ");

                string input = Console.ReadLine()?.Trim();
                switch (input)
                {
                    case "1": return _blackjackGame;
                    case "2": return _diceGame;
                    case "0": return null;
                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
        }

        private void MakeBet()
        {
            while (true)
            {
                Console.Write($"Enter your bet (bank: {_profile.Bank}): ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int bet))
                {
                    Console.WriteLine("Not a number, try again.");
                    continue;
                }
                if (bet <= 0)
                {
                    Console.WriteLine("Bet must be greater than zero.");
                    continue;
                }
                if (bet > _profile.Bank)
                {
                    Console.WriteLine("Not enough money in the bank.");
                    continue;
                }

                _currentBet = bet;
                return;
            }
        }

        private void Play(CasinoGameBase game)
        {
            switch (game)
            {
                case BlackjackGame bj:
                    bj.SetBet(_currentBet);
                    break;
                case DiceGame dg:
                    dg.SetBet(_currentBet);
                    break;
                default:
                    throw new InvalidOperationException("Unknown game type.");
            }

            game.PlayGame();
        }

        private void SaveProfile()
        {
            _saveLoadService.SaveData(_profile.ToString(), "profile");
        }

        private void SayGoodbye()
        {
            Console.WriteLine($"Goodbye, {_profile.Name}! Final bank: {_profile.Bank}");
        }

        private void OnWinHandler(object sender, GameResultEventArgs args)
        {
            _profile.Bank += args.Amount;

            if (_profile.Bank > PlayerProfile.MaxBank)
            {
                _profile.Bank = PlayerProfile.MaxBank;
                Console.WriteLine("You have ruined the casino! Bank capped at MaxBank.");
            }

            PrintGameResult(args);
        }

        private void OnLooseHandler(object sender, GameResultEventArgs args)
        {
            _profile.Bank -= args.Amount;
            PrintGameResult(args);
        }

        private void OnDrawHandler(object sender, GameResultEventArgs args)
        {
            PrintGameResult(args);
        }
        private void PrintGameResult(GameResultEventArgs args)
        {
            Console.WriteLine(args.Message);
            Console.WriteLine($"Bank: {_profile.Bank}");
        }
    }
}