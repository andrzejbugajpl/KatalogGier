using KatalogGier.Models;

namespace KatalogGier.Models
{
    public class AdminViewModel
    {
        public List<Game> Games { get; set; } = new();

        public Game NewGame { get; set; } = new();
    }
}