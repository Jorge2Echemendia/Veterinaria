# syntax=docker/dockerfile:1

# ---------- Compilación ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar solo los csproj para aprovechar la caché de capas en el restore.
COPY Veterinaria.Api/Veterinaria.Api.csproj Veterinaria.Api/
COPY Veterinaria.Application/Veterinaria.Application.csproj Veterinaria.Application/
COPY Veterinaria.Domain/Veterinaria.Domain.csproj Veterinaria.Domain/
COPY Veterinaria.Infrastructure/Veterinaria.Infrastructure.csproj Veterinaria.Infrastructure/

RUN dotnet restore Veterinaria.Api/Veterinaria.Api.csproj

COPY . .

RUN dotnet publish Veterinaria.Api/Veterinaria.Api.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# ---------- Ejecución ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# curl: healthcheck de Docker.
# fontconfig + fuentes: QuestPDF/SkiaSharp necesita resolver "Arial" en Linux.
RUN apt-get update \
    && apt-get install -y --no-install-recommends \
        curl \
        fontconfig \
        libfontconfig1 \
        fonts-dejavu-core \
    && (apt-get install -y --no-install-recommends fonts-liberation2 || true) \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true

COPY --from=build /app/publish .

RUN mkdir -p /app/keys && chown -R $APP_UID:$APP_UID /app
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "Veterinaria.Api.dll"]
