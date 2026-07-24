using System.ComponentModel.DataAnnotations;

namespace SimpleBlog.Models;

public sealed class PostInput
{
    [Required(ErrorMessage = "عنوان الزامی است.")]
    [StringLength(160, MinimumLength = 3, ErrorMessage = "عنوان باید بین ۳ تا ۱۶۰ کاراکتر باشد.")]
    [Display(Name = "عنوان")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "اسلاگ الزامی است.")]
    [StringLength(180, MinimumLength = 3, ErrorMessage = "اسلاگ باید بین ۳ تا ۱۸۰ کاراکتر باشد.")]
    [Display(Name = "اسلاگ")]
    public string Slug { get; set; } = string.Empty;

    [StringLength(320, ErrorMessage = "خلاصه حداکثر ۳۲۰ کاراکتر است.")]
    [Display(Name = "خلاصه")]
    public string? Summary { get; set; }

    [Required(ErrorMessage = "متن نوشته الزامی است.")]
    [StringLength(20_000, MinimumLength = 1, ErrorMessage = "متن حداکثر ۲۰۰۰۰ کاراکتر است.")]
    [Display(Name = "متن")]
    public string Content { get; set; } = string.Empty;

    [Display(Name = "منتشر شود")]
    public bool IsPublished { get; set; }

    [Display(Name = "زمان انتشار (UTC)")]
    public DateTimeOffset? PublishedAtUtc { get; set; }
}
