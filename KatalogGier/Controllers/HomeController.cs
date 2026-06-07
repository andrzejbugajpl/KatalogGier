using KatalogGier.Data;
using KatalogGier.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace KatalogGier.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var newestGames = _context.Games
                .OrderByDescending(g => g.Year)
                .Take(5)
                .ToList();

            var topRatedGames = _context.Games
                .OrderByDescending(g => g.Rating)
                .Take(5)
                .ToList();

            ViewBag.NewestGames = newestGames;
            ViewBag.TopRatedGames = topRatedGames;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}