using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers;

public class StandingsController(ApplicationDbContext db) : Controller
{
    private const string CurrentSeason = "2025/2026";

    public async Task<IActionResult> Index()
    {
        var standings = await db.Standings
            .Include(s => s.Team)
            .Where(s => s.Season == CurrentSeason)
            .OrderByDescending(s => s.Points)
            .ThenByDescending(s => s.GoalsFor - s.GoalsAgainst)
            .ThenByDescending(s => s.GoalsFor)
            .ToListAsync();

        return View(standings);
    }
}
