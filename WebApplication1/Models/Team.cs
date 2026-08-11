using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Team
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "اسم الفريق")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "الاسم المختصر")]
    public string ShortName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "الشعار")]
    public string? Logo { get; set; }

    [Display(Name = "الملعب")]
    [StringLength(100)]
    public string? HomeStadium { get; set; }

    [Display(Name = "فريق المريخ")]
    public bool IsAlMerrikh { get; set; }

    [Display(Name = "المباريات (على أرضه)")]
    public ICollection<Match> HomeMatches { get; set; } = new List<Match>();

    [Display(Name = "المباريات (خارج أرضه)")]
    public ICollection<Match> AwayMatches { get; set; } = new List<Match>();

    [Display(Name = "اللاعبون")]
    public ICollection<Player> Players { get; set; } = new List<Player>();

    [Display(Name = "الترتيب")]
    public ICollection<Standing> Standings { get; set; } = new List<Standing>();
}
