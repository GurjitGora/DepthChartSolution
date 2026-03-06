# NFL Depth Chart API

A .NET 9 Web API implementing the four depth chart operations from the FanDuel Trading Solutions coding challenge, using the Tampa Bay Buccaneers 2022 season as seed data.

## Purpose

Manage an NFL depth chart — add players to positions, remove them, query backups, and view the full chart. The four operations match the challenge spec exactly:

| Operation | HTTP |
|-----------|------|
| `addPlayerToDepthChart` | `POST /api/depthchartentry` |
| `bulkAddPlayersToDepthChart` | `POST /api/depthchartentries/bulk` |
| `removePlayerFromDepthChart` | `DELETE /api/depthchartentry/{teamId}` |
| `getBackups` | `GET /api/depthchart/{teamId}/backups` |
| `getFullDepthChart` | `GET /api/depthchart/{teamId}` |

Two supporting routes exist for team management:

| Route | Description |
|-------|-------------|
| `POST /api/team` | Register a new team |
| `GET /api/teams/{sport}` | List teams by sport |

## How to Run

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Docker (optional)

### Locally

```bash
cd src/DepthChart.Api
dotnet run
```

Swagger UI: [http://localhost:5126/swagger](http://localhost:5126/swagger)

The API starts with the **Tampa Bay Buccaneers (TB)** depth chart pre-seeded across QB, RB, LWR, RWR, LT, RT, LG, C, RG, and TE.

### Docker (from source)

```bash
docker compose -f docker-compose.debug.yml up
```

Swagger UI: [http://localhost:5000/swagger](http://localhost:5000/swagger)

### Docker (pre-built image)

```bash
docker-compose up -d
```

Swagger UI: [http://localhost:5000/swagger](http://localhost:5000/swagger)

### Tests

Run all tests from the solution root:

```bash
dotnet build
dotnet test --no-build
```

Run a specific project only:

```bash
dotnet test test/DepthChart.Domain.Tests
dotnet test test/DepthChart.Application.Tests
dotnet test test/DepthChart.Api.Tests
```

Run with verbose output:

```bash
dotnet build
dotnet test --no-build --logger "console;verbosity=normal"
```

43 tests across three projects:

| Project | Type | Count |
|---------|------|-------|
| `DepthChart.Domain.Tests` | Unit — domain business logic | 12 |
| `DepthChart.Application.Tests` | Unit — MediatR handler behaviour (Moq) | 12 |
| `DepthChart.Api.Tests` | Integration — full HTTP round-trip via `WebApplicationFactory` | 19 |

## Architecture

```
src/
├── DepthChart.Domain/       # Team, Player, DepthChartEntry models + ITeamRepository
├── DepthChart.Application/  # MediatR commands/queries, DTOs, AutoMapper, FluentValidation
├── DepthChart.Persistence/  # EF Core InMemory — DbContext + TeamRepository
└── DepthChart.Api/
    ├── Data/                # DatabaseSeeder — Tampa Bay seed data
    ├── Endpoints/           # TeamEndpoints, DepthChartCommandEndpoints, DepthChartQueryEndpoints
    ├── Extensions/          # ServiceCollectionExtensions — DI and Swagger registration
    ├── Middlewares/         # GlobalExceptionMiddleware
    └── Program.cs           # Composition root — public class Program, async Task Main

test/
├── DepthChart.Domain.Tests/       # Unit — domain logic (xUnit + FluentAssertions)
├── DepthChart.Application.Tests/  # Unit — handler tests (Moq + FluentAssertions)
└── DepthChart.Api.Tests/          # Integration — full HTTP via WebApplicationFactory (xUnit)
```

**Pattern:** CQRS via MediatR. Commands mutate team state; queries read it. Repository abstraction lives in `Domain` so `Application` has no dependency on `Persistence`.

## Key Design Decisions

- `positionDepth` is 0-indexed (0 = starter). Omitting it appends the player to the end of the position.
- A player can appear at multiple positions simultaneously (e.g. Josh Wells at both LT and RT).
- Inserting a player at an occupied depth shifts all players at that depth and below down by one.
- Removing a player shifts all players below up by one to maintain contiguous ordering.
- `Player` is stored as an owned entity within `DepthChartEntry` (EF Core `OwnsOne`), not as a separate table.
- `POST /api/depthchartentries/bulk` accepts a `teamId` + array of entries, applies all inserts atomically in a single `UpdateAsync` call.

## CI

GitHub Actions (`.github/workflows/Build.yml`) runs on every push and pull request to `main`:

1. **test** — `dotnet restore` → `dotnet build` → `dotnet test` (all 43 tests)
2. **docker** *(depends on test)* — `docker/setup-buildx-action` builds the image using layer caching (`type=gha`). Image is not pushed unless you add registry credentials.

## What Is Not Included

- **Authentication / authorisation** — no auth layer; all endpoints are public
- **Persistent storage** — uses EF Core InMemory; data resets on restart
- **Multi-tenant isolation** — no org/league scoping beyond sport and team ID
- **Pagination** — depth chart and backup responses return all results
- **Browser / E2E tests** — integration tests cover all four PDF operations via HTTP; no Playwright/Cypress
- **Image registry push** — CI builds the image but does not push; add `DOCKER_USERNAME`/`DOCKER_PASSWORD` secrets and set `push: true` to enable
