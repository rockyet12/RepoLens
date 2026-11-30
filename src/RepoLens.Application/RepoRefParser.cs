using System.Text.RegularExpressions;
using RepoLens.Domain;

namespace RepoLens.Application;

/// <summary>
/// Turns the many ways a user can paste a GitHub reference
/// (URL, SSH URL, owner/name, URL with .git or trailing paths)
/// into a clean <see cref="RepoRef"/>.
/// </summary>
public static partial class RepoRefParser
{
    [GeneratedRegex(@"^(?:git@|https?://|ssh://git@)?(?:www\.)?github\.com[/:]+(?<owner>[\w.-]+)/(?<name>[\w.-]+?)(?:\.git)?(?:[/?#].*)?$", RegexOptions.IgnoreCase)]
    private static partial Regex UrlPattern();

    [GeneratedRegex(@"^(?<owner>[\w.-]+)/(?<name>[\w.-]+)$")]
    private static partial Regex ShortPattern();

    public static bool TryParse(string? input, out RepoRef reference)
    {
        reference = default;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var trimmed = input.Trim();

        var url = UrlPattern().Match(trimmed);
        if (url.Success)
        {
            reference = new RepoRef(url.Groups["owner"].Value, url.Groups["name"].Value);
            return IsValid(reference);
        }

        var shortForm = ShortPattern().Match(trimmed);
        if (shortForm.Success)
        {
            reference = new RepoRef(shortForm.Groups["owner"].Value, shortForm.Groups["name"].Value);
            return IsValid(reference);
        }

        return false;
    }

    private static bool IsValid(RepoRef reference) =>
        !string.IsNullOrWhiteSpace(reference.Owner) &&
        !string.IsNullOrWhiteSpace(reference.Name) &&
        reference.Name != "." &&
        reference.Name != "..";
}
