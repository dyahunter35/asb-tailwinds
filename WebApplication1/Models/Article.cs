using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Models;

public class Article
{
    public int Id { get; set; }

    [Required(ErrorMessage = "عنوان الخبر مطلوب")]
    [StringLength(200, ErrorMessage = "العنوان يجب ألا يتجاوز 200 حرف")]
    [Display(Name = "العنوان")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "الرابط المختصر مطلوب")]
    [StringLength(200, ErrorMessage = "الرابط المختصر يجب ألا يتجاوز 200 حرف")]
    [Display(Name = "الرابط المختصر")]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "الملخص مطلوب")]
    [StringLength(500, ErrorMessage = "الملخص يجب ألا يتجاوز 500 حرف")]
    [Display(Name = "الملخص")]
    public string Summary { get; set; } = string.Empty;

    [Required(ErrorMessage = "نص الخبر مطلوب")]
    [Display(Name = "نص الخبر")]
    public string Body { get; set; } = string.Empty;

    [Display(Name = "صورة الغلاف")]
    public string? CoverImage { get; set; }

    [Display(Name = "خبر مميز")]
    public bool IsFeatured { get; set; }

    [Display(Name = "منشور")]
    public bool IsPublished { get; set; }

    [Display(Name = "تاريخ النشر")]
    public DateTime PublishDate { get; set; } = DateTime.UtcNow;

    [Display(Name = "تاريخ الإنشاء")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "عدد المشاهدات")]
    public int ViewCount { get; set; }

    [Display(Name = "القسم")]
    public int CategoryId { get; set; }

    [Display(Name = "القسم")]
    public Category? Category { get; set; }

    [Display(Name = "الكاتب")]
    public string? AuthorId { get; set; }

    public IdentityUser? Author { get; set; }

    [Display(Name = "التعليقات")]
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
