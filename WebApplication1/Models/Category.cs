using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم القسم مطلوب")]
    [StringLength(100, ErrorMessage = "اسم القسم يجب ألا يتجاوز 100 حرف")]
    [Display(Name = "اسم القسم")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "الرابط المختصر مطلوب")]
    [StringLength(100, ErrorMessage = "الرابط المختصر يجب ألا يتجاوز 100 حرف")]
    [Display(Name = "الرابط المختصر")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "الترتيب")]
    public int SortOrder { get; set; }

    [Display(Name = "الأخبار")]
    public ICollection<Article> Articles { get; set; } = new List<Article>();
}
