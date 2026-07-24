using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SimpleBlog.Data;
using SimpleBlog.Models;
using SimpleBlog.Services;

namespace SimpleBlog.Pages.Admin;

public sealed class EditModel(IPostRepository posts, IClock clock) : PageModel
{
    [BindProperty]
    public PostInput Input { get; set; } = new();

    public int PostId { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var post = await posts.FindByIdAsync(id, HttpContext.RequestAborted);
        if (post is null)
        {
            return NotFound();
        }

        PostId = post.Id;
        Input = new PostInput
        {
            Title = post.Title,
            Slug = post.Slug,
            Summary = post.Summary,
            Content = post.Content,
            IsPublished = post.IsPublished,
            PublishedAtUtc = post.PublishedAtUtc
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        PostId = id;
        var post = await posts.FindByIdAsync(id, HttpContext.RequestAborted);
        if (post is null)
        {
            return NotFound();
        }

        Input.Slug = SlugPolicy.Normalize(Input.Slug);
        if (!SlugPolicy.IsValid(Input.Slug))
        {
            ModelState.AddModelError(
                "Input.Slug",
                "اسلاگ باید ۳ تا ۱۸۰ کاراکتر و شامل حروف لاتین، عدد و خط‌تیره باشد.");
        }

        if (await posts.SlugExistsAsync(Input.Slug, id, HttpContext.RequestAborted))
        {
            ModelState.AddModelError("Input.Slug", "این اسلاگ قبلاً استفاده شده است.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var now = clock.UtcNow;
        post.Title = Input.Title.Trim();
        post.Slug = Input.Slug;
        post.Summary = Input.Summary?.Trim();
        post.Content = Input.Content.Trim();
        post.IsPublished = Input.IsPublished;
        post.PublishedAtUtc = Input.IsPublished ? Input.PublishedAtUtc ?? now : null;
        post.UpdatedAtUtc = now;

        try
        {
            await posts.UpdateAsync(post, HttpContext.RequestAborted);
        }
        catch (DuplicateSlugException)
        {
            ModelState.AddModelError("Input.Slug", "این اسلاگ قبلاً استفاده شده است.");
            return Page();
        }

        return RedirectToPage("/Admin/Index");
    }
}
