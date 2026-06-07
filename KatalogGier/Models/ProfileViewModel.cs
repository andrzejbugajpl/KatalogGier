namespace KatalogGier.Models
{
    public class ProfileViewModel
    {
        public string Email { get; set; } = string.Empty;

        public int TotalGames { get; set; }

        public int PlayingGames { get; set; }

        public int CompletedGames { get; set; }

        public int PlannedGames { get; set; }
    }
}