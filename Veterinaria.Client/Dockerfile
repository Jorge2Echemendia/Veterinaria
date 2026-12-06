# syntax=docker/dockerfile:1

# ---------- Compilación ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar solo los csproj para aprovechar la caché de capas en el restore.
COPY Veterinaria.Client/Veterinaria.Client.csproj Veterinaria.Client/
COPY Veterinaria.Application/Veterinaria.Application.csproj Veterinaria.Application/
COPY Veterinaria.Domain/Veterinaria.Domain.csproj Veterinaria.Domain/
COPY Veterinaria.Infrastructure/Veterinaria.Infrastructure.csproj Veterinaria.Infrastructure/

RUN dotnet restore Veterinaria.Client/Veterinaria.Client.csproj

COPY . .

RUN dotnet publish Veterinaria.Client/Veterinaria.Client.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# ---------- Ejecución ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# curl: healthcheck de Docker.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true

COPY --from=build /app/publish .

# Las claves de Data Protection se montan como volumen en /app/keys.
RUN mkdir -p /app/keys && chown -R $APP_UID:$APP_UID /app
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "Veterinaria.Client.dll"]
