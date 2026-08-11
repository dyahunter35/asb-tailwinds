using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class AdminStandingFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "الموسم")]
    public string Season { get; set; } = "2025/2026";

    [Display(Name = "المباريات")]
    public int Played { get; set; }

    [Display(Name = "فاز")]
    public int Won { get; set; }

    [Display(Name = "تعادل")]
    public int Drawn { get; set; }

    [Display(Name = "خسر")]
    public int Lost { get; set; }

    [Display(Name = "أهداف له")]
    public int GoalsFor { get; set; }

    [Display(Name = "أهداف عليه")]
    public int GoalsAgainst { get; set; }

    [Display(Name = "النقاط")]
    public int Points { get; set; }

    [Required(ErrorMessage = "اختر الفريق")]
    [Display(Name = "الفريق")]
    public int TeamId { get; set; }

    [Display(Name = "الفرق")]
    public SelectList? Teams { get; set; }

    public static AdminStandingFormViewModel From(Standing standing, SelectList teams) => new()
    {
        Id = standing.Id,
        Season = standing.Season,
        Played = standing.Played,
        Won = standing.Won,
        Drawn = standing.Drawn,
        Lost = standing.Lost,
        GoalsFor = standing.GoalsFor,
        GoalsAgainst = standing.GoalsAgainst,
        Points = standing.Points,
        TeamId = standing.TeamId,
        Teams = teams
    };
}
