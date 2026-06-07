using KatalogGier.Data;
using KatalogGier.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace KatalogGier.Controllers
{
    [Authorize]
    public class UserGamesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserGamesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Add(int gameId, string status = "Planuję")
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            bool exists = _context.UserGames.Any(x =>
                x.UserId == userId &&
                x.GameId == gameId);

            if (exists)
            {
                TempData["Message"] = "Ta gra jest już w Twojej kolekcji.";
                return RedirectToAction("Details", "Games", new { id = gameId });
            }

            var userGame = new UserGame
            {
                UserId = userId,
                GameId = gameId,
                Status = status
            };

            _context.UserGames.Add(userGame);
            _context.SaveChanges();

            TempData["Message"] = "Gra została dodana do kolekcji.";
            return RedirectToAction("Details", "Games", new { id = gameId });
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var game = _context.UserGames.FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (game != null)
            {
                game.Status = status;
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(MyGames));
        }

        [HttpPost]
        public IActionResult UpdateRating(int id, int? userRating)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var game = _context.UserGames.FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (game != null)
            {
                game.UserRating = userRating;
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(MyGames));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var game = _context.UserGames.FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (game != null)
            {
                _context.UserGames.Remove(game);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(MyGames));
        }

        public IActionResult MyGames()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var games = _context.UserGames
                .Include(x => x.Game)
                .Where(x => x.UserId == userId)
                .ToList();

            // Statystyki przez GroupBy po stronie bazy danych
            var stats = _context.UserGames
                .Where(x => x.UserId == userId)
                .GroupBy(x => x.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            ViewBag.TotalGames = games.Count;
            ViewBag.PlayingGames = stats.FirstOrDefault(s => s.Status == "Gram")?.Count ?? 0;
            ViewBag.CompletedGames = stats.FirstOrDefault(s => s.Status == "Ukończona")?.Count ?? 0;
            ViewBag.PlannedGames = stats.FirstOrDefault(s => s.Status == "Planuję")?.Count ?? 0;

            return View(games);
        }
    }
}