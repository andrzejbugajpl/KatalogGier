using System.ComponentModel.DataAnnotations;

namespace KatalogGier.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public int GameId { get; set; }

        public Game? Game { get; set; }

        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}