using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers;

public class NewsController(ApplicationDbContext db, UserManager<IdentityUser> userManager) : Controller
{
    private const int PageSize = 9;

    private IQueryable<Article> Published() =>
        db.Articles
            .Include(a => a.Category)
            .Where(a => a.IsPublished && a.PublishDate <= DateTime.UtcNow);

    public async Task<IActionResult> Index(int page = 1)
    {
        var query = Published().OrderByDescending(a => a.PublishDate);

        var vm = new NewsListViewModel
        {
            Title = "أحدث الأخبار",
            Items = await ToPaged(query, page)
        };

        return View(vm);
    }

    public async Task<IActionResult> ByCategory(string slug, int page = 1)
    {
        var category = await db.Categories.FirstOrDefaultAsync(c => c.Slug == slug);
        if (category == null)
        {
            return NotFound();
        }

        var query = Published()
            .Where(a => a.CategoryId == category.Id)
            .OrderByDescending(a => a.PublishDate);

        var vm = new NewsListViewModel
        {
            Title = category.Name,
            Subtitle = "أخبار قسم " + category.Name,
            Category = category,
            Items = await ToPaged(query, page)
        };

        return View("ByCategory", vm);
    }

    public async Task<IActionResult> Search(string q, int page = 1)
    {
        q = q?.Trim() ?? "";
        var query = Published();

        if (!string.IsNullOrEmpty(q))
        {
            query = query.Where(a =>
                a.Title.Contains(q) || a.Summary.Contains(q) || a.Body.Contains(q));
        }

        query = query.OrderByDescending(a => a.PublishDate);

        var vm = new NewsListViewModel
        {
            Title = "نتائج البحث",
            Query = q,
            Items = await ToPaged(query, page)
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(string slug)
    {
        var article = await Published()
            .Include(a => a.Author)
            .Include(a => a.Comments.Where(c => c.IsApproved))
            .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(a => a.Slug == slug);

        if (article == null)
        {
            return NotFound();
        }

        article.ViewCount++;
        await db.SaveChangesAsync();

        var related = await Published()
            .Where(a => a.CategoryId == article.CategoryId && a.Id != article.Id)
            .OrderByDescending(a => a.PublishDate)
            .Take(4)
            .ToListAsync();

        return View(new ArticleDetailsViewModel
        {
            Article = article,
            RelatedArticles = related
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Comment(int articleId, string body)
    {
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return Challenge();
        }

        var article = await db.Articles.FirstOrDefaultAsync(a => a.Id == articleId && a.IsPublished);
        if (article == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            TempData["CommentError"] = "التعليق لا يمكن أن يكون فارغاً";
        }
        else
        {
            db.Comments.Add(new Comment
            {
                ArticleId = article.Id,
                UserId = userManager.GetUserId(User)!,
                Body = body.Trim(),
                IsApproved = false
            });
            await db.SaveChangesAsync();
            TempData["CommentSuccess"] = "تم إرسال التعليق وسيظهر بعد موافقة الإدارة.";
        }

        return RedirectToAction(nameof(Details), new { slug = article.Slug });
    }

    private async Task<PagedResult<Article>> ToPaged(IQueryable<Article> query, int page)
    {
        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        return new PagedResult<Article>
        {
            Items = items,
            Page = Math.Max(1, page),
            PageSize = PageSize,
            TotalCount = total
        };
    }
}
