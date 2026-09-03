# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy csproj and restore dependencies
COPY PortfolioBackend/*.csproj ./PortfolioBackend/
RUN dotnet restore ./PortfolioBackend/PortfolioBackend.csproj

# Copy everything else and build
COPY . .
RUN dotnet publish ./PortfolioBackend/PortfolioBackend.csproj -c Release -o out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

# 🔧 FIX: Disable file watching in production
ENV DOTNET_USE_POLLING_FILE_WATCHER=false
ENV DOTNET_WATCH_SUPPRESS_EMOJIS=true
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "PortfolioBackend.dll"]