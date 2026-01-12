# VentaDirecta — Development README (updated)

Summary
- API: http://localhost:5000 (Swagger)
- Blazor: http://localhost:5001
- RabbitMQ UI: http://localhost:15672 (user: appuser / pass: StrongPass123! if using docker-compose provided)
- SQL Server: localhost:1433 (sa / Password123!)

Quick start
1. Build & run:
   docker compose up --build -d

2. Apply migrations (if needed manually):
   dotnet tool install --global dotnet-ef --version 8.0.0
   dotnet ef database update --project VentaDirecta.Infrastructure --startup-project VentaDirecta.Api

3. Sample file:
   - `sample-sellers.xlsx` (CSV format) is in the repo root. Use the Blazor UI -> Bulk upload to test.

Notes and verification
- Check RabbitMQ queues in management UI: `seller-import`, `seller-import-retry-1`, `seller-import-retry-2`, `seller-import-retry-3`, `seller-import-dlq`.
- Worker uses TTL-based retry queues (5s, 30s, 120s) and moves message to DLQ after 3 attempts.
- Unique email constraint enforced by DB; Worker treats unique-violation as idempotent success.
- Audit fields: Sellers table includes CreatedBy/UpdatedBy (nullable). Extend later to populate actor.
- To regenerate migrations: use EF CLI as shown.

Improvements / future work
- Replace CSV sample with real .xlsx binary if required.
- Populate CreatedBy/UpdatedBy using authentication context.
- Add integration tests and stronger validations.
- Implement delayed-message plugin for more flexible backoff.

Tools used
- I used GitHub Copilot & ChatGPT to help implement patterns and refactor; documented here as required by challenge.

