using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KatalogGier.Data;

namespace KatalogGier.Controllers
{
    public class GamesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GamesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string searchString, string sortOrder, string genre)
        {
            var games = _context.Games.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                games = games.Where(g => g.Title.Contains(searchString));

            if (!string.IsNullOrEmpty(genre))
                games = games.Where(g => g.Genre == genre);

            games = sortOrder switch
            {
                "rating" => games.OrderByDescending(g => g.Rating),
                "newest" => games.OrderByDescending(g => g.Year),
                "oldest" => games.OrderBy(g => g.Year),
                _ => games.OrderBy(g => g.Title)
            };

           
            ViewBag.Genres = _context.Games
                .GroupBy(g => g.Genre)
                .Select(g => new { Genre = g.Key, Count = g.Count() })
                .OrderBy(g => g.Genre)
                .ToList();

            ViewBag.SearchString = searchString;
            ViewBag.SortOrder = sortOrder;
            ViewBag.SelectedGenre = genre;

            return View(games.ToList());
        }

        public IActionResult Details(int id)
        {
            var game = _context.Games.FirstOrDefault(g => g.Id == id);

            if (game == null)
                return NotFound();

            ViewBag.Comments = _context.Comments
                .Where(c => c.GameId == id)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return View(game);
        }
    }
}