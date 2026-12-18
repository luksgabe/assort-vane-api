# AssortVane backend

The solution targets .NET 10. Install the .NET 10 SDK and run these commands from the repository root.

```sh
dotnet build Assortvane.slnx
dotnet run --project src/Assortvane.Api --no-build --launch-profile http
```

Open [the development OpenAPI document](http://localhost:5019/openapi/v1.json) to verify startup. The initial architecture has no business endpoints and requires no database. Press Ctrl+C to stop the API.

## Projects under src

| Project | Responsibility | Direct project references |
| --- | --- | --- |
| Assortvane.Domain | Domain model and invariants | None |
| Assortvane.Application | Use cases and contracts | Domain |
| Assortvane.Infra | Persistence implementations | Application, Domain |
| Assortvane.Crosscutting.IoT | Dependency injection and shared configuration | Application, Infra |
| Assortvane.Api | HTTP host and endpoints | Application, Crosscutting.IoT |
