using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public enum MatchStatus
{
    [Display(Name = "قادمة")]
    Scheduled = 0,
    [Display(Name = "مباشر")]
    Live = 1,
    [Display(Name = "انتهت")]
    Finished = 2
}

public class Match
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "البطولة")]
    public string Competition { get; set; } = string.Empty;

    [Display(Name = "تاريخ المباراة")]
    public DateTime MatchDate { get; set; }

    [Display(Name = "الحالة")]
    public MatchStatus Status { get; set; }

    [Display(Name = "أهداف الفريق الأول")]
    public int? HomeGoals { get; set; }

    [Display(Name = "أهداف الفريق الثاني")]
    public int? AwayGoals { get; set; }

    [Display(Name = "الفريق الأول")]
    public int HomeTeamId { get; set; }

    public Team? HomeTeam { get; set; }

    [Display(Name = "الفريق الثاني")]
    public int AwayTeamId { get; set; }

    public Team? AwayTeam { get; set; }
}
