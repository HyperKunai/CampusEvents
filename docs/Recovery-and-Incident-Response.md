# CampusEvents — Outage Recovery Runbook and Security Incident Playbook

## Part A: Outage and recovery runbook

### Symptoms covered
- HTTP 500 / unexpected application fault
- Lost or failed SQL Server connection
- EF Core migration mismatch (`__EFMigrationsHistory` out of sync with model/code)
- Event catalog (`/Events`) or dependent workflows unavailable

### Non-destructive initial diagnosis
1. **Service & artifact check:** Confirm process status, `ASPNETCORE_ENVIRONMENT`, and the deployed commit / artifact SHA-256 against the release record.
2. **Configuration & secret presence check:** Confirm required keys (`ConnectionStrings:DefaultConnection`, Data Protection key location, time-zone setting) exist in protected host configuration without printing secret values.
3. **Log inspection (redacted):** Inspect restricted application/HTTP/error logs using the correlation/trace ID (`RequestId` / `TraceIdentifier`), verifying no passwords, cookies, connection strings, or participant rosters are exposed.
4. **Database identity & migration check:** Under least-privilege diagnostic/DBA access, verify target server/database identity and inspect `__EFMigrationsHistory` vs. expected migrations.

### Escalation and recovery objectives
- **Escalation owners:** Application maintainer (app/runtime), DBA / infrastructure operator (SQL instance, network, backups/restore), Data/privacy owner (restored/sensitive records).
- **RPO (Recovery Point Objective):** `<record approved RPO or owner pending approval>`.
- **RTO (Recovery Time Objective):** `<record approved RTO or owner pending approval>`.

### Controlled database restore sequence
1. Coordinate with the DBA/host operator and stop conflicting writes/deployments to the affected target.
2. Restore an authorized backup to an **isolated/separate database** first (never overwrite production blindly).
3. Validate restored data and schema integrity:
   - Sample `Events` rows and statuses/dates
   - Active `Registrations` counts against Event capacity
   - `AspNetUsers` / `AspNetUserRoles` (`Organizer`, `Administrator`)
   - `Categories` and foreign-key relationships
   - `__EFMigrationsHistory` state
4. After validation and approval, promote/point the verified database target, restart CEMS, and run smoke checks. Treat all restored data as sensitive.

---

## Part B: Security incident playbook — Privileged account misuse

### Scenario
An `Administrator` account grants itself the `Organizer` role and then accesses the registration roster of an `Event` owned by another `Organizer` (leveraging the `Organizer AND (owner OR Administrator)` read exception).

### Response steps
1. **Detection & triage:** Identify the actor user ID, target user ID, target `EventId`, UTC timestamp, and request/trace ID from structured security logs (`OrganizerGrant` / roster access) without copying full participant lists or secrets into tickets.
2. **Containment:** Coordinate with the Identity/security authority and application/host operator to revoke the unauthorized `Organizer` role (or disable/contain the affected account) and invalidate active sessions/cookies if compromise or credential exposure is suspected.
3. **Evidence preservation:** Preserve immutable/restricted logs, trace IDs, and relevant change records under controlled operator access; keep raw participant emails/names out of general tickets and chat logs.
4. **Investigation & role governance review:** Determine whether the role grant was authorized, check other role/user changes, and evaluate whether independent approval / external identity governance / credential rotation is required.
5. **Privacy escalation:** Escalate to the **Data / privacy owner** to assess potential unauthorized viewing of participant contact data (`DisplayName`, `Email`, `Registration`) and follow approved institutional notification/retention rules.
6. **Recovery & lessons learned:** Restore least-privilege access, verify normal/authorized workflows after re-authentication, and document root cause and follow-up controls in `docs/Production-Readiness.md`.

---

## Rehearsal / tabletop record

- **Mode:** `<Isolated DB restore rehearsal or tabletop>`
- **Environment & date:** `<record date and isolated environment>`
- **Participants / owners:** `<Application operator, DBA, Security/Identity owner, Privacy owner>`
- **Observations & next actions:** `<record findings, RPO/RTO checks, and follow-ups>`