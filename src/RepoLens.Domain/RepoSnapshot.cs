namespace RepoLens.Domain;

/// <summary>
/// A single file in the analysed repository tree. Only the metadata the rules
/// need is kept — never the file contents.
/// </summary>
public sealed record RepoFile(string Path, int SizeInBytes);

/// <summary>
/// The complete, immutable snapshot of a repository that the scoring rules
/// operate on. Built once from a provider (GitHub or a fixture) and then
/// shared across all rules.
/// </summary>
public sealed class RepoSnapshot
{
    private readonly HashSet<string> _paths;

    public RepoSnapshot(
        RepoRef reference,
        string defaultBranch,
        int starCount,
        RepoVisibility visibility,
        IReadOnlyList<RepoFile> files)
    {
        Reference = reference;
        DefaultBranch = defaultBranch;
        StarCount = starCount;
        Visibility = visibility;
        Files = files;
        _paths = new HashSet<string>(files.Select(f => f.Path), StringComparer.OrdinalIgnoreCase);
    }

    public RepoRef Reference { get; }
    public string DefaultBranch { get; }
    public int StarCount { get; }
    public RepoVisibility Visibility { get; }
    public IReadOnlyList<RepoFile> Files { get; }

    public int FileCount => Files.Count;

    public bool HasFile(string path) => _paths.Contains(path);

    public bool HasFileNamed(string fileName) =>
        Files.Any(f => string.Equals(Path.GetFileName(f.Path), fileName, StringComparison.OrdinalIgnoreCase));

    public bool HasFileEndingWith(string suffix) =>
        Files.Any(f => f.Path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));

    public bool HasDirectory(string directory) =>
        Files.Any(f => f.Path.StartsWith(directory.TrimEnd('/') + "/", StringComparison.OrdinalIgnoreCase));

    public int CountFilesEndingWith(string suffix) =>
        Files.Count(f => f.Path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<RepoFile> FilesInDirectory(string directory) =>
        Files.Where(f => f.Path.StartsWith(directory.TrimEnd('/') + "/", StringComparison.OrdinalIgnoreCase));

    public long TotalSizeInBytes => Files.Sum(f => (long)f.SizeInBytes);
}
