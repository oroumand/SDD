using SimpleBlog.Models;

namespace SimpleBlog.Data;

public interface IPostRepository
{
    Task<IReadOnlyList<Post>> ListAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Post>> ListPublishedAsync(
        DateTimeOffset now,
        CancellationToken cancellationToken = default);

    Task<Post?> FindByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Post?> FindPublishedBySlugAsync(
        string slug,
        DateTimeOffset now,
        CancellationToken cancellationToken = default);

    Task<bool> SlugExistsAsync(
        string slug,
        int? exceptId = null,
        CancellationToken cancellationToken = default);

    Task<Post> CreateAsync(Post post, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Post post, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
