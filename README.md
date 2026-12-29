# AssortVane backend

The solution targets .NET 11. Install the .NET 11 SDK, configure PostgreSQL as described below and run these commands from the repository root.

```sh
dotnet build Assortvane.slnx
dotnet run --project src/Assortvane.Api --no-build --launch-profile http
```

Send a GET request to http://localhost:5019/candidates to verify startup. Press Ctrl+C to stop the API.

## Projects under src

| Project | Responsibility | Direct project references |
| --- | --- | --- |
| Assortvane.Domain | Domain model and invariants | None |
| Assortvane.Application | Use cases and contracts | Domain |
| Assortvane.Infra | Persistence implementations | Application, Domain |
| Assortvane.Crosscutting.IoT | Dependency injection and shared configuration | Application, Infra |
| Assortvane.Api | HTTP host, endpoints and database configuration | Application, Infra, Crosscutting.Commons, Crosscutting.IoT |

## Domain rules

Run `dotnet test tests/Assortvane.Domain.Tests` from the repository root.

An analysis starts with one candidate and accepts up to three distinct candidate IDs. Each item copies its confirmed selection of immutable offer snapshots and keeps immutable sale terms. Later observations create new snapshots. Completion freezes the items, recorded metrics and optional recommendation. A candidate with fewer than three confirmed snapshots has insufficient data and no metrics.

Prices must be positive and costs may be zero. Rates are decimal fractions (0.15 means 15%). Commission and target margin range from 0 through 1 inclusive. Actual contribution margins may be negative.

## Application workflows

MediatR handles ListCandidates, GetOffers, CreateAnalysis and GetAnalyses. Report queries use the internal user resolved by ICurrentUser. The client selects confirmed equivalent offers by snapshot ID. The catalog supplies the prices.

The calculation uses the median confirmed price as the reference selling price. For an even sample it averages the two middle prices. Contribution equals the median multiplied by (1 - commission rate), less unit, logistics and other per-sale costs. Dividing contribution by the median gives the actual margin rate. Target margin is retained for comparison. Calculations use decimal arithmetic without display rounding.

## PostgreSQL

The API and EF Core tools share the startup configuration in Assortvane.Api. Set `SUPABASE_POOLER_CONNECTION_STRING` to a complete Npgsql connection string to override `ConnectionStrings:DefaultConnection`. ASP.NET Core can also supply the latter through `ConnectionStrings__DefaultConnection`. Keep hosted credentials outside source control.

For Supabase session pooling, use the host and project-qualified username from Connect, port 5432 and TLS. Optional `SUPABASE_EXPECT_POOLER_HOST` and `SUPABASE_EXPECT_POOLER_PORT` settings produce warnings when the destination differs. Check the logged host and port before applying migrations.

For local development, run these commands in PowerShell before launching the API from the same session.

```powershell
docker compose up -d --wait postgres
Remove-Item Env:SUPABASE_POOLER_CONNECTION_STRING -ErrorAction SilentlyContinue
$env:ConnectionStrings__DefaultConnection = "Host=127.0.0.1;Port=5433;Database=assortvane;Username=assortvane;Password=assortvane_dev"
```

For either database, run the EF tools from the solution root after selecting the target.

```powershell
dotnet tool restore
dotnet ef dbcontext info --project src/Assortvane.Infra --startup-project src/Assortvane.Api
dotnet ef database update --project src/Assortvane.Infra --startup-project src/Assortvane.Api
```

The API does not apply migrations at startup. The database enforces unique external identities by issuer and subject. Saved items reference immutable observed offers through ReviewedOffers and store their original terms and calculated metrics directly.

## HTTP API

Set `Supabase__Issuer` to `https://<project-ref>.supabase.co/auth/v1` for a project with OIDC discovery and asymmetric JWT signing keys. The API uses HTTPS discovery, validates the signature, issuer, audience and lifetime, and resolves the internal user from the issuer and subject. The default audience is `authenticated`. Override it with `Supabase__Audience`. Send a signed-in user's access token in the Authorization header using the Bearer scheme. Without issuer configuration there are no trusted signing keys.

Set `Demo__SeedAmazon=true` before startup to add three simulated Amazon candidates and their offers to a migrated demo database. This is disabled by default. One sample intentionally has insufficient data. No Amazon API calls are made.

| Method | Path | Access | Purpose |
| --- | --- | --- | --- |
| GET | /candidates | Public | List available candidates |
| GET | /candidates/{candidateId}/offers | Public | Review observed offers |
| POST | /analyses | Bearer | Save a report and return its ID and Location |
| GET | /analyses | Bearer | List the current user's reports |
| GET | /analyses/{id} | Bearer | Reopen one report, returning 404 when absent or owned by another user |

Use the IDs from the catalog for the POST body. Include only confirmed equivalent offers. An empty selection is valid and produces insufficient data.

```json
{
  "items": [{
    "candidateId": "11111111-1111-1111-1111-111111111111",
    "unitCost": 15,
    "commissionRate": 0.15,
    "logisticsCost": 4,
    "otherCosts": 1,
    "targetMargin": 0.20,
    "offerIds": []
  }]
}
```

Configure allowed frontend origins with `Cors__Development__0` and `Cors__Production__0`, adding further numbered entries as needed. Production starts with no allowed origins.

## Tests

Run `dotnet test Assortvane.slnx`. The database suites require a migrated disposable PostgreSQL database. Both integration suites use `ASSORTVANE_TEST_DATABASE`. Infrastructure tests roll back their changes. API tests use test signing keys. Use a dedicated test database because API tests write demo data and reports.
