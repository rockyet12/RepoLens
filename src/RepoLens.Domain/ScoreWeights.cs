namespace RepoLens.Domain;

public static class ScoreWeights
{
    public const int StructureMax = 20;
    public const int TestingMax = 25;
    public const int DocumentationMax = 20;
    public const int AutomationMax = 20;
    public const int DependenciesMax = 8;
    public const int HygieneMax = 7;

    public const int TotalMax =
        StructureMax + TestingMax + DocumentationMax + AutomationMax + DependenciesMax + HygieneMax;

    public static int MaxFor(FindingCategory category) => category switch
    {
        FindingCategory.Structure => StructureMax,
        FindingCategory.Testing => TestingMax,
        FindingCategory.Documentation => DocumentationMax,
        FindingCategory.Automation => AutomationMax,
        FindingCategory.Dependencies => DependenciesMax,
        FindingCategory.Hygiene => HygieneMax,
        _ => 0,
    };

    public static FindingSeverity DefaultSeverity(int penalty, int maxPoints)
    {
        if (maxPoints == 0)
            return FindingSeverity.Info;

        var ratio = (double)penalty / maxPoints;
        return ratio switch
        {
            >= 0.6 => FindingSeverity.High,
            >= 0.35 => FindingSeverity.Medium,
            > 0 => FindingSeverity.Low,
            _ => FindingSeverity.Info,
        };
    }
}
