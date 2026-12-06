# ForgeOS

Digital Transformation Platform (Industrial IoT, smart manufacturing, asset management, FinTech, AI) on AWS.
Monorepo layout; it can be pushed to GitHub as-is when the repository exists.

```
forgeos/
├── docs/                 Architecture, roadmap, ADRs, runbooks, interview prep
├── src/
│   ├── dotnet/           .NET 10 modular monolith: Tenancy, Assets, Maintenance, Finance, Alerts
│   ├── go/               Edge agent + telemetry ingestion
│   ├── python/           AI service: anomaly detection, RAG assistant
│   └── contracts/        Event and API contracts shared across languages
├── web/portal/           Angular portal
├── deploy/local/         Docker Compose for local-first development ($0)
├── infra/terraform/      AWS infrastructure (Phase 4)
├── .github/workflows/    CI/CD with OIDC
├── scripts/              Developer helpers
└── tests/e2e/            Cross-service scenarios
```

Each folder's README says what belongs there and which phase fills it.
Language rule: .NET = business rules and money, Go = data pipes, Python = intelligence, TypeScript = UI only.
