using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CommentsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(bool pending = false)
    {
        var query = db.Comments
            .Include(c => c.Article)
            .Include(c => c.User)
            .AsQueryable();

        if (pending)
        {
            query = query.Where(c => !c.IsApproved);
        }

        query = query.OrderByDescending(c => c.CreatedAt);

        var comments = await query.ToListAsync();
        ViewData["PendingFilter"] = pending;
        return View(comments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var comment = await db.Comments.FindAsync(id);
        if (comment is not null)
        {
            comment.IsApproved = true;
            await db.SaveChangesAsync();
        }

        TempData["Success"] = "تم اعتماد التعليق.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var comment = await db.Comments.FindAsync(id);
        if (comment is not null)
        {
            db.Comments.Remove(comment);
            await db.SaveChangesAsync();
        }

        TempData["Success"] = "تم حذف التعليق.";
        return RedirectToAction(nameof(Index));
    }
}
