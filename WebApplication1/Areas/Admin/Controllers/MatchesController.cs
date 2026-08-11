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
public class MatchesController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var matches = await db.Matches
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .OrderByDescending(m => m.MatchDate)
            .ToListAsync();

        return View(matches);
    }

    public async Task<IActionResult> Create()
    {
        return View(new AdminMatchFormViewModel { Teams = await Teams() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminMatchFormViewModel vm)
    {
        vm.Teams = await Teams(vm.HomeTeamId);
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        if (vm.HomeTeamId == vm.AwayTeamId)
        {
            ModelState.AddModelError(nameof(AdminMatchFormViewModel.AwayTeamId), "الفريقان لا يمكن أن يكونا متطابقين");
            return View(vm);
        }

        db.Matches.Add(new Match
        {
            Competition = vm.Competition,
            MatchDate = vm.MatchDate.ToUniversalTime(),
            Status = vm.Status,
            HomeGoals = vm.HomeGoals,
            AwayGoals = vm.AwayGoals,
            HomeTeamId = vm.HomeTeamId,
            AwayTeamId = vm.AwayTeamId
        });
        await db.SaveChangesAsync();
        TempData["Success"] = "تمت إضافة المباراة.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var match = await db.Matches.FindAsync(id);
        if (match is null)
        {
            return NotFound();
        }

        return View(AdminMatchFormViewModel.From(match, await Teams(match.AwayTeamId)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminMatchFormViewModel vm)
    {
        vm.Teams = await Teams(vm.HomeTeamId);
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var match = await db.Matches.FindAsync(id);
        if (match is null)
        {
            return NotFound();
        }

        match.Competition = vm.Competition;
        match.MatchDate = vm.MatchDate.ToUniversalTime();
        match.Status = vm.Status;
        match.HomeGoals = vm.HomeGoals;
        match.AwayGoals = vm.AwayGoals;
        match.HomeTeamId = vm.HomeTeamId;
        match.AwayTeamId = vm.AwayTeamId;
        await db.SaveChangesAsync();
        TempData["Success"] = "تم تحديث المباراة.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var match = await db.Matches.FindAsync(id);
        if (match is not null)
        {
            db.Matches.Remove(match);
            await db.SaveChangesAsync();
        }

        TempData["Success"] = "تم حذف المباراة.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<SelectList> Teams(int selected = 0) =>
        new(await db.Teams.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", selected == 0 ? null : selected);
}
