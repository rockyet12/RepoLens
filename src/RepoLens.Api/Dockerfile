FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props RepoLens.slnx ./
COPY src/ src/
COPY tests/ tests/
RUN dotnet restore src/RepoLens.Api/RepoLens.Api.csproj
RUN dotnet publish src/RepoLens.Api/RepoLens.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "RepoLens.Api.dll"]
