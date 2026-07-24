using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SimpleBlog.Data;
using SimpleBlog.Models;

namespace SimpleBlog.Tests;

public sealed class JsonPostRepositoryTests : IDisposable
{
    private readonly string _directory =
        Path.Combine(Path.GetTempPath(), $"simple-blog-tests-{Guid.NewGuid():N}");

    [Fact]
    public async Task Published_query_hides_drafts_and_future_posts()
    {
        var repository = CreateRepository();
        var now = DateTimeOffset.UtcNow;
        await repository.CreateAsync(CreatePost("public", true, now.AddMinutes(-1)));
        await repository.CreateAsync(CreatePost("draft", false, null));
        await repository.CreateAsync(CreatePost("future", true, now.AddDays(1)));

        var result = await repository.ListPublishedAsync(now);

        var post = Assert.Single(result);
        Assert.Equal("public", post.Slug);
        Assert.Null(await repository.FindPublishedBySlugAsync("draft", now));
        Assert.Null(await repository.FindPublishedBySlugAsync("future", now));
    }

    [Fact]
    public async Task Slug_is_unique_without_case_sensitivity()
    {
        var repository = CreateRepository();
        var now = DateTimeOffset.UtcNow;
        await repository.CreateAsync(CreatePost("unique-slug", false, null));

        var duplicate = CreatePost("UNIQUE-SLUG", false, null);

        await Assert.ThrowsAsync<DuplicateSlugException>(
            () => repository.CreateAsync(duplicate));
        Assert.True(await repository.SlugExistsAsync("Unique-Slug"));
    }

    [Fact]
    public async Task Update_and_delete_preserve_repository_contract()
    {
        var repository = CreateRepository();
        var post = await repository.CreateAsync(CreatePost("original", false, null));
        post.Title = "عنوان ویرایش‌شده";
        post.Slug = "edited";
        post.UpdatedAtUtc = post.UpdatedAtUtc.AddMinutes(1);

        Assert.True(await repository.UpdateAsync(post));
        Assert.Equal("عنوان ویرایش‌شده", (await repository.FindByIdAsync(post.Id))?.Title);
        Assert.True(await repository.DeleteAsync(post.Id));
        Assert.Null(await repository.FindByIdAsync(post.Id));
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private JsonPostRepository CreateRepository()
    {
        Directory.CreateDirectory(_directory);
        var options = Options.Create(new BlogStoreOptions { FilePath = "posts.json" });
        return new JsonPostRepository(options, new TestHostEnvironment(_directory));
    }

    private static Post CreatePost(
        string slug,
        bool published,
        DateTimeOffset? publishedAt)
    {
        var now = DateTimeOffset.UtcNow;
        return new Post
        {
            Title = $"عنوان {slug}",
            Slug = slug,
            Content = "متن آزمون",
            IsPublished = published,
            PublishedAtUtc = publishedAt,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    private sealed class TestHostEnvironment(string contentRootPath) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;

        public string ApplicationName { get; set; } = "SimpleBlog.Tests";

        public string ContentRootPath { get; set; } = contentRootPath;

        public IFileProvider ContentRootFileProvider { get; set; } =
            new PhysicalFileProvider(contentRootPath);
    }
}
