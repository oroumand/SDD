using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SimpleBlog.Data;
using SimpleBlog.Models;
using SimpleBlog.Services;

namespace SimpleBlog.Pages.Posts;

public sealed class DetailsModel(IPostRepository posts, IClock clock) : PageModel
{
    public Post Post { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        var normalizedSlug = SlugPolicy.Normalize(slug);
        var now = clock.UtcNow;

        var post = await posts.FindPublishedBySlugAsync(
            normalizedSlug,
            now,
            HttpContext.RequestAborted);

        if (post is null)
        {
            return NotFound();
        }

        Post = post;
        return Page();
    }
}
