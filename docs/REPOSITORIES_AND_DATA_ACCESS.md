# Repositories and Data Access

A repository hides storage details from the application layer. The application asks for data through a contract; the repository implements that contract using the selected storage technology.

## Current signal path

```mermaid
flowchart LR
    SignalService --> ISignalRepository
    ISignalRepository --> SignalRepository
    SignalRepository --> AppDbContext[EF Core AppDbContext]
    AppDbContext --> PostgreSQL[(PostgreSQL)]
```

`ISignalRepository` is defined in `src/QuasarQuant.Core/Repositories/ISignalRepository.cs`. Its PostgreSQL-backed implementation is `src/QuasarQuant.Repository/Signals/SignalRepository.cs`. The API registers it as scoped alongside the request-scoped `AppDbContext`.

## Contract

```csharp
public interface ISignalRepository
{
    Task<TradeSignal?> GetLatestAsync(
        string symbol,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<TradeSignal>> GetLatestBatchAsync(
        IEnumerable<string> symbols,
        CancellationToken cancellationToken);
}
```

The single-symbol operation returns the newest matching row or `null`. The batch operation returns the newest stored signal for each requested symbol. Both operations query PostgreSQL through EF Core.

## User persistence and Identity

`AppDbContext` inherits from `IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>`. This gives EF Core the ASP.NET Core Identity model, including its standard user, role, claim, login, and token entities. `UserProfile` remains a separate QuasarQuant entity linked one-to-one with `ApplicationUser`.

Identity service registration is not yet configured. In Development, the API uses `EnsureCreatedAsync` to initialize a fresh, disposable database from the model without migrations; this does not update an existing schema. See [Authentication Plan](AUTH_PT_1_PLAN.md) for the trade-offs and next steps.

User data has two repository boundaries:

- `IApplicationUserRepository` queries the ASP.NET Core Identity-backed `ApplicationUser` records.
- `IUserProfileRepository` reads and writes QuasarQuant-specific `UserProfile` records. `UserProfile.UserId` is both its primary key and the foreign key to `ApplicationUser.Id`.

The API registers both EF Core repositories as scoped services. Account creation, password changes, and other security-sensitive Identity operations should use ASP.NET Core Identity's `UserManager`, not direct repository inserts.

## Responsibilities

| Component | Responsibility |
|---|---|
| Repository interface | Describes a data capability required by application code |
| Repository implementation | Performs storage-specific queries and writes |
| EF Core `DbContext` | Maps entities and Identity types and executes queries |
| PostgreSQL | Stores durable records |
| Redis | Optional future cache; not currently configured |

Do not put EF Core queries, connection strings, or Redis commands in controllers or application services. See [Application Services](APPLICATION_SERVICES.md) for the boundary between use cases and data access.
