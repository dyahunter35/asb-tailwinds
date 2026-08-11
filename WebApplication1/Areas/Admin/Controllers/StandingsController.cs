using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class StandingsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? season = null)
    {
        season ??= "2025/2026";
        var standings = await db.Standings
            .Include(s => s.Team)
            .Where(s => s.Season == season)
            .OrderByDescending(s => s.Points)
            .ToListAsync();

        ViewData["Seasons"] = new SelectList(
            await db.Standings.Select(s => s.Season).Distinct().ToListAsync(), season);
        return View(standings);
    }

    public async Task<IActionResult> Create()
    {
        return View(new AdminStandingFormViewModel { Teams = await Teams() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminStandingFormViewModel vm)
    {
        vm.Teams = await Teams(vm.TeamId);
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        if (await db.Standings.AnyAsync(s => s.TeamId == vm.TeamId && s.Season == vm.Season))
        {
            ModelState.AddModelError(string.Empty, "يوجد ترتيب لهذا الفريق في نفس الموسم");
            return View(vm);
        }

        db.Standings.Add(new Standing
        {
            Season = vm.Season,
            Played = vm.Played,
            Won = vm.Won,
            Drawn = vm.Drawn,
            Lost = vm.Lost,
            GoalsFor = vm.GoalsFor,
            GoalsAgainst = vm.GoalsAgainst,
            Points = vm.Points,
            TeamId = vm.TeamId
        });
        await db.SaveChangesAsync();
        TempData["Success"] = "تمت إضافة الترتيب.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var standing = await db.Standings.FindAsync(id);
        if (standing is null)
        {
            return NotFound();
        }

        return View(AdminStandingFormViewModel.From(standing, await Teams(standing.TeamId)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminStandingFormViewModel vm)
    {
        vm.Teams = await Teams(vm.TeamId);
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var standing = await db.Standings.FindAsync(id);
        if (standing is null)
        {
            return NotFound();
        }

        if (await db.Standings.AnyAsync(s => s.TeamId == vm.TeamId && s.Season == vm.Season && s.Id != id))
        {
            ModelState.AddModelError(string.Empty, "يوجد ترتيب لهذا الفريق في نفس الموسم");
            return View(vm);
        }

        standing.Season = vm.Season;
        standing.Played = vm.Played;
        standing.Won = vm.Won;
        standing.Drawn = vm.Drawn;
        standing.Lost = vm.Lost;
        standing.GoalsFor = vm.GoalsFor;
        standing.GoalsAgainst = vm.GoalsAgainst;
        standing.Points = vm.Points;
        standing.TeamId = vm.TeamId;
        await db.SaveChangesAsync();
        TempData["Success"] = "تم تحديث الترتيب.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var standing = await db.Standings.FindAsync(id);
        if (standing is not null)
        {
            db.Standings.Remove(standing);
            await db.SaveChangesAsync();
        }

        TempData["Success"] = "تم حذف الترتيب.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<SelectList> Teams(int selected = 0) =>
        new(await db.Teams.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", selected == 0 ? null : selected);
}
