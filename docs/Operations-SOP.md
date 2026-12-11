# CampusEvents — Deployment Standard Operating Procedure (SOP)

## Scope and release metadata

- **Target application:** CampusEvents (`src/CampusEvents/CampusEvents.csproj`)
- **Release commit:** `9b8c0783b6a2b41380d08da9210cdf4c8474bfbc`
- **Release artifact:** `CampusEvents-Release.tar`
- **Artifact SHA-256:** `5da44a680c518128361879b272dba97ac5c391bad26dd5d7c7694171f9f7d865`
- **Note:** Live deployment and smoke verification belong to Lesson 10 (`AC-012`). Do not run production migrations or use `EnsureCreated` / database drops without explicit approval.

## Deployment stages

| Stage | Operator action | Required handoff information |
| --- | --- | --- |
| **Approve** | Confirm change owner, reviewer, target environment, and deployment window | Approved change record, source commit SHA, artifact path, and verified SHA-256 checksum |
| **Preflight** | Verify target SQL Server identity, pending/applied EF Core migrations, protected host settings/secrets, Data Protection key storage, runtime OS/SQL principal separation, and recent verified backup/recovery point | Confirmed target DB/server name, migration head, secret/key custody checklist, backup point, and named recovery owner |
| **Change** | Apply reviewed EF Core migrations using the dedicated migration principal; promote the immutable Release artifact and configure `ASPNETCORE_ENVIRONMENT=Production` and `ConnectionStrings:DefaultConnection` | Executed migration command/output, promoted artifact SHA-256 match, and host configuration confirmation |
| **Verify** | Start the application, verify `/Home/Error` (HTTP 500 without leak on fault) and `/Account/*` throttling behavior, exercise public browse/10-25-50 paging, Participant registration/cancellation, Organizer lifecycle/roster, and Administrator oversight/roles/categories, and confirm persistence across refresh/restart | Smoke-test checklist results, applied migration ID, correlation/trace IDs, and observed HTTP statuses |
| **Respond** | If migration, startup, or smoke verification fails, execute rollback/redeploy/recovery or escalate according to severity and data state | Failure trigger, responsible operator/owner, preserved redacted logs/evidence, and rollback or recovery decision |

## Rollback vs. data recovery rule

- **Application rollback:** Redeploy the previously approved Release artifact/commit when the issue is limited to application code or configuration and the database schema/data remain compatible.
- **Database recovery:** A binary rollback does **not** undo data loss or a destructive schema change. Follow `docs/Recovery-and-Incident-Response.md` with the DBA/backup operator when schema or registration/identity data requires restoration.