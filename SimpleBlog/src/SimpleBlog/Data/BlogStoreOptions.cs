namespace SimpleBlog.Data;

public sealed class BlogStoreOptions
{
    public const string SectionName = "BlogStore";

    public string FilePath { get; set; } = "App_Data/posts.json";
}
