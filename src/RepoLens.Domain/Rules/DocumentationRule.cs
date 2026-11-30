namespace RepoLens.Domain.Rules;

public sealed class DocumentationRule : IAuditRule
{
    public FindingCategory Category => FindingCategory.Documentation;

    public RuleOutcome Evaluate(RepoSnapshot snapshot)
    {
        const int max = ScoreWeights.DocumentationMax;
        var points = 0;
        var findings = new List<Finding>();

        var hasReadme = snapshot.HasFileNamed("README.md") || snapshot.HasFileNamed("readme.md");
        if (hasReadme)
            points += 8;
        else
            findings.Add(FindingFactory.Create(
                "docs.no-readme",
                Category,
                FindingSeverity.High,
                LocalizedText.Of("Sin README", "No README"),
                LocalizedText.Of(
                    "El repositorio no tiene README.",
                    "The repository has no README."),
                LocalizedText.Of(
                    "Agregá un README que explique qué hace el proyecto, cómo correrlo y qué demuestra.",
                    "Add a README explaining what the project does, how to run it and what it demonstrates.")));

        if (snapshot.HasFileNamed("LICENSE") || snapshot.HasFileNamed("LICENSE.md"))
            points += 4;
        else
            findings.Add(FindingFactory.Create(
                "docs.no-license",
                Category,
                FindingSeverity.Low,
                LocalizedText.Of("Sin licencia", "No license"),
                LocalizedText.Of(
                    "No se encontró un archivo LICENSE.",
                    "No LICENSE file was found."),
                LocalizedText.Of(
                    "Elegí una licencia (MIT es un valor seguro) para que otros sepan cómo pueden usar el código.",
                    "Pick a license (MIT is a safe default) so others know how they may use the code.")));

        if (snapshot.HasDirectory("docs") || snapshot.HasFileNamed("ARCHITECTURE.md") || snapshot.HasFileNamed("CONTRIBUTING.md"))
            points += 4;
        else
            findings.Add(FindingFactory.Create(
                "docs.no-guides",
                Category,
                FindingSeverity.Low,
                LocalizedText.Of("Sin documentación extendida", "No extended docs"),
                LocalizedText.Of(
                    "No hay una carpeta docs/, ni ARCHITECTURE.md ni CONTRIBUTING.md.",
                    "There is no docs/ folder, ARCHITECTURE.md or CONTRIBUTING.md."),
                LocalizedText.Of(
                    "Documentá la arquitectura y cómo contribuir; eso da señales de mantenibilidad.",
                    "Document the architecture and how to contribute; it signals maintainability.")));

        var hasEnvExample = snapshot.HasFileNamed(".env.example") || snapshot.HasFileNamed(".env.sample");
        if (hasEnvExample)
            points += 4;
        else
            findings.Add(FindingFactory.Create(
                "docs.no-env-example",
                Category,
                FindingSeverity.Low,
                LocalizedText.Of("Sin plantilla de entorno", "No environment template"),
                LocalizedText.Of(
                    "No hay un .env.example que documente la configuración requerida.",
                    "There is no .env.example documenting required settings."),
                LocalizedText.Of(
                    "Incluí un .env.example para que alguien nuevo pueda correr el proyecto sin adivinar.",
                    "Ship a .env.example so a new contributor can run the project without guessing.")));

        return new RuleOutcome(Category, Math.Min(points, max), findings);
    }
}
