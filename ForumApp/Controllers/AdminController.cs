using Microsoft.AspNetCore.Mvc;
using ForumApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ForumApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ForumContext _context;

        public AdminController(ForumContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var currentUserIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(currentUserIdStr, out int currentUserId);

            var users = await _context.Users
                .Include(u => u.Topics)
                .Include(u => u.Replies)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            var topics = await _context.Topics
                .Include(t => t.User)
                .Include(t => t.Replies)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            ViewBag.CurrentUserId = currentUserId;
            ViewBag.Topics = topics;
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.Topics)
                .Include(u => u.Replies)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user != null)
            {
                // Due to Restrict behavior, explicitly delete dependencies first if needed
                _context.Replies.RemoveRange(user.Replies);
                _context.Topics.RemoveRange(user.Topics);
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTopic(int id)
        {
            var topic = await _context.Topics.FindAsync(id);
            if (topic != null)
            {
                _context.Topics.Remove(topic);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReply(int id)
        {
            var reply = await _context.Replies.FindAsync(id);
            if (reply != null)
            {
                _context.Replies.Remove(reply);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
