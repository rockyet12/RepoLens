using RepoLens.Application;
using RepoLens.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddRepoLensInfrastructure(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("web", policy =>
        policy.WithOrigins(
                builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                ?? new[] { "http://localhost:5173" })
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("web");

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/reviews", async (
    ReviewRequest request,
    ReviewRepositoryHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var result = await handler.HandleAsync(request.Repository, cancellationToken);
        return Results.Ok(result);
    }
    catch (InvalidRepoReferenceException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (RepoNotFoundException ex)
    {
        return Results.NotFound(new { error = ex.Message });
    }
    catch (RepoProviderException ex)
    {
        return Results.Problem(ex.Message, statusCode: 502);
    }
});

app.Run();

internal sealed record ReviewRequest(string Repository);
