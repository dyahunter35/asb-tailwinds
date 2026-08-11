using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers;

public class PlayersController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var players = await db.Players
            .Include(p => p.Team)
            .Where(p => p.Team!.IsAlMerrikh)
            .OrderBy(p => p.Number)
            .ToListAsync();

        return View(players);
    }
}
