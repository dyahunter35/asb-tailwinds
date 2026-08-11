using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Player
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "اسم اللاعب")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "المركز")]
    public string Position { get; set; } = string.Empty;

    [Display(Name = "رقم القميص")]
    public int? Number { get; set; }

    [Display(Name = "الجنسية")]
    [StringLength(50)]
    public string? Nationality { get; set; }

    [Display(Name = "الصورة")]
    public string? Photo { get; set; }

    [Display(Name = "الفريق")]
    public int TeamId { get; set; }

    public Team? Team { get; set; }
}
