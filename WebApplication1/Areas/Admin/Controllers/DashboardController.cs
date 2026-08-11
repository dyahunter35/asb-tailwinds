using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Editor")]
public class DashboardController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;

        var vm = new AdminDashboardViewModel
        {
            ArticleCount = await db.Articles.CountAsync(),
            CategoryCount = await db.Categories.CountAsync(),
            TeamCount = await db.Teams.CountAsync(),
            MatchCount = await db.Matches.CountAsync(),
            PlayerCount = await db.Players.CountAsync(),
            PendingComments = await db.Comments.CountAsync(c => !c.IsApproved),
            RecentArticles = await db.Articles
                .Include(a => a.Category)
                .OrderByDescending(a => a.CreatedAt)
                .Take(8)
                .ToListAsync(),
            NextMatch = await db.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Where(m => m.Status != MatchStatus.Finished && m.MatchDate >= now)
                .OrderBy(m => m.MatchDate)
                .FirstOrDefaultAsync()
        };

        return View(vm);
    }
}
