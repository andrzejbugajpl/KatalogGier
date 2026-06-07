using KatalogGier.Data;
using KatalogGier.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KatalogGier.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var model = new AdminViewModel
            {
                Games = _context.Games
                    .OrderBy(g => g.Title)
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Create(AdminViewModel model)
        {
            bool exists = _context.Games.Any(g =>
                g.Title.ToLower() == model.NewGame.Title.ToLower());

            if (!exists)
            {
                _context.Games.Add(model.NewGame);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var game = _context.Games.FirstOrDefault(g => g.Id == id);

            if (game != null)
            {
                _context.Games.Remove(game);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}