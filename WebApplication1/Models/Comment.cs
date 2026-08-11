using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Models;

public class Comment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نص التعليق مطلوب")]
    [StringLength(1000, ErrorMessage = "التعليق يجب ألا يتجاوز 1000 حرف")]
    [Display(Name = "التعليق")]
    public string Body { get; set; } = string.Empty;

    [Display(Name = "تاريخ الإضافة")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "معتمد")]
    public bool IsApproved { get; set; }

    [Display(Name = "الخبر")]
    public int ArticleId { get; set; }

    [Display(Name = "الخبر")]
    public Article? Article { get; set; }

    [Display(Name = "المستخدم")]
    public string UserId { get; set; } = string.Empty;

    public IdentityUser? User { get; set; }
}
