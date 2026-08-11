using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.ViewModels;

namespace WebApplication1.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PlayersController(ApplicationDbContext db, IFileService fileService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var players = await db.Players
            .Include(p => p.Team)
            .OrderBy(p => p.Team!.Name)
            .ThenBy(p => p.Position)
            .ToListAsync();

        return View(players);
    }

    public async Task<IActionResult> Create()
    {
        return View(new AdminPlayerFormViewModel { Teams = await Teams() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminPlayerFormViewModel vm)
    {
        vm.Teams = await Teams(vm.TeamId);
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var player = new Player
        {
            Name = vm.Name,
            Position = vm.Position,
            Number = vm.Number,
            Nationality = vm.Nationality,
            TeamId = vm.TeamId
        };

        player.Photo = await fileService.SaveAsync(vm.PhotoFile, "uploads/players");
        db.Players.Add(player);
        await db.SaveChangesAsync();
        TempData["Success"] = "تمت إضافة اللاعب.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var player = await db.Players.FindAsync(id);
        if (player is null)
        {
            return NotFound();
        }

        return View(AdminPlayerFormViewModel.From(player, await Teams(player.TeamId)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminPlayerFormViewModel vm)
    {
        vm.Teams = await Teams(vm.TeamId);
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var player = await db.Players.FindAsync(id);
        if (player is null)
        {
            return NotFound();
        }

        player.Name = vm.Name;
        player.Position = vm.Position;
        player.Number = vm.Number;
        player.Nationality = vm.Nationality;
        player.TeamId = vm.TeamId;

        var uploaded = await fileService.SaveAsync(vm.PhotoFile, "uploads/players");
        if (uploaded is not null)
        {
            fileService.Delete(player.Photo);
            player.Photo = uploaded;
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "تم تحديث اللاعب.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var player = await db.Players.FindAsync(id);
        if (player is null)
        {
            return NotFound();
        }

        fileService.Delete(player.Photo);
        db.Players.Remove(player);
        await db.SaveChangesAsync();
        TempData["Success"] = "تم حذف اللاعب.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<SelectList> Teams(int selected = 0) =>
        new(await db.Teams.OrderBy(t => t.Name).ToListAsync(), "Id", "Name", selected == 0 ? null : selected);
}
