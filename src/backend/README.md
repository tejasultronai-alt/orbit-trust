# Orbit Trust Backend

Planned backend framework: .NET 8 Web API using Clean Architecture.

Projects will be created in `src/` once the solution structure and dependency versions are confirmed:

- `Orbit.Trust.Api`
- `Orbit.Trust.Application`
- `Orbit.Trust.Domain`
- `Orbit.Trust.Infrastructure`

Expected dependency direction: `Api -> Application -> Domain`; `Infrastructure` implements interfaces defined inward. Keep domain/application independent from ASP.NET and EF Core. No `.sln` or runnable project has been generated in this folder yet.