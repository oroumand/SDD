using System.ComponentModel.DataAnnotations;

namespace SimpleBlog.Models;

public sealed class Post
{
    public int Id { get; set; }

    [Required, StringLength(160, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(180, MinimumLength = 3)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(320)]
    public string? Summary { get; set; }

    [Required, StringLength(20_000, MinimumLength = 1)]
    public string Content { get; set; } = string.Empty;

    public bool IsPublished { get; set; }

    public DateTimeOffset? PublishedAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
