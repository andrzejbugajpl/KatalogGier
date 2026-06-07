using System.ComponentModel.DataAnnotations;

namespace KatalogGier.Models
{
    public class UserGame
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int GameId { get; set; }

        public Game? Game { get; set; }

        [Required]
        public string Status { get; set; } = "Planuję";

        [Range(1, 10)]
        public int? UserRating { get; set; }

        [StringLength(500)]
        public string? Note { get; set; }
    }
}