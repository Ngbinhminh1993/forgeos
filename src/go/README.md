# Go services (telemetry and edge)
Phase 2. One Go module, several binaries.
- cmd/edge-agent : device simulator / edge gateway (MQTT publisher)
- cmd/ingestion : MQTT subscriber, validation, batch COPY into PostgreSQL
- internal/ : shared packages (mqtt, telemetry, db via pgx/sqlc)
- migrations/ : golang-migrate files for the telemetry schema only
