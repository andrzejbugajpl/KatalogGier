using System.ComponentModel.DataAnnotations;

namespace KatalogGier.Models
{
    public class Game
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(1970, 2030)]
        public int Year { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [Range(0, 10)]
        public double Rating { get; set; }

        public DateTime PremiereDate { get; set; }

        [Required]
        [StringLength(100)]
        public string Producer { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Publisher { get; set; } = string.Empty;

        [Range(0, 18)]
        public int Pegi { get; set; }

        [Required]
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;
    }
}