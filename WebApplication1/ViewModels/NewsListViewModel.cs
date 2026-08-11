using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class NewsListViewModel
{
    public PagedResult<Article> Items { get; set; } = new();
    public string Title { get; set; } = "الأخبار";
    public string? Subtitle { get; set; }
    public string? Query { get; set; }
    public Category? Category { get; set; }
}
