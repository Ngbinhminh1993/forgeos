# ADR-0002: Minimal APIs instead of Controllers

## Status
Accepted (2026-12-07)

## Context
- ForgeOS is a modular monolith (ADR-0001) with 5 modules: Tenancy, Assets, Maintenance, Alerts, Finance.
- Each module must own its HTTP endpoints. The Host should only wire modules together.
- One developer, about 1 hour a day, so less boilerplate matters.
- .NET 10 Minimal APIs now have built-in validation, OpenAPI, filters and route groups.

## Decision
- Use Minimal APIs for all HTTP endpoints.
- Each module exposes one extension method, e.g. `MapAssetsEndpoints(this IEndpointRouteBuilder app)`.
- Each module uses `MapGroup("/api/<module>")` for its routes, auth and filters.
- Program.cs only calls each module's Map method. No business logic in the Host.
- Handlers stay thin: they validate input, call the module's application layer, and return results.

## Consequences
**Good**
- Less code and ceremony than Controllers.
- Clear module boundaries: each module's endpoints live inside that module.
- Slightly faster startup and lower overhead, which helps later on AWS.

**Bad**
- No built-in structure, so we must follow our own convention or Program.cs grows huge.
- Many enterprise codebases (and interviewers) still expect Controllers.
- Some older libraries and examples assume MVC.

**When to revisit**
- If the team grows and people struggle with the convention.
- If we need an MVC-only feature that Minimal APIs can't cover.

## Alternatives considered
- **Controllers (`[ApiController]`):** familiar and well documented, but more boilerplate, and controllers tend to grow into god classes. They give no extra benefit for module boundaries.
- **FastEndpoints / Carter libraries:** nice structure, but they add an extra dependency. Plain Minimal APIs are enough for now.