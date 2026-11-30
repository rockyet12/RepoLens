namespace RepoLens.Infrastructure;

public sealed class GitHubOptions
{
    public const string SectionName = "GitHub";

    /// <summary>Optional personal access token. Raises the rate limit and enables private repos.</summary>
    public string? Token { get; set; }

    public string BaseUrl { get; set; } = "https://api.github.com";
}

public sealed class OpenAiOptions
{
    public const string SectionName = "OpenAi";

    public string? ApiKey { get; set; }
    public string Model { get; set; } = "gpt-4o-mini";
    public string BaseUrl { get; set; } = "https://api.openai.com/v1";

    public bool IsEnabled => !string.IsNullOrWhiteSpace(ApiKey);
}
