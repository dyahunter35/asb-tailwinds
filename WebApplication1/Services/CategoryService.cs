using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services;

public interface ICategoryService
{
    Task<List<Category>> GetOrderedAsync();
}

public class CategoryService(ApplicationDbContext db) : ICategoryService
{
    public Task<List<Category>> GetOrderedAsync() =>
        db.Categories.OrderBy(c => c.SortOrder).ToListAsync();
}
