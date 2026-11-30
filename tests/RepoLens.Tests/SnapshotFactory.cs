using RepoLens.Application;
using RepoLens.Domain;

namespace RepoLens.Tests;

public static class SnapshotFactory
{
    public static RepoSnapshot Create(params string[] paths) =>
        new(
            new RepoRef("rockyet12", "sample"),
            "main",
            0,
            RepoVisibility.Public,
            paths.Select(p => new RepoFile(p, 100)).ToList());

    public static RepoSnapshot Empty() => Create(Array.Empty<string>());
}
