using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class MatchesViewModel
{
    public List<Match> UpcomingMatches { get; set; } = new();
    public List<Match> RecentResults { get; set; } = new();
}
