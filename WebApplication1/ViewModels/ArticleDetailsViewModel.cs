using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class ArticleDetailsViewModel
{
    public Article Article { get; set; } = null!;
    public List<Article> RelatedArticles { get; set; } = new();
}
