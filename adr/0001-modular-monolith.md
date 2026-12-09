# ADR-0001: Use a modular monolith

## Status
Accepted (2026-12-06)

## Context
- (Why we need to decide: team size, time, budget, number of modules)
- Self-funded AWS, so cost must stay low.

## Decision
- Build one .NET 10 app with separate modules. Each module owns its own tables and talks to other modules only through public interfaces or events.
- Telemetry goes in a separate Go service, because it handles high-volume data.
- No microservices for the business core yet.

## Consequences
- Good: one app to build, test, deploy and debug. Low cost. Fast to change.
- Bad: everything deploys together, and keeping the modules separate needs discipline. 
- When to revisit: if one module needs to scale on its own, or a team grows around it, split it into a service.