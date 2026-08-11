using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class AdminDashboardViewModel
{
    public int ArticleCount { get; set; }
    public int CategoryCount { get; set; }
    public int TeamCount { get; set; }
    public int MatchCount { get; set; }
    public int PlayerCount { get; set; }
    public int PendingComments { get; set; }
    public List<Article> RecentArticles { get; set; } = new();
    public Match? NextMatch { get; set; }
}
