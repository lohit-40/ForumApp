using Microsoft.AspNetCore.Mvc;
using ForumApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ForumApp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ForumContext _context;

        public ProfileController(ForumContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            var user = await _context.Users
                .Include(u => u.Topics)
                .Include(u => u.Replies)
                    .ThenInclude(r => r.Topic)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Email cannot be empty.";
                return RedirectToAction("Index");
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId)) return Unauthorized();

            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.Email = email;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
