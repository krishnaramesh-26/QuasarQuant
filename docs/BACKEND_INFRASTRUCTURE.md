# Backend Infrastructure

This document describes the components that currently run locally and the integrations planned for later. The long-term frontend framework has not been decided; `QuasarQuant.Web` is the current web application project.

## Current component layout

```mermaid
flowchart LR
    Browser --> Web["QuasarQuant.Web<br/>frontend framework undecided"]
    Web -. integration not implemented .-> API[ASP.NET Core API]
    API --> SignalRepository[SignalRepository]
    SignalRepository --> EF[EF Core AppDbContext]
    EF --> PostgreSQL[(PostgreSQL)]
    API -. future .-> Redis[(Redis cache)]
    API -. future .-> ML[Python FastAPI ML service]
    ML -. market data .-> External[External market-data APIs]
```

The API is configured to connect to PostgreSQL and registers `SignalRepository`. In Development, it creates the schema for a fresh database but does not update an existing schema or seed signal sample data. Redis and the ML service are not currently part of the Compose stack.

## Docker Compose

The current `docker-compose.yml` defines:

| Service | Responsibility | Local port |
|---|---|---|
| `db` | PostgreSQL database | `5432` |
| `api` | ASP.NET Core API | `5272` |
| `web` | QuasarQuant web application | `5013` |
| `nginx` | Nginx reverse proxy | `80` |

Compose waits for PostgreSQL's health check before starting the API. The Web service depends on the API for startup ordering; the current web application does not yet call the API. Database files persist in the `postgres_data` volume, so `docker compose down` does not remove them.

```mermaid
flowchart TB
    Compose[Docker Compose]
    Compose --> Web[web :5013]
    Compose --> API[api :5272]
    Compose --> DB[db :5432]
    Compose --> Nginx[nginx :80]
    Web -. integration pending .-> API
    API --> DB
    DB --> Volume[(postgres_data volume)]
```

Start the stack from the repository root:

```bash
docker compose up --build
```

Stop containers with:

```bash
docker compose down
```

This preserves the named PostgreSQL volume. Only remove that volume when intentionally resetting the disposable development database and after confirming its data is not needed.

## Request and data flow

```mermaid
sequenceDiagram
    participant C as Client
    participant A as ASP.NET API
    participant S as SignalService
    participant R as SignalRepository
    participant D as PostgreSQL

    C->>A: HTTP request
    A->>S: Execute signal use case
    S->>R: Retrieve signal
    R->>D: Query stored data
    D-->>R: Signal data
    R-->>S: TradeSignal
    S-->>A: Use-case result
    A-->>C: HTTP response
```

## Planned responsibilities

- PostgreSQL is the configured durable store. Identity service registration is still pending; Development startup can create a fresh schema from the current EF Core model.
- Redis may later support short-lived or frequently requested data such as cached market data, predictions, and rate-limit state.
- The planned Python FastAPI service will own feature engineering, model loading, and inference.
- Nginx currently exists in Compose as a reverse proxy; production TLS and deployment configuration remain future work.
- GitHub Actions and a Linux VPS are future deployment infrastructure.

Infrastructure decisions belong here. Use [MVP](MVP.md) for product scope and [ML Service](ML_SERVICE.md) for Python service design.
