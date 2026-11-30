using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RepoLens.Application;
using RepoLens.Domain;

namespace RepoLens.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddRepoLensInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<GitHubOptions>(configuration.GetSection(GitHubOptions.SectionName));
        services.Configure<OpenAiOptions>(configuration.GetSection(OpenAiOptions.SectionName));

        if (configuration.GetValue<bool>("GitHub:UseDemoData"))
        {
            services.AddSingleton<IRepoProvider, DemoRepoProvider>();
        }
        else
        {
            services.AddHttpClient<IRepoProvider, GitHubRepoProvider>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(20);
            });
        }

        services.AddHttpClient<IAuditNarrator, OpenAiAuditNarrator>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddSingleton(new AuditEvaluator());
        services.AddTransient<ReviewRepositoryHandler>();

        return services;
    }
}
