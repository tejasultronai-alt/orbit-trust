# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution file and all project files first for restore
COPY ["src/Orbit.Trust.sln/Orbit.Trust.slnx", "."]
COPY ["src/backend/src/Orbit.Trust.Api/Orbit.Trust.Api.csproj", "backend/src/Orbit.Trust.Api/"]
COPY ["src/backend/src/Orbit.Trust.Application/Orbit.Trust.Application.csproj", "backend/src/Orbit.Trust.Application/"]
COPY ["src/backend/src/Orbit.Trust.Contracts/Orbit.Trust.Contracts.csproj", "backend/src/Orbit.Trust.Contracts/"]
COPY ["src/backend/src/Orbit.Trust.Domain/Orbit.Trust.Domain.csproj", "backend/src/Orbit.Trust.Domain/"]
COPY ["src/backend/src/Orbit.Trust.Identity/Orbit.Trust.Identity.csproj", "backend/src/Orbit.Trust.Identity/"]
COPY ["src/backend/src/Orbit.Trust.Infrastructure/Orbit.Trust.Infrastructure.csproj", "backend/src/Orbit.Trust.Infrastructure/"]
COPY ["src/sdks/dotnet/Orbit.Trust.Sdk/Orbit.Trust.Sdk.csproj", "sdks/dotnet/Orbit.Trust.Sdk/"]

# Restore all projects
RUN dotnet restore "backend/src/Orbit.Trust.Api/Orbit.Trust.Api.csproj"

# Copy all source files
COPY src/backend/src/ ./backend/src/
COPY src/sdks/dotnet/ ./sdks/dotnet/

# Build and publish the API project
WORKDIR "/src/backend/src/Orbit.Trust.Api"
RUN dotnet publish "Orbit.Trust.Api.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# curl is used by the Docker Compose API healthcheck.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

# Create non-root user (using useradd for Debian-based images)
# Use UID 1001 to avoid conflicts with existing user 1000 in base image
RUN groupadd --gid 1001 appgroup 2>/dev/null || true && \
    (id appuser 2>/dev/null || useradd --uid 1001 --gid 1001 --create-home --shell /bin/bash appuser) && \
    chown -R appuser:appgroup /app
USER appuser

COPY --from=build /app/publish .
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=10s --start-period=15s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Orbit.Trust.Api.dll"]