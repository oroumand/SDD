using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SimpleBlog.Data;
using SimpleBlog.Models;
using SimpleBlog.Services;

namespace SimpleBlog.Pages.Admin;

public sealed class CreateModel(IPostRepository posts, IClock clock) : PageModel
{
    [BindProperty]
    public PostInput Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Input.Slug = SlugPolicy.Normalize(Input.Slug);
        ValidateSlug();
        if (await posts.SlugExistsAsync(Input.Slug, cancellationToken: HttpContext.RequestAborted))
        {
            ModelState.AddModelError("Input.Slug", "این اسلاگ قبلاً استفاده شده است.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var now = clock.UtcNow;
        var post = new Post
        {
            Title = Input.Title.Trim(),
            Slug = Input.Slug,
            Summary = Input.Summary?.Trim(),
            Content = Input.Content.Trim(),
            IsPublished = Input.IsPublished,
            PublishedAtUtc = Input.IsPublished ? Input.PublishedAtUtc ?? now : null,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        try
        {
            await posts.CreateAsync(post, HttpContext.RequestAborted);
        }
        catch (DuplicateSlugException)
        {
            ModelState.AddModelError("Input.Slug", "این اسلاگ قبلاً استفاده شده است.");
            return Page();
        }

        return RedirectToPage("/Admin/Index");
    }

    private void ValidateSlug()
    {
        if (!SlugPolicy.IsValid(Input.Slug))
        {
            ModelState.AddModelError(
                "Input.Slug",
                "اسلاگ باید ۳ تا ۱۸۰ کاراکتر و شامل حروف لاتین، عدد و خط‌تیره باشد.");
        }
    }
}
