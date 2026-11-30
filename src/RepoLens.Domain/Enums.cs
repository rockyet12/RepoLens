namespace RepoLens.Domain;

public enum RepoVisibility
{
    Public,
    Private,
}

public enum FindingSeverity
{
    Info,
    Low,
    Medium,
    High,
}

public enum FindingCategory
{
    Structure,
    Testing,
    Documentation,
    Automation,
    Dependencies,
    Hygiene,
}

public enum Language
{
    CSharp,
    TypeScript,
    JavaScript,
    Python,
    Other,
}

public readonly record struct RepoRef(string Owner, string Name)
{
    public override string ToString() => $"{Owner}/{Name}";
}
