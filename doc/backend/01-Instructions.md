# AssortVane Backend Implementation

Work in the existing AssortVane repository. Start by inspecting the current solution, project files, installed SDK, package conventions, README, and any applicable `AGENTS.md` files. Extend the existing project in place. Preserve existing user changes and reuse what already fits the requirements.

Implement the backend in the stages below. **On the first run, complete Stage 1 only.** At the end of each stage, run the relevant checks, summarize the files and decisions, and stop. Continue with the next stage only when I ask for it.

## Engineering standards

- Use English for all identifiers, comments, documentation, and user-facing text introduced by this work.
- Apply Clean Architecture, pragmatic DDD, basic CQRS with MediatR, SOLID, and Clean Code throughout the solution.
- **Each class and each method must have one clear responsibility.** Use descriptive names, explicit dependencies, and focused methods. Extract abstractions when they have a concrete responsibility.
- **Never use `sealed` on any class you create, including `sealed record` declarations.**
- Use MediatR `IRequest` and `IRequestHandler` for commands and queries. Keep CQRS limited to request/response flows. Event handlers, MediatR notifications, event buses, and event sourcing are outside this scope.
- Keep domain behavior inside the domain model. Use constructors, factories, and behavior methods to enforce invariants. Expose read-only collections and restrict setters where needed.

## Solution structure and dependencies

Use these project names. Keep the requested `IoT` suffix exactly as written.

| Project                       | Responsibility                                                                                                                                                                                    |
| ----------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Assortvane.Domain`           | Rich domain entities, value objects where useful, and domain invariants. No dependency on other solution projects.                                                                                |
| `Assortvane.Application`      | Commands, queries, handlers, business validation, application interfaces, immutable request/response DTOs, and MediatR and AutoMapper configuration. Depends on Domain.                           |
| `Assortvane.Infra`            | EF Core, PostgreSQL, the `DbContext`, entity mappings, migrations, and persistence implementations. Depends on Application and Domain as needed.                                                  |
| `Assortvane.Crosscutting.IoT` | Dependency injection composition, typed options registration through `IOptions<T>`, and other shared configuration with a concrete use. Calls the registrations exposed by Application and Infra. |
| `Assortvane.Api`              | HTTP endpoints, request validation middleware, and API-specific configuration. Uses Application contracts and delegates DI composition to Crosscutting.                                           |

Organize `Domain` and `Application` by feature. For an application feature such as `Products`, use `Commands`, `Commands/Validations`, `Queries`, `Requests`, `Responses`, and `Maps` as each becomes necessary. Apply the same pattern to `Analyses` and `Identity`. Create folders as their contents are implemented.

## Domain model

All entities must inherit from a generic base entity such as `Entity<TId>`. Put the identifier and genuinely shared properties or behavior in the base class. Use domain-specific fields, such as observation time, on the relevant entity.

| Entity                | Initial responsibilities                                                                                                                                                                                                                |
| --------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `ProductCandidate`    | Represents a product a seller is considering. Holds name, marketplace, category, and optional ASIN or EAN. The pilot uses Amazon.                                                                                                       |
| `MarketOfferSnapshot` | Records an observed competing offer for a candidate. Holds title, optional seller and source URL, optional ASIN, listed price, and observation time. A later observation creates a new snapshot.                                        |
| `Analysis`            | Owns one to three distinct `AnalysisItem` instances and belongs to an internal user. Stores creation time and the final recommendation when available. Capture the provider and model when a recommendation comes from an LLM.          |
| `AnalysisItem`        | Captures a candidate's unit cost, commission rate, logistics cost, other per-sale costs, and target margin. Preserves the offer selections and calculated metrics used in that report. Manage changes through the `Analysis` aggregate. |
| `User`                | Represents the application-owned user identity. Reports reference this internal ID.                                                                                                                                                     |
| `AuthIdentity`        | Links a user to an external identity using the issuer and subject pair. Enforce uniqueness of the pair in persistence.                                                                                                                  |

Use `decimal` for money and rates. Define one explicit percentage convention. Preserve historical report inputs and results so a saved analysis can be reopened with the same figures after market prices or supplier quotes change.

## Application and API rules

- Define request and response DTOs as immutable `record` types.
- Use AutoMapper **only** for request DTO to command and query result to response DTO. Define feature profiles and AutoMapper registration in `Assortvane.Application`. Construct domain entities explicitly through their constructors, factories, or behavior methods.
- Keep MediatR registration in `Assortvane.Application`.
- Place use-case business validation under each feature's `Commands/Validations` and enforce it before a command changes state. Keep rules that must always hold in the domain model.
- Add API middleware for transport-level request validation, such as required JSON bodies and malformed JSON for endpoints that expect them. Return consistent HTTP 400 Problem Details. Keep request bodies available to endpoint binding. Business rules belong in Application and Domain.
- Create three separate `static` extension classes in dedicated API folders for dependency injection, CORS, and Swagger. Invoke all three from `Program.cs`. The API DI extension must call the registration exposed by `Assortvane.Crosscutting.IoT`.
- Configure separate Development and Production CORS policies with origins supplied by configuration. Enable Swagger and its UI in Development, with explicit configuration to enable them in Production.

## Implementation stages

### Stage 1 — Establish the architecture

Inspect the repository, create or adapt the five projects, and wire only the project references required by the architecture. Ensure the solution builds and the API starts locally. Preserve any existing frontend. Document the project layout and local build and run commands.

### Stage 2 — Implement the domain model

Implement the six entities, their relationships, and behavior that enforces the invariants. Build the rich `Analysis` aggregate and its item lifecycle. Define how an analysis preserves its inputs and results. Verify key rules, including one to three distinct candidates and valid money and rate ranges.

### Stage 3 — Implement Application and CQRS

Add the commands, queries, handlers, immutable DTOs, feature validations, and the approved AutoMapper mappings. Implement the initial workflows: list candidates, retrieve their offers, create an analysis from reviewed offers and supplied costs, and retrieve saved analyses for the current user. Calculate market price statistics and contribution margin in C#. Report insufficient data when fewer than three equivalent offers are confirmed.

### Stage 4 — Implement persistence and cross-cutting composition

Add PostgreSQL persistence in `Assortvane.Infra`, with a dedicated `DbContext` class and a separate database registration extension. Put one `IEntityTypeConfiguration<T>` per entity in a dedicated mappings folder and configure mappings with Fluent API. Add migrations, foreign keys, and the unique identity constraint. Wire Application and Infra registrations through `Assortvane.Crosscutting.IoT`. Use configuration and local secret mechanisms for credentials. Verify migrations against an available development database and report any checks that could not run.

### Stage 5 — Expose and verify the API

Add thin HTTP endpoints, request validation middleware, and the dedicated DI, CORS, and Swagger extensions. Connect authenticated identity resolution to the internal user ID and scope analysis reads and writes to that user. Use the configured Supabase Auth integration when credentials are available. Verify that a user can create and reopen an analysis, another user cannot access it, and invalid requests return consistent errors. Use simulated Amazon data for the public demo.

At every stage, favor readable code and small, verifiable changes. In your closing summary, list what was implemented, the checks that ran, and any assumptions or unresolved issues.
