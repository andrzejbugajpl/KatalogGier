using KatalogGier.Data;
using KatalogGier.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KatalogGier.Controllers
{
    [Authorize]
    public class CommentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Add(int gameId, string content)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                var comment = new Comment
                {
                    GameId = gameId,
                    UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                    UserName = User.Identity!.Name!,
                    Content = content,
                    CreatedAt = DateTime.Now
                };

                _context.Comments.Add(comment);
                _context.SaveChanges();
            }

            return RedirectToAction("Details", "Games", new { id = gameId });
        }
    }
}