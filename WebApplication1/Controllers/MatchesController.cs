using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers;

public class MatchesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;

        var upcoming = await db.Matches
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .Where(m => m.Status != MatchStatus.Finished && m.MatchDate >= now)
            .OrderBy(m => m.MatchDate)
            .Take(10)
            .ToListAsync();

        var recent = await db.Matches
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .Where(m => m.Status == MatchStatus.Finished)
            .OrderByDescending(m => m.MatchDate)
            .Take(10)
            .ToListAsync();

        return View(new MatchesViewModel
        {
            UpcomingMatches = upcoming,
            RecentResults = recent
        });
    }
}
