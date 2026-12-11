# Project 1 — CEMS Production Readiness & Operational Controls

## 1. Configuration and secret inventory

| Configuration or asset | Development source | Production owner or source | Required review |
| --- | --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | Local development config / user secrets / SQLite | Hosting secret store or approved managed identity | Target SQL DB, encrypted transport, least-privilege runtime login |
| `SeedAccounts:*` | Development-only config / user secrets | No Development seed credentials in production | Seeding strictly gated to Development |
| `ASPNETCORE_ENVIRONMENT` | Local environment / launch profile | Host deployment configuration (`Production`) | Expected error handler, HSTS, and diagnostics behavior |
| Application time-zone identifier | Approved application time-zone policy | Host configuration and policy owner | Consistent wall-clock/DST handling across servers |
| Identity application cookie | Identity cookie configuration | Application / deployment owner | `Secure` over HTTPS, `HttpOnly`, `SameSite`, lifetime/renewal |
| ASP.NET Core Data Protection key ring | Local developer profile | Protected persistent key storage & key custodian | Survives restarts and is shared across instances if scaled out |
| Proxy, TLS, ports, SQL network access | Local development host | Infrastructure / network operator | Trusted proxy sources only, TLS termination, restricted SQL ports |

## 2. Five-authority privilege matrix

| Authority | CEMS responsibility | Privileges that belong elsewhere |
| --- | --- | --- |
| Application runtime SQL principal | Execute approved EF Core / Identity queries and writes for normal requests | Server administration, schema DDL/migrations, `sysadmin` / `sa`, unrestricted `db_owner` |
| Migration / deployment SQL principal | Apply reviewed EF Core migrations during authorized releases | Everyday web request execution |
| SQL Server instance administrator / DBA | Manage SQL instance, provision logins/users, backups and restore execution | Automatic use as web application connection identity |
| Identity / security authority | Govern privileged role provisioning, account security and incident containment | Unchecked self-escalation or conflation with CEMS `Organizer`/`Administrator` roles |
| Data / privacy owner | Approve participant data access, retention, exports, disclosure and privacy escalation | Implicitly granted merely by holding database credentials |

## 3. Session cookies, Data Protection key ring, host process, and network/TLS policy

- **Data Protection key ring:** Must persist outside ephemeral container/process memory, use protected key storage/encryption at rest, be readable by the CEMS service identity, and have a documented custodian, backup, and rotation procedure so restarts or multi-instance setups do not invalidate active sessions unnecessarily.
- **Identity cookies:** Configure `HttpOnly`, `Secure` (for HTTPS environments), appropriate `SameSite`, and explicit expiration/renewal rules. Remember that role claims inside an existing cookie may require re-authentication to reflect role updates.
- **Host OS identity & network/TLS:** Run the CEMS process under a dedicated, least-privilege OS account with only required file, socket, key-ring, and log permissions. Restrict listening ports, enforce TLS in transit, and configure forwarded headers (`ForwardedHeadersOptions`) only from explicitly trusted proxies/networks (pending host confirmation in Lesson 10).

## 4. Participant and sensitive data inventory

| Data or association | Used for | Ordinary authorized audience | Exposure and retention question |
| --- | --- | --- | --- |
| `ApplicationUser.DisplayName` and `Email` | Account profile, authentication, contact, registration roster | Account owner; authorized Organizer roster; relevant Admin user workflows | Ensure logs, error pages, screenshots, and exports do not leak emails/names |
| Identity role membership and login state | Authorization and account governance | Server authorization/Identity and authorized role admins | Who audits role grants/removals and diagnoses failed logins? |
| `Event.OrganizerId` | Ownership and foreign-Event authorization checks | Server authorization and approved management views | Avoid exposing internal IDs unnecessarily in public/error outputs |
| `Registration` user–Event link and timestamp | Active registration, capacity check, and `My Registrations` | Participant (own rows) and authorized Organizer oversight | Confirm institutional retention/archival policy after Events conclude |
| Administrator role-management actions | Privilege assignment (`GrantOrganizer` / `RemoveOrganizer`) | Authorized Administrators and security/incident reviewers | Review self-grants and role changes; note `Organizer AND (owner OR Admin)` roster rule |
| SQL backups, diagnostics, and evidence files | Recovery, troubleshooting, and verification | Designated operators/reviewers | Encrypt backups, restrict access, redact test/ticket artifacts, enforce retention |

## 5. Operational control register

| Control ID | Owner | Environment and artifact | Check / observation | Status | Decision or next action |
| --- | --- | --- | --- | --- | --- |
| `OPS-ACCOUNT` | Application maintainer | `Program.cs`, `AccountController`, Identity options, HTTP tests | Rate limiter (`account-post`) & Identity lockout policy review | NOT VERIFIED | Verify allowed/429/replenished HTTP flow and document lockout decision |
| `OPS-HTTP-LOG` | Application / host operator | `AddHttpLogging` / `UseHttpLogging`, `HttpLoggingMiddleware` category | Metadata-only logging (`Method`, `Path`, `StatusCode`, `Duration`) & redaction check | NOT VERIFIED | Verify GET/429/500 logs exclude secrets/bodies/rosters; confirm host sink/retention in Lesson 10 |
| `OPS-PRIV` | Deployment operator / DBA | SQL runtime vs migration principals, privilege matrix | Scoped runtime vs migration permissions check | NOT VERIFIED | Confirm separate runtime and migration credentials/identities for target host |
| `OPS-SECRETS` | Host security owner | Secret store, Data Protection key ring, cookie & proxy config | Key persistence across restart, TLS/headers, secret custody | NOT VERIFIED | Complete host/key-ring/proxy verification in Lesson 10 |
| `OPS-DATA` | Data / privacy owner | Data inventory, `ILogger` security events, negative-disclosure check | Bounded security events without roster/secret leakage | NOT VERIFIED | Verify structured security logs, negative redaction check, and retention policy |
| `OPS-SUPPLY` | Release maintainer | .NET SDK `10.0.404`, NuGet audit, `lesson-09` (`9b8c0783b6a2b41380d08da9210cdf4c8474bfbc`), `artifacts/CampusEvents-Release.tar` (`5da44a680c518128361879b272dba97ac5c391bad26dd5d7c7694171f9f7d865`), CI workflow | NuGet `--vulnerable --include-transitive` flagged `Moderate` advisory `GHSA-47j5-f64q-w7xc` on `Microsoft.AspNetCore.Identity.EntityFrameworkCore` `10.0.13` (direct in `CampusEvents`, transitive in `CampusEvents.Tests`) and `Microsoft.Extensions.Identity.Core` `10.0.13` (transitive in `CampusEvents.Tests`). `git ls-files` confirmed no secrets, local `.db`, or `bin/`/`obj/`/`artifacts/` tracked; `artifacts/` added to `.gitignore`. Release package built and SHA-256 recorded. | PARTIAL (CI workflow pending) | Create `.github/workflows/cems-ci.yml`, verify CI run, and evaluate patched `10.0.x` Identity package upgrade |
| `OPS-RECOVERY` | DBA / backup / security owner | `docs/Operations-SOP.md`, `docs/Recovery-and-Incident-Response.md` | SOP (`Approve`, `Preflight`, `Change`, `Verify`, `Respond`) and outage/incident playbook created with release commit `9b8c0783b6a2b41380d08da9210cdf4c8474bfbc` and SHA-256 `5da44a680c518128361879b272dba97ac5c391bad26dd5d7c7694171f9f7d865`. | PARTIAL (rehearsal & RPO/RTO sign-off pending) | Confirm RPO/RTO targets and run isolated restore rehearsal / tabletop in Lesson 10 (`AC-012`) |