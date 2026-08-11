using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.ViewModels;

namespace WebApplication1.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Editor")]
public class ArticlesController(
    ApplicationDbContext db,
    SlugService slugService,
    IFileService fileService,
    UserManager<IdentityUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var articles = await db.Articles
            .Include(a => a.Category)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return View(articles);
    }

    public async Task<IActionResult> Create()
    {
        return View(new AdminArticleFormViewModel { Categories = await Categories() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminArticleFormViewModel vm)
    {
        vm.Categories = await Categories(vm.CategoryId);
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var article = new Article
        {
            Title = vm.Title,
            Slug = await UniqueSlug(vm.Slug, vm.Title, 0),
            Summary = vm.Summary,
            Body = vm.Body,
            CategoryId = vm.CategoryId,
            IsFeatured = vm.IsFeatured,
            IsPublished = vm.IsPublished,
            PublishDate = vm.PublishDate.ToUniversalTime(),
            AuthorId = userManager.GetUserId(User)
        };

        article.CoverImage = await fileService.SaveAsync(vm.CoverImageFile, "uploads/articles");

        db.Articles.Add(article);
        await db.SaveChangesAsync();
        TempData["Success"] = "تم نشر الخبر بنجاح.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var article = await db.Articles.FindAsync(id);
        if (article is null)
        {
            return NotFound();
        }

        return View(AdminArticleFormViewModel.From(article, await Categories(article.CategoryId)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminArticleFormViewModel vm)
    {
        vm.Categories = await Categories(vm.CategoryId);
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var article = await db.Articles.FindAsync(id);
        if (article is null)
        {
            return NotFound();
        }

        article.Title = vm.Title;
        article.Slug = await UniqueSlug(vm.Slug, vm.Title, id);
        article.Summary = vm.Summary;
        article.Body = vm.Body;
        article.CategoryId = vm.CategoryId;
        article.IsFeatured = vm.IsFeatured;
        article.IsPublished = vm.IsPublished;
        article.PublishDate = vm.PublishDate.ToUniversalTime();

        var uploaded = await fileService.SaveAsync(vm.CoverImageFile, "uploads/articles");
        if (uploaded is not null)
        {
            fileService.Delete(article.CoverImage);
            article.CoverImage = uploaded;
        }

        await db.SaveChangesAsync();
        TempData["Success"] = "تم تحديث الخبر بنجاح.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var article = await db.Articles.FindAsync(id);
        if (article is null)
        {
            return NotFound();
        }

        fileService.Delete(article.CoverImage);
        db.Articles.Remove(article);
        await db.SaveChangesAsync();
        TempData["Success"] = "تم حذف الخبر.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePublished(int id)
    {
        var article = await db.Articles.FindAsync(id);
        if (article is not null)
        {
            article.IsPublished = !article.IsPublished;
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFeatured(int id)
    {
        var article = await db.Articles.FindAsync(id);
        if (article is not null)
        {
            article.IsFeatured = !article.IsFeatured;
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<SelectList> Categories(int selected = 0) =>
        new(await db.Categories.OrderBy(c => c.SortOrder).ToListAsync(), "Id", "Name", selected == 0 ? null : selected);

    private async Task<string> UniqueSlug(string? slug, string title, int id)
    {
        var baseSlug = slugService.Generate(string.IsNullOrWhiteSpace(slug) ? title : slug);
        var candidate = baseSlug;
        var i = 2;
        while (await db.Articles.AnyAsync(a => a.Slug == candidate && a.Id != id))
        {
            candidate = $"{baseSlug}-{i++}";
        }

        return candidate;
    }
}
