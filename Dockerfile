# =============================================================================
# Dockerfile - Banco.Api (.NET 8)
# Build multi-stage: SDK para compilar/publicar, aspnet (runtime) para correr.
# =============================================================================

# ---- build -----------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos solo los .csproj primero para aprovechar la cache de capas:
# si no cambian las dependencias, no se vuelve a hacer el restore.
COPY ["src/Banco.Api/Banco.Api.csproj", "src/Banco.Api/"]
COPY ["src/Banco.Application/Banco.Application.csproj", "src/Banco.Application/"]
COPY ["src/Banco.Domain/Banco.Domain.csproj", "src/Banco.Domain/"]
COPY ["src/Banco.Infrastructure/Banco.Infrastructure.csproj", "src/Banco.Infrastructure/"]
RUN dotnet restore "src/Banco.Api/Banco.Api.csproj"

# Ahora sí el resto del código y el publish.
COPY . .
RUN dotnet publish "src/Banco.Api/Banco.Api.csproj" \
    -c Release -o /app/publish /p:UseAppHost=false

# ---- runtime ---------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# La app escucha en 8080 (un usuario no-root no puede bindear el 80).
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Directorio para la base SQLite; se monta como volumen para persistirla.
# Debe pertenecer al usuario no-root que corre la app.
RUN mkdir -p /app/data && chown $APP_UID /app/data
VOLUME /app/data

# Imagen oficial de .NET 8: trae el usuario no-root 'app' en $APP_UID.
USER $APP_UID

ENTRYPOINT ["dotnet", "Banco.Api.dll"]
