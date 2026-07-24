using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SimpleBlog.Data;
using SimpleBlog.Models;

namespace SimpleBlog.Pages.Admin;

public sealed class DeleteModel(IPostRepository posts) : PageModel
{
    public Post Post { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var post = await posts.FindByIdAsync(id, HttpContext.RequestAborted);
        if (post is null)
        {
            return NotFound();
        }

        Post = post;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        return await posts.DeleteAsync(id, HttpContext.RequestAborted)
            ? RedirectToPage("/Admin/Index")
            : NotFound();
    }
}
