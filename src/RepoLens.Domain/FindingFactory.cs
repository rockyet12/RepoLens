namespace RepoLens.Domain;

/// <summary>
/// Small factory so rules can declare a finding in one line with both languages
/// side by side. Keeps the rule bodies readable while every string is localized.
/// </summary>
public static class FindingFactory
{
    public static Finding Create(
        string id,
        FindingCategory category,
        FindingSeverity severity,
        LocalizedText title,
        LocalizedText detail,
        LocalizedText recommendation) =>
        new(id, category, severity, title, detail, recommendation);
}
