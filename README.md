# Banco API

API REST en **.NET 8** que expone clientes, cuentas y movimientos de un banco, y
consulta la **situación crediticia en la Central de Deudores del BCRA** por CUIT.
La integración con el BCRA está cacheada y protegida con políticas de
resiliencia (timeout, retry, circuit breaker y fallback), y toda la operación es
trazable con un `CorrelationId`.

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [`sqlite3`](https://www.sqlite.org/download.html) para crear/cargar la base (o Docker, ver más abajo)
- Conectividad a `https://api.bcra.gob.ar/` (si no hay, la API degrada con el fallback)

## Inicio rápido

```powershell
# 1. Crear la base y cargar datos de prueba (ver "Base de datos")
sqlite3 data/banco.db ".read database/masterSQL.sql"
sqlite3 data/banco.db ".read database/seed.sql"

# 2. Restaurar, compilar y correr
dotnet restore Banco.sln
dotnet build   Banco.sln -c Debug
dotnet run     --project src/Banco.Api
```

La API levanta en `http://localhost:5066` (y `https://localhost:7076`) con Swagger
en `/swagger`. Para verificar que está viva: `GET /health`.

## Base de datos

La base es **SQLite** y el esquema lo administra **únicamente** el script maestro.
La aplicación **nunca** crea ni modifica la estructura (no hay EF Migrations, ni
`Database.Migrate()`, ni `EnsureCreated()`).

Orden de ejecución:

| Paso | Script | Qué hace |
| --- | --- | --- |
| 1 | [`database/masterSQL.sql`](database/masterSQL.sql) | Crea tablas e índices. **Idempotente**: se puede correr N veces sin error ni duplicados (`CREATE ... IF NOT EXISTS`). |
| 2 | [`database/seed.sql`](database/seed.sql) | Carga datos de prueba (clientes, cuentas, movimientos). Opcional. |

```powershell
sqlite3 data/banco.db ".read database/masterSQL.sql"
sqlite3 data/banco.db ".read database/seed.sql"
```

> Para SQL Server existe el equivalente [`database/masterSQL.sqlserver.sql`](database/masterSQL.sqlserver.sql),
> con los cambios de estructura condicionados al catálogo (`sys.tables` / `sys.columns` / `sys.indexes`).

## Estructura de la solución

| Proyecto | Tipo | Descripción |
| --- | --- | --- |
| [src/Banco.Api](src/Banco.Api/) | ASP.NET Core Web API | Controllers, middlewares, filtro global de excepciones y `Program.cs` |
| [src/Banco.Application](src/Banco.Application/) | Librería | Servicios de negocio, DTOs, interfaces y configuraciones (Options) |
| [src/Banco.Domain](src/Banco.Domain/) | Librería | Entidades del dominio |
| [src/Banco.Infrastructure](src/Banco.Infrastructure/) | Librería | Repositorios (Dapper), cliente del BCRA, cache, health checks y la raíz de composición de DI |
| [src/Banco.UnitTests](src/Banco.UnitTests/) | xUnit | Tests unitarios, de cache y de resiliencia |
| [database/](database/) | SQL / Postman | Scripts de base y colección de Postman |

### Arquitectura

```
Cliente HTTP ──> Banco.Api  (controllers + middlewares + ExceptionFilter)
                      │
                      ▼
               Banco.Application   ← services, DTOs, interfaces
                      │
                      ▼
               Banco.Infrastructure
                 ├── Repositories   ← Dapper + SQLite
                 ├── Bcra           ← HttpClient + Polly + fallback
                 ├── Services       ← cache en memoria
                 └── Health         ← health checks
```

## Endpoints

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/clientes` | Listado de clientes |
| GET | `/api/clientes/{cuit}` | Cliente por CUIT, con sus cuentas y la situación en el BCRA |
| GET | `/api/cuentas/{id}` | Cuenta con sus movimientos |
| GET | `/health` | Estado general y de cada servicio usado (base SQLite y circuito hacia el BCRA) |

El contrato completo de cada endpoint está en Swagger (`/swagger`).

### Comportamiento común

- **`X-Correlation-ID`**: si el cliente lo envía, se respeta; si no, se genera un GUID.
  Se enriquecen todos los logs con él, se propaga al BCRA en el header saliente y se
  devuelve en la respuesta.
- **Errores**: todos devuelven el mismo formato:

  ```json
  { "mensajeError": { "error": "…", "trackingNumber": "…" } }
  ```

  | Situación | Status |
  | --- | --- |
  | Validación de entrada (ej. CUIT no numérico de 11 dígitos) | 400 |
  | Recurso inexistente (cliente/cuenta) | 404 |
  | Cualquier otra excepción | 500 |

## Configuración

La configuración está en [`src/Banco.Api/appsettings.json`](src/Banco.Api/appsettings.json).
Los valores commiteados son de **ejemplo** (base SQLite local, sin credenciales):

| Sección | Clave | Ejemplo | Qué controla |
| --- | --- | --- | --- |
| `Database` | `ConnectionString` | `Data Source=data/banco.db` | Ruta de la base SQLite |
| `Bcra` | `BaseAddress` | `https://api.bcra.gob.ar/` | Base URL del BCRA (§5) |
| `Bcra` | `TimeoutSeconds` | `5` | Timeout **por intento** hacia el BCRA |
| `Bcra` | `RetryCount` | `3` | Reintentos ante fallos transitorios |
| `Bcra` | `CircuitBreakerFailures` | `5` | Fallos seguidos que abren el circuito |
| `Bcra` | `CircuitBreakerDurationSeconds` | `30` | Tiempo que el circuito queda abierto |
| `Cache` | `BcraExpirationSeconds` | `300` | TTL del cache de situación BCRA por CUIT |

Cualquier valor se puede sobreescribir por **variable de entorno** usando `__`
(doble guion bajo) como separador de sección, útil en Docker:

```
Database__ConnectionString=Data Source=/app/data/banco.db
Bcra__BaseAddress=https://api.bcra.gob.ar/
Bcra__TimeoutSeconds=5
Cache__BcraExpirationSeconds=300
```

## Resiliencia y fallback (§11)

La integración con el BCRA está envuelta en políticas de [Polly](https://github.com/App-vNext/Polly),
anidadas de afuera hacia adentro:

```
Retry  ──>  Circuit breaker  ──>  Timeout (por intento)  ──>  HttpClient
```

- **Timeout**: configurable (`Bcra:TimeoutSeconds`), aplicado a cada intento.
- **Retry**: reintenta los fallos transitorios (`Bcra:RetryCount`).
- **Circuit breaker**: tras `Bcra:CircuitBreakerFailures` fallos seguidos abre el
  circuito por `Bcra:CircuitBreakerDurationSeconds`; mientras está abierto corta
  rápido sin pegarle al BCRA.
- **Fallback**: si el BCRA falla (error, timeout o circuito abierto), el servicio
  devuelve la situación marcada como **no disponible** (`Disponible = false`) en
  vez de propagar la excepción.

**Comportamiento del fallback (decisión documentada):** el endpoint
`GET /api/clientes/{cuit}` responde **HTTP 200** igual, con el cliente y sus
cuentas completos y el bloque BCRA marcado `Disponible = false`. Es una
**degradación elegante**: el resto del detalle del cliente no depende del BCRA, así
que no tiene sentido fallar toda la respuesta por un servicio externo caído. El
resultado del fallback **no se cachea**, para reintentar el BCRA en el próximo
request.

El **health check refleja el estado del circuito** hacia el BCRA: `GET /health`
devuelve `Healthy` con el circuito cerrado, `Degraded` en half-open y `Unhealthy`
con el circuito abierto.

## Logging (§9)

Logging con [Serilog](https://serilog.net/) a consola y archivo rotativo. Cada
línea lleva el `CorrelationId`. Se loguea: request/response de cada endpoint,
queries SQL, requests/responses al BCRA, accesos al cache (HIT/MISS) y excepciones.

## Docker (§14)

Build y ejecución con la base en un volumen persistente:

```powershell
# Build de la imagen
docker build -t banco-api .

# Crear la base dentro del volumen (una sola vez)
docker volume create banco-data
docker run --rm -v banco-data:/app/data -v "${PWD}/database:/sql:ro" `
  mcr.microsoft.com/dotnet/sdk:8.0 `
  bash -c "apt-get update && apt-get install -y sqlite3 && sqlite3 /app/data/banco.db '.read /sql/masterSQL.sql' && sqlite3 /app/data/banco.db '.read /sql/seed.sql'"

# Correr la API (no-root, puerto 8080)
docker run --rm -p 8080:8080 -v banco-data:/app/data banco-api
```

La API queda en `http://localhost:8080` (health en `http://localhost:8080/health`).
La imagen corre con un **usuario no-root** (`$APP_UID` de la imagen oficial de .NET)
y toma la configuración por variables de entorno (ver [Configuración](#configuración)).

## Tests (§13)

```powershell
dotnet test Banco.sln
dotnet test src/Banco.UnitTests --filter "FullyQualifiedName~BcraResilienceTests"
```

Cubren, sin tocar base ni red: mapeos y reglas de los services, cache hit/miss
(el 2º request del mismo CUIT no vuelve a llamar al BCRA) y resiliencia (retry,
circuit breaker y fallback). El cliente HTTP del BCRA se mockea con
`HttpMessageHandler` (Moq).

## Postman

La colección está en [`database/Banco.postman_collection.json`](database/Banco.postman_collection.json).
Importala en Postman y ajustá la variable `baseUrl` al puerto donde corre la API
(`5066` con `dotnet run`, `8080` en Docker). Incluye los endpoints, el escenario de
cache (mismo CUIT dos veces) y los casos de error 400/404.

> También hay un cliente REST rápido para VS Code en
> [`src/Banco.Api/Banco.http`](src/Banco.Api/Banco.http).
