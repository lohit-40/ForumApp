using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ForumApp.Models;
using ForumApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ForumApp.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ForumContext _context;

    public HomeController(ForumContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var topics = await _context.Topics
            .Include(t => t.User)
            .Include(t => t.Replies)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return View(topics);
    }
}
