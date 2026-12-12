using FinalTask.CasinoApp;

namespace FinalTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path;
            while (true)
            {
                Console.Write("Enter save folder path: ");
                path = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(path)) break;
                Console.WriteLine("Path must not be empty. Try again.");
            }

            var casino = new Casino(path); 
            casino.StartGame();
        }
    }
}