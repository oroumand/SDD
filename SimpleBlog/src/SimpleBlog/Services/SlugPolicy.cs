using System.Text.RegularExpressions;

namespace SimpleBlog.Services;

public static partial class SlugPolicy
{
    [GeneratedRegex("[^a-z0-9]+", RegexOptions.CultureInvariant)]
    private static partial Regex InvalidCharacters();

    [GeneratedRegex("-{2,}", RegexOptions.CultureInvariant)]
    private static partial Regex RepeatedHyphens();

    public static string Normalize(string? value)
    {
        var normalized = (value ?? string.Empty).Trim().ToLowerInvariant();
        normalized = InvalidCharacters().Replace(normalized, "-");
        normalized = RepeatedHyphens().Replace(normalized, "-");
        return normalized.Trim('-');
    }

    public static bool IsValid(string value) =>
        value.Length is >= 3 and <= 180
        && string.Equals(value, Normalize(value), StringComparison.Ordinal);
}
