# .NET 10 modular monolith (business core)
Phase 0-2. One deployable host; one project per bounded context.
- ForgeOS.Host/ : ASP.NET Core entry point, auth, OpenTelemetry, SignalR hub
- ForgeOS.SharedKernel/ : base types (Entity, ValueObject, Result), tenant context
- Modules/Tenancy, Modules/Assets, Modules/Maintenance, Modules/Finance, Modules/Alerts : Domain, Application, Infrastructure per module
- tests/ : xUnit unit tests + Testcontainers integration tests
Rule: modules talk through public contracts or events, never each other's tables.
