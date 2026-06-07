using KatalogGier.Data;
using KatalogGier.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KatalogGier.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            string userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var user =
                await _userManager.GetUserAsync(User);

            var games = _context.UserGames
                .Where(x => x.UserId == userId)
                .ToList();

            var model = new ProfileViewModel
            {
                Email = user?.Email ?? "",

                TotalGames = games.Count,

                PlayingGames =
                    games.Count(g => g.Status == "Gram"),

                CompletedGames =
                    games.Count(g => g.Status == "Ukończona"),

                PlannedGames =
                    games.Count(g => g.Status == "Planuję")
            };

            return View(model);
        }
    }
}