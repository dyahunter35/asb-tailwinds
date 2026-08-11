using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.ViewModels;

namespace WebApplication1.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class TeamsController(ApplicationDbContext db, SlugService slugService, IFileService fileService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var teams = await db.Teams.OrderBy(t => t.Name).ToListAsync();
        return View(teams);
    }

    public IActionResult Create()
    {
        return View(new AdminTeamFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminTeamFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var team = new Team
        {
            Name = vm.Name,
            ShortName = vm.ShortName,
            Slug = await UniqueSlug(vm.Slug, vm.Name, 0),
            HomeStadium = vm.HomeStadium,
            IsAlMerrikh = vm.IsAlMerrikh
        };

        team.Logo = await fileService.SaveAsync(vm.LogoFile, "uploads/teams");
        db.Teams.Add(team);
        await db.SaveChangesAsync();
        TempData["Success"] = "تمت إضافة الفريق.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var team = await db.Teams.FindAsync(id);
        if (team is null)
        {
            return NotFound();
        }

        return View(AdminTeamFormViewModel.From(team));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminTeamFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var team = await db.Teams.FindAsync(id);
        if (team is null)
        {
            return NotFound();
        }

        team.Name = vm.Name;
        team.ShortName = vm.ShortName;
        team.Slug = await UniqueSlug(vm.Slug, vm.Name, id);
        team.HomeStadium = vm.HomeStadium;
        team.IsAlMerrikh = vm.IsAlMerrikh;

        var uploaded = await fileService.SaveAsync(vm.LogoFile, "uploads/teams");
        if (uploaded is not null)
        {
            fileService.Delete(team.Logo);
            team.Logo = uploaded;
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "تم تحديث الفريق.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var team = await db.Teams.FindAsync(id);
        if (team is null)
        {
            return NotFound();
        }

        fileService.Delete(team.Logo);
        db.Teams.Remove(team);
        await db.SaveChangesAsync();
        TempData["Success"] = "تم حذف الفريق.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> UniqueSlug(string? slug, string name, int id)
    {
        var baseSlug = slugService.Generate(string.IsNullOrWhiteSpace(slug) ? name : slug);
        var candidate = baseSlug;
        var i = 2;
        while (await db.Teams.AnyAsync(t => t.Slug == candidate && t.Id != id))
        {
            candidate = $"{baseSlug}-{i++}";
        }

        return candidate;
    }
}
