using System.Text.Json;
using Microsoft.Extensions.Options;
using SimpleBlog.Models;

namespace SimpleBlog.Data;

public sealed class JsonPostRepository : IPostRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _filePath;

    public JsonPostRepository(IOptions<BlogStoreOptions> options, IHostEnvironment environment)
    {
        var configured = options.Value.FilePath;
        _filePath = Path.IsPathRooted(configured)
            ? configured
            : Path.Combine(environment.ContentRootPath, configured);
    }

    public async Task<IReadOnlyList<Post>> ListAllAsync(
        CancellationToken cancellationToken = default)
    {
        var posts = await ReadAsync(cancellationToken);
        return posts
            .OrderByDescending(post => post.UpdatedAtUtc)
            .Select(Clone)
            .ToArray();
    }

    public async Task<IReadOnlyList<Post>> ListPublishedAsync(
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        var posts = await ReadAsync(cancellationToken);
        return posts
            .Where(post =>
                post.IsPublished
                && post.PublishedAtUtc.HasValue
                && post.PublishedAtUtc.Value <= now)
            .OrderByDescending(post => post.PublishedAtUtc)
            .Select(Clone)
            .ToArray();
    }

    public async Task<Post?> FindByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var posts = await ReadAsync(cancellationToken);
        var post = posts.SingleOrDefault(candidate => candidate.Id == id);
        return post is null ? null : Clone(post);
    }

    public async Task<Post?> FindPublishedBySlugAsync(
        string slug,
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        var posts = await ReadAsync(cancellationToken);
        var post = posts.SingleOrDefault(candidate =>
            string.Equals(candidate.Slug, slug, StringComparison.OrdinalIgnoreCase)
            && candidate.IsPublished
            && candidate.PublishedAtUtc.HasValue
            && candidate.PublishedAtUtc.Value <= now);
        return post is null ? null : Clone(post);
    }

    public async Task<bool> SlugExistsAsync(
        string slug,
        int? exceptId = null,
        CancellationToken cancellationToken = default)
    {
        var posts = await ReadAsync(cancellationToken);
        return posts.Any(candidate =>
            candidate.Id != exceptId
            && string.Equals(candidate.Slug, slug, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<Post> CreateAsync(
        Post post,
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var posts = await ReadUnsafeAsync(cancellationToken);
            EnsureUniqueSlug(posts, post.Slug);
            post.Id = posts.Count == 0 ? 1 : posts.Max(candidate => candidate.Id) + 1;
            posts.Add(Clone(post));
            await WriteUnsafeAsync(posts, cancellationToken);
            return Clone(post);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> UpdateAsync(
        Post post,
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var posts = await ReadUnsafeAsync(cancellationToken);
            var index = posts.FindIndex(candidate => candidate.Id == post.Id);
            if (index < 0)
            {
                return false;
            }

            EnsureUniqueSlug(posts, post.Slug, post.Id);
            posts[index] = Clone(post);
            await WriteUnsafeAsync(posts, cancellationToken);
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var posts = await ReadUnsafeAsync(cancellationToken);
            var removed = posts.RemoveAll(candidate => candidate.Id == id) > 0;
            if (removed)
            {
                await WriteUnsafeAsync(posts, cancellationToken);
            }

            return removed;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<Post>> ReadAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            return await ReadUnsafeAsync(cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<Post>> ReadUnsafeAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<Post>>(
                stream,
                SerializerOptions,
                cancellationToken)
            ?? [];
    }

    private async Task WriteUnsafeAsync(
        List<Post> posts,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(_filePath)
            ?? throw new InvalidOperationException("BlogStore file path has no directory.");
        Directory.CreateDirectory(directory);

        var temporaryPath = $"{_filePath}.{Guid.NewGuid():N}.tmp";
        await using (var stream = File.Create(temporaryPath))
        {
            await JsonSerializer.SerializeAsync(
                stream,
                posts,
                SerializerOptions,
                cancellationToken);
        }

        File.Move(temporaryPath, _filePath, overwrite: true);
    }

    private static void EnsureUniqueSlug(
        IEnumerable<Post> posts,
        string slug,
        int? exceptId = null)
    {
        if (posts.Any(candidate =>
                candidate.Id != exceptId
                && string.Equals(candidate.Slug, slug, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DuplicateSlugException(slug);
        }
    }

    private static Post Clone(Post source) => new()
    {
        Id = source.Id,
        Title = source.Title,
        Slug = source.Slug,
        Summary = source.Summary,
        Content = source.Content,
        IsPublished = source.IsPublished,
        PublishedAtUtc = source.PublishedAtUtc,
        CreatedAtUtc = source.CreatedAtUtc,
        UpdatedAtUtc = source.UpdatedAtUtc
    };
}

public sealed class DuplicateSlugException(string slug)
    : InvalidOperationException($"The slug '{slug}' already exists.");
