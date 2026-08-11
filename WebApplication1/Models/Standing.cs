using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Standing
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "الموسم")]
    public string Season { get; set; } = string.Empty;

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

    [Display(Name = "الفريق")]
    public int TeamId { get; set; }

    public Team? Team { get; set; }
}
