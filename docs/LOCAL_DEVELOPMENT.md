# Local Development

## Run the API

```bash
dotnet run --project src/QuasarQuant.API/QuasarQuant.API.csproj
```

The API launch profiles use `http://localhost:5272` and `https://localhost:7154`.

## Run the web app

In a second terminal:

```bash
dotnet run --project src/QuasarQuant.Web/QuasarQuant.Web.csproj
```

The Web launch profiles use `http://localhost:5013` and `https://localhost:7181`.

The Web app and API are separate processes. The current Web project is present, but frontend framework choice and its integration with the API have not been decided.

## Build the solution

```bash
dotnet build QuasarQuant.slnx
```

## Run with Docker Compose

```bash
docker compose up --build
```

Compose starts the API, Web app, PostgreSQL, and Nginx containers. See [Backend Infrastructure](BACKEND_INFRASTRUCTURE.md) for component responsibilities.

## Current test data

The API's `SignalRepository` reads signals from PostgreSQL. In Development, the API creates a schema for a fresh database but does not update an existing schema or seed sample data. Signal requests need matching rows to return data.

See [API Endpoints](API_ENDPOINTS.md) for request examples and response behavior.
