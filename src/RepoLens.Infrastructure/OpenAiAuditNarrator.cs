using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RepoLens.Application;
using RepoLens.Domain;

namespace RepoLens.Infrastructure;

/// <summary>
/// Generates a short written summary of an audit with a chat-completions model.
/// When no API key is configured it returns <see cref="AiReview.Disabled"/> and
/// the deterministic part of the audit is unaffected.
/// </summary>
public sealed class OpenAiAuditNarrator : IAuditNarrator
{
    private readonly HttpClient _http;
    private readonly OpenAiOptions _options;

    public OpenAiAuditNarrator(HttpClient http, IOptions<OpenAiOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    public async Task<AiReview> NarrateAsync(RepoAudit audit, CancellationToken cancellationToken = default)
    {
        if (!_options.IsEnabled)
            return AiReview.Disabled;

        var prompt = BuildPrompt(audit);

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_options.BaseUrl}/chat/completions")
        {
            Content = JsonContent.Create(new
            {
                model = _options.Model,
                temperature = 0.3,
                response_format = new { type = "json_object" },
                messages = new object[]
                {
                    new
                    {
                        role = "system",
                        content =
                            "You are a senior software engineer reviewing repositories. " +
                            "Be direct and concrete. Reply only with JSON matching " +
                            "{\"summary\": {\"es\": string, \"en\": string}, " +
                            "\"priorities\": {\"es\": string[], \"en\": string[]}}. " +
                            "Write the same content in Spanish (es) and English (en). " +
                            "summary: 2-3 sentences. priorities: 3 short, ordered actions.",
                    },
                    new { role = "user", content = prompt },
                },
            }),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var response = await _http.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return AiReview.Disabled;

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        if (!document.RootElement.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
            return AiReview.Disabled;

        var content = choices[0].GetProperty("message").GetProperty("content").GetString();
        if (string.IsNullOrWhiteSpace(content))
            return AiReview.Disabled;

        return ParseReview(content);
    }

    private static AiReview ParseReview(string content)
    {
        try
        {
            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;

            var summary = ReadLocalized(root, "summary");
            var priorities = ReadLocalizedList(root, "priorities");

            return new AiReview(summary, priorities, true);
        }
        catch (JsonException)
        {
            var fallback = new LocalizedDto(content.Trim(), content.Trim());
            return new AiReview(fallback, new LocalizedListDto(Array.Empty<string>(), Array.Empty<string>()), true);
        }
    }

    private static LocalizedDto ReadLocalized(JsonElement root, string key)
    {
        if (root.TryGetProperty(key, out var node) && node.ValueKind == JsonValueKind.Object)
        {
            var es = node.TryGetProperty("es", out var e) ? e.GetString() ?? "" : "";
            var en = node.TryGetProperty("en", out var n) ? n.GetString() ?? "" : "";
            return new LocalizedDto(es.Length > 0 ? es : en, en.Length > 0 ? en : es);
        }

        if (root.TryGetProperty(key, out var plain) && plain.ValueKind == JsonValueKind.String)
        {
            var text = plain.GetString() ?? "";
            return new LocalizedDto(text, text);
        }

        return new LocalizedDto("", "");
    }

    private static LocalizedListDto ReadLocalizedList(JsonElement root, string key)
    {
        static List<string> ReadArray(JsonElement node)
        {
            var list = new List<string>();
            if (node.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in node.EnumerateArray())
                {
                    var text = item.GetString();
                    if (!string.IsNullOrWhiteSpace(text))
                        list.Add(text);
                }
            }

            return list;
        }

        if (root.TryGetProperty(key, out var node) && node.ValueKind == JsonValueKind.Object)
        {
            var es = node.TryGetProperty("es", out var e) ? ReadArray(e) : new List<string>();
            var en = node.TryGetProperty("en", out var n) ? ReadArray(n) : new List<string>();
            return new LocalizedListDto(
                es.Count > 0 ? es : en,
                en.Count > 0 ? en : es);
        }

        return new LocalizedListDto(Array.Empty<string>(), Array.Empty<string>());
    }

    private static string BuildPrompt(RepoAudit audit)
    {
        var lines = new List<string>
        {
            $"Repository: {audit.Snapshot.Reference}",
            $"Files: {audit.Snapshot.FileCount}",
            $"Primary language: {LanguageDetector.PrimaryLanguage(audit.Snapshot)}",
            $"Score: {audit.Score}/100 (grade {audit.Grade})",
            "Category breakdown:",
        };
        lines.AddRange(audit.Breakdown.Select(b => $"- {b.Category}: {b.EarnedPoints}/{b.MaxPoints}"));

        if (audit.Findings.Count > 0)
        {
            lines.Add("Findings:");
            lines.AddRange(audit.Findings.Select(f => $"- [{f.Severity}] {f.Title}: {f.Detail}"));
        }

        return string.Join('\n', lines);
    }
}
