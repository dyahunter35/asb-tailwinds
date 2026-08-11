using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    private const int LatestCount = 8;

    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;

        var published = db.Articles
            .Include(a => a.Category)
            .Where(a => a.IsPublished && a.PublishDate <= now);

        var vm = new HomeViewModel
        {
            FeaturedArticle = await published
                .Where(a => a.IsFeatured)
                .OrderByDescending(a => a.PublishDate)
                .FirstOrDefaultAsync(),

            LatestArticles = await published
                .OrderByDescending(a => a.PublishDate)
                .Take(LatestCount)
                .ToListAsync(),

            BreakingArticles = await published
                .Where(a => a.Category!.Slug == "breaking")
                .OrderByDescending(a => a.PublishDate)
                .Take(5)
                .ToListAsync(),

            MostReadArticles = await published
                .OrderByDescending(a => a.ViewCount)
                .Take(5)
                .ToListAsync()
        };

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
