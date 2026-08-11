using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class AdminArticleFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "العنوان مطلوب")]
    [StringLength(200)]
    [Display(Name = "العنوان")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "الرابط المختصر")]
    public string? Slug { get; set; }

    [Required(ErrorMessage = "الملخص مطلوب")]
    [StringLength(500)]
    [Display(Name = "الملخص")]
    public string Summary { get; set; } = string.Empty;

    [Required(ErrorMessage = "نص الخبر مطلوب")]
    [Display(Name = "نص الخبر")]
    public string Body { get; set; } = string.Empty;

    [Display(Name = "صورة الغلاف")]
    public IFormFile? CoverImageFile { get; set; }

    [Display(Name = "الصورة الحالية")]
    public string? CoverImage { get; set; }

    [Required(ErrorMessage = "اختر القسم")]
    [Display(Name = "القسم")]
    public int CategoryId { get; set; }

    [Display(Name = "خبر مميز")]
    public bool IsFeatured { get; set; }

    [Display(Name = "منشور")]
    public bool IsPublished { get; set; }

    [Display(Name = "تاريخ النشر")]
    public DateTime PublishDate { get; set; } = DateTime.Now;

    [Display(Name = "الأقسام")]
    public SelectList? Categories { get; set; }

    public static AdminArticleFormViewModel From(Article article, SelectList categories) => new()
    {
        Id = article.Id,
        Title = article.Title,
        Slug = article.Slug,
        Summary = article.Summary,
        Body = article.Body,
        CoverImage = article.CoverImage,
        CategoryId = article.CategoryId,
        IsFeatured = article.IsFeatured,
        IsPublished = article.IsPublished,
        PublishDate = article.PublishDate.ToLocalTime(),
        Categories = categories
    };
}
