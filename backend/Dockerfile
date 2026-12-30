# ---- Сборка API ----
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

COPY backend/GectorSale.Api.csproj backend/
RUN dotnet restore backend/GectorSale.Api.csproj

COPY backend/ backend/
RUN dotnet publish backend/GectorSale.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---- Запуск API ----
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_EnableDiagnostics=0

EXPOSE 8080

HEALTHCHECK --interval=15s --timeout=4s --start-period=20s --retries=5 \
  CMD curl -fsS http://127.0.0.1:8080/health || exit 1

ENTRYPOINT ["dotnet", "GectorSale.Api.dll"]
