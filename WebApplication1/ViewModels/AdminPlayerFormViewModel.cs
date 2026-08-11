using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class AdminPlayerFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم اللاعب مطلوب")]
    [StringLength(100)]
    [Display(Name = "اسم اللاعب")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "المركز مطلوب")]
    [StringLength(50)]
    [Display(Name = "المركز")]
    public string Position { get; set; } = string.Empty;

    [Display(Name = "رقم القميص")]
    public int? Number { get; set; }

    [StringLength(50)]
    [Display(Name = "الجنسية")]
    public string? Nationality { get; set; }

    [Display(Name = "الصورة")]
    public IFormFile? PhotoFile { get; set; }

    [Display(Name = "الصورة الحالية")]
    public string? Photo { get; set; }

    [Required(ErrorMessage = "اختر الفريق")]
    [Display(Name = "الفريق")]
    public int TeamId { get; set; }

    [Display(Name = "الفرق")]
    public SelectList? Teams { get; set; }

    public static AdminPlayerFormViewModel From(Player player, SelectList teams) => new()
    {
        Id = player.Id,
        Name = player.Name,
        Position = player.Position,
        Number = player.Number,
        Nationality = player.Nationality,
        Photo = player.Photo,
        TeamId = player.TeamId,
        Teams = teams
    };
}
