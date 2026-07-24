using Microsoft.AspNetCore.Mvc.RazorPages;
using SimpleBlog.Data;
using SimpleBlog.Models;
using SimpleBlog.Services;

namespace SimpleBlog.Pages;

public sealed class IndexModel(IPostRepository posts, IClock clock) : PageModel
{
    public IReadOnlyList<Post> Posts { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var now = clock.UtcNow;
        Posts = await posts.ListPublishedAsync(now, HttpContext.RequestAborted);
    }
}
