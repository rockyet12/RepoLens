namespace RepoLens.Domain.Rules;

public sealed class StructureRule : IAuditRule
{
    public FindingCategory Category => FindingCategory.Structure;

    public RuleOutcome Evaluate(RepoSnapshot snapshot)
    {
        const int max = ScoreWeights.StructureMax;
        var points = 0;
        var findings = new List<Finding>();

        var hasSrc = snapshot.HasDirectory("src") || snapshot.HasDirectory("app") || snapshot.HasDirectory("lib");
        if (hasSrc)
            points += 6;
        else
            findings.Add(FindingFactory.Create(
                "structure.no-src",
                Category,
                FindingSeverity.Medium,
                LocalizedText.Of("Sin carpeta de código", "No source folder"),
                LocalizedText.Of(
                    "Los archivos no están agrupados bajo un directorio src/, app/ o lib/.",
                    "Files are not grouped under a src/, app/ or lib/ directory."),
                LocalizedText.Of(
                    "Movés los archivos de implementación a una carpeta src/ para que la raíz del proyecto quede legible.",
                    "Move implementation files into a src/ folder so the project root stays readable.")));

        var rootFiles = snapshot.Files.Count(f => !f.Path.Contains('/'));
        if (snapshot.FileCount == 0)
        {
            findings.Add(FindingFactory.Create(
                "structure.empty",
                Category,
                FindingSeverity.High,
                LocalizedText.Of("Repositorio vacío", "Empty repository"),
                LocalizedText.Of(
                    "El repositorio no tiene archivos versionados.",
                    "The repository has no tracked files."),
                LocalizedText.Of(
                    "Subí tu código: un repositorio vacío no se puede evaluar.",
                    "Push your code — an empty repository cannot be evaluated.")));
        }
        else if (rootFiles <= 15)
        {
            points += 6;
        }
        else
        {
            findings.Add(FindingFactory.Create(
                "structure.flat-root",
                Category,
                FindingSeverity.Medium,
                LocalizedText.Of("Raíz saturada de archivos", "Crowded root directory"),
                LocalizedText.Of(
                    $"Hay {rootFiles} archivos en la raíz del repositorio.",
                    $"{rootFiles} files sit at the repository root."),
                LocalizedText.Of(
                    "Agrupá los archivos relacionados en carpetas y dejá la raíz para puntos de entrada y metadatos.",
                    "Group related files into folders; keep the root for entry points and metadata.")));
        }

        var hasProjectManifest =
            snapshot.HasFileEndingWith(".sln") ||
            snapshot.HasFileEndingWith(".csproj") ||
            snapshot.HasFileNamed("package.json") ||
            snapshot.HasFileNamed("pyproject.toml");
        if (hasProjectManifest)
            points += 4;
        else
            findings.Add(FindingFactory.Create(
                "structure.no-manifest",
                Category,
                FindingSeverity.Low,
                LocalizedText.Of("Sin manifiesto de proyecto", "No project manifest"),
                LocalizedText.Of(
                    "No se encontró una solución, proyecto, package.json o pyproject.",
                    "No solution, project, package.json or pyproject file was found."),
                LocalizedText.Of(
                    "Agregá el manifiesto de build de tu stack para que las herramientas descubran el proyecto.",
                    "Add the build manifest for your stack so tooling can discover the project.")));

        var hasLayeredFolders =
            snapshot.HasDirectory("src/RepoLens.Domain") ||
            snapshot.HasDirectory("src/domain") ||
            snapshot.HasDirectory("src/application") ||
            snapshot.HasDirectory("src/infrastructure") ||
            snapshot.HasDirectory("src/components") ||
            snapshot.HasDirectory("src/features");
        if (hasLayeredFolders)
            points += 4;
        else
            findings.Add(FindingFactory.Create(
                "structure.no-layers",
                Category,
                FindingSeverity.Low,
                LocalizedText.Of("Estructura interna plana", "Flat internal structure"),
                LocalizedText.Of(
                    "No se detectaron carpetas por capas ni por funcionalidad.",
                    "No recognizable layered or feature-based folders were detected."),
                LocalizedText.Of(
                    "Separá el código por responsabilidad (dominio, aplicación, infraestructura) o por funcionalidad.",
                    "Split code by responsibility (domain, application, infrastructure) or by feature.")));

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
