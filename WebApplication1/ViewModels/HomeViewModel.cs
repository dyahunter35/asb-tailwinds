using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class HomeViewModel
{
    public Article? FeaturedArticle { get; set; }
    public List<Article> LatestArticles { get; set; } = new();
    public List<Article> BreakingArticles { get; set; } = new();
    public List<Article> MostReadArticles { get; set; } = new();
    public Match? NextMatch { get; set; }
    public List<Standing> TopStandings { get; set; } = new();
}
