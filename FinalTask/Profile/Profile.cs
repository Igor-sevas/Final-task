namespace FinalTask.Profile
{
    public class PlayerProfile
    {
        public const int MaxBank = 1_000_000;
        public string Name { get; set; }
        public int Bank { get; set; }
        public PlayerProfile(string name, int bank)

        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name must not be empty.", nameof(name));
            if (bank < 0)
                throw new ArgumentException("Bank must not be negative", nameof(bank));
            Name = name;
            Bank = bank;
        }

        public override string ToString() => $"{Name};{Bank}";

        public static PlayerProfile Parse(string data)
        {
            string[] parts = data.Split(';');
            if (parts.Length != 2)
                throw new FormatException("Invalid profile data format.");
            string name = parts[0];
            if (!int.TryParse(parts[1], out int bank))
                throw new FormatException("Invalid bank value.");
            var profile = new PlayerProfile(name, bank);
            return profile;
        }
    }
}