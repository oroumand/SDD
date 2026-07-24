using SimpleBlog.Services;

namespace SimpleBlog.Tests;

public sealed class SlugPolicyTests
{
    [Theory]
    [InlineData(" Hello, World! ", "hello-world")]
    [InlineData("spec---driven", "spec-driven")]
    [InlineData("  .NET 10 + CODEX  ", "net-10-codex")]
    public void Normalize_returns_canonical_slug(string input, string expected)
    {
        Assert.Equal(expected, SlugPolicy.Normalize(input));
    }

    [Theory]
    [InlineData("valid-slug", true)]
    [InlineData("UPPER", false)]
    [InlineData("ab", false)]
    [InlineData("contains space", false)]
    public void IsValid_enforces_canonical_shape(string input, bool expected)
    {
        Assert.Equal(expected, SlugPolicy.IsValid(input));
    }
}
