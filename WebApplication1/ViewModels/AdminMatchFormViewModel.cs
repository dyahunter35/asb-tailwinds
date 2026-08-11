using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class AdminMatchFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "البطولة مطلوبة")]
    [StringLength(100)]
    [Display(Name = "البطولة")]
    public string Competition { get; set; } = string.Empty;

    [Required(ErrorMessage = "تاريخ المباراة مطلوب")]
    [Display(Name = "تاريخ المباراة")]
    public DateTime MatchDate { get; set; } = DateTime.Now;

    [Display(Name = "الحالة")]
    public MatchStatus Status { get; set; }

    [Display(Name = "أهداف الفريق الأول")]
    public int? HomeGoals { get; set; }

    [Display(Name = "أهداف الفريق الثاني")]
    public int? AwayGoals { get; set; }

    [Required(ErrorMessage = "اختر الفريق الأول")]
    [Display(Name = "الفريق الأول")]
    public int HomeTeamId { get; set; }

    [Required(ErrorMessage = "اختر الفريق الثاني")]
    [Display(Name = "الفريق الثاني")]
    public int AwayTeamId { get; set; }

    [Display(Name = "الفرق")]
    public SelectList? Teams { get; set; }

    public static AdminMatchFormViewModel From(Match match, SelectList teams) => new()
    {
        Id = match.Id,
        Competition = match.Competition,
        MatchDate = match.MatchDate.ToLocalTime(),
        Status = match.Status,
        HomeGoals = match.HomeGoals,
        AwayGoals = match.AwayGoals,
        HomeTeamId = match.HomeTeamId,
        AwayTeamId = match.AwayTeamId,
        Teams = teams
    };
}
