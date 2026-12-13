# Build from the repository root:
#   docker build -f src/NovaCore.Product.API/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Product.API/NovaCore.Product.API.csproj", "src/NovaCore.Product.API/"]
COPY ["src/NovaCore.Product.Application/NovaCore.Product.Application.csproj", "src/NovaCore.Product.Application/"]
COPY ["src/NovaCore.Product.Domain/NovaCore.Product.Domain.csproj", "src/NovaCore.Product.Domain/"]
COPY ["src/NovaCore.Product.Infrastructure/NovaCore.Product.Infrastructure.csproj", "src/NovaCore.Product.Infrastructure/"]
COPY ["src/NovaCore.Product.Persistence/NovaCore.Product.Persistence.csproj", "src/NovaCore.Product.Persistence/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token \
    env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)" \
    dotnet restore "src/NovaCore.Product.API/NovaCore.Product.API.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Product.API/NovaCore.Product.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "NovaCore.Product.API.dll"]
