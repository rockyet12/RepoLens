using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RepoLens.Application;
using RepoLens.Domain;

namespace RepoLens.Infrastructure;

/// <summary>
/// Fetches a repository's file tree from the GitHub REST API. Uses the recursive
/// git-trees endpoint for a single round-trip, retries transient failures with
/// backoff, and maps GitHub's error statuses onto the application exceptions.
/// </summary>
public sealed class GitHubRepoProvider : IRepoProvider
{
    private readonly HttpClient _http;
    private readonly GitHubOptions _options;

    public GitHubRepoProvider(HttpClient http, IOptions<GitHubOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    public async Task<RepoSnapshot> GetSnapshotAsync(RepoRef reference, CancellationToken cancellationToken = default)
    {
        var repo = await GetRepositoryAsync(reference, cancellationToken);
        var files = await GetTreeAsync(reference, repo.DefaultBranch, cancellationToken);

        return new RepoSnapshot(
            reference,
            repo.DefaultBranch,
            repo.StarCount,
            repo.IsPrivate ? RepoVisibility.Private : RepoVisibility.Public,
            files);
    }

    private async Task<RepoMetadata> GetRepositoryAsync(RepoRef reference, CancellationToken cancellationToken)
    {
        using var response = await SendWithRetryAsync($"/repos/{reference.Owner}/{reference.Name}", cancellationToken);
        await EnsureSuccessAsync(response, reference, cancellationToken);

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var root = document.RootElement;

        return new RepoMetadata(
            root.GetProperty("default_branch").GetString() ?? "main",
            root.TryGetProperty("stargazers_count", out var stars) ? stars.GetInt32() : 0,
            root.TryGetProperty("private", out var priv) && priv.GetBoolean());
    }

    private async Task<IReadOnlyList<RepoFile>> GetTreeAsync(
        RepoRef reference,
        string branch,
        CancellationToken cancellationToken)
    {
        using var response = await SendWithRetryAsync(
            $"/repos/{reference.Owner}/{reference.Name}/git/trees/{Uri.EscapeDataString(branch)}?recursive=1",
            cancellationToken);
        await EnsureSuccessAsync(response, reference, cancellationToken);

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        if (!document.RootElement.TryGetProperty("tree", out var tree))
            return Array.Empty<RepoFile>();

        var files = new List<RepoFile>();
        foreach (var entry in tree.EnumerateArray())
        {
            if (entry.TryGetProperty("type", out var type) && type.GetString() != "blob")
                continue;

            if (!entry.TryGetProperty("path", out var path))
                continue;

            var size = entry.TryGetProperty("size", out var s) ? s.GetInt32() : 0;
            files.Add(new RepoFile(path.GetString() ?? string.Empty, size));
        }

        return files;
    }

    private async Task<HttpResponseMessage> SendWithRetryAsync(string path, CancellationToken cancellationToken)
    {
        const int maxAttempts = 3;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, _options.BaseUrl + path);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            request.Headers.UserAgent.ParseAdd("RepoLens/1.0");
            if (!string.IsNullOrWhiteSpace(_options.Token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.Token);

            var response = await _http.SendAsync(request, cancellationToken);

            if (response.StatusCode is not (HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests) ||
                attempt == maxAttempts)
            {
                return response;
            }

            response.Dispose();
            await Task.Delay(TimeSpan.FromMilliseconds(400 * Math.Pow(2, attempt)), cancellationToken);
        }

        throw new RepoProviderException("GitHub request failed after retries.");
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        RepoRef reference,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new RepoNotFoundException(reference);

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new RepoProviderException(
            $"GitHub returned {(int)response.StatusCode} for '{reference}': {Truncate(body, 200)}");
    }

    private static string Truncate(string value, int max) =>
        value.Length <= max ? value : value[..max] + "…";

    private sealed record RepoMetadata(string DefaultBranch, int StarCount, bool IsPrivate);
}
