using System.ComponentModel.DataAnnotations;
using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class AdminTeamFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم الفريق مطلوب")]
    [StringLength(100)]
    [Display(Name = "اسم الفريق")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "الاسم المختصر مطلوب")]
    [StringLength(50)]
    [Display(Name = "الاسم المختصر")]
    public string ShortName { get; set; } = string.Empty;

    [Display(Name = "الرابط المختصر")]
    public string? Slug { get; set; }

    [StringLength(100)]
    [Display(Name = "الملعب")]
    public string? HomeStadium { get; set; }

    [Display(Name = "الشعار")]
    public IFormFile? LogoFile { get; set; }

    [Display(Name = "الشعار الحالي")]
    public string? Logo { get; set; }

    [Display(Name = "فريق المريخ")]
    public bool IsAlMerrikh { get; set; }

    public static AdminTeamFormViewModel From(Team team) => new()
    {
        Id = team.Id,
        Name = team.Name,
        ShortName = team.ShortName,
        Slug = team.Slug,
        HomeStadium = team.HomeStadium,
        Logo = team.Logo,
        IsAlMerrikh = team.IsAlMerrikh
    };
}
