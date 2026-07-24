using Microsoft.AspNetCore.Mvc.RazorPages;
using SimpleBlog.Data;
using SimpleBlog.Models;

namespace SimpleBlog.Pages.Admin;

public sealed class IndexModel(IPostRepository posts) : PageModel
{
    public IReadOnlyList<Post> Posts { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Posts = await posts.ListAllAsync(HttpContext.RequestAborted);
    }
}
