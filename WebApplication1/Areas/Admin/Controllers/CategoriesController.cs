using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController(ApplicationDbContext db, SlugService slugService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var categories = await db.Categories
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        return View(categories);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        category.Slug = slugService.Generate(category.Name);
        if (await db.Categories.AnyAsync(c => c.Slug == category.Slug))
        {
            ModelState.AddModelError(nameof(Category.Slug), "يوجد قسم بنفس الاسم");
        }

        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Index));
        }

        db.Categories.Add(category);
        await db.SaveChangesAsync();
        TempData["Success"] = "تمت إضافة القسم.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        var existing = await db.Categories.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        var slug = slugService.Generate(category.Name);
        if (await db.Categories.AnyAsync(c => c.Slug == slug && c.Id != id))
        {
            ModelState.AddModelError(nameof(Category.Slug), "يوجد قسم بنفس الاسم");
        }

        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Index));
        }

        existing.Name = category.Name;
        existing.Slug = slug;
        existing.SortOrder = category.SortOrder;
        await db.SaveChangesAsync();
        TempData["Success"] = "تم تحديث القسم.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        TempData["Success"] = "تم حذف القسم.";
        return RedirectToAction(nameof(Index));
    }
}
