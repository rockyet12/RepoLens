using RepoLens.Domain;

namespace RepoLens.Application;

public interface IRepoProvider
{
    /// <summary>
    /// Fetches the file tree for a repository. Implementations must throw
    /// <see cref="RepoNotFoundException"/> for unknown repos and
    /// <see cref="RepoProviderException"/> for transient failures.
    /// </summary>
    Task<RepoSnapshot> GetSnapshotAsync(RepoRef reference, CancellationToken cancellationToken = default);
}

public sealed class RepoNotFoundException : Exception
{
    public RepoNotFoundException(RepoRef reference)
        : base($"Repository '{reference}' was not found or is not accessible.") { }
}

public sealed class RepoProviderException : Exception
{
    public RepoProviderException(string message, Exception? inner = null) : base(message, inner) { }
}
