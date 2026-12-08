# Campus Events Management System (CEMS) — Traceability Matrix

## Lesson 2 — Relational Data and the Public Event Catalog

**Environment & Execution Notes:**
- OS: Linux (no LocalDB / no SQL Server test endpoint configured on this machine).
- Automated SQL Server tests: `NOT EXECUTED` (SQL Server test environment unavailable in Linux).

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001 | `EventsController.Index`, `Details`; Events Razor Views | Catalog and Details browser scenarios | PARTIAL | Public catalog and Details retrieval are implemented. Remaining acceptance behavior: search, Category filtering, pagination, and registration availability. |
| FR-SRH-001 / BR-EVT-005 | `EventsController.Index`; `Views/Events/Index.cshtml` | Migrated SQL Server catalog test (`NOT EXECUTED`); public-list browser observation | IMPLEMENTED—UNVERIFIED | Public catalog query uses Published/upcoming predicate; SQL Server test not executed on Linux. |
| FR-SRH-002 | `EventsController.Index` | Ordering assertion (`NOT EXECUTED`) and visible chronological order | IMPLEMENTED—UNVERIFIED | Chronological order and ID tie-breaker are implemented. |
| FR-SRH-003 | `EventsController.Details`; `Views/Events/Details.cshtml` | Manual Published Details check; automated Draft/missing-ID 404 test (`NOT EXECUTED`) | IMPLEMENTED—UNVERIFIED | Details and controlled missing-resource response are implemented. |
| FR-SRH-004 | `Views/Events/Details.cshtml` | Displayed Event fields and configured capacity | PARTIAL | Current availability requires the active-registration count. |
| FR-SRH-008 | Published-only `Details` query | Direct-link Cancelled Event scenario | DEFERRED | Remaining acceptance behavior: direct Details access to previously Published Cancelled Events with their cancelled status visible. |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | `ApplicationDbContext`; `InitialCemsCatalog` migration | Applied-schema check-constraint and FK inspection; invalid-write test (`NOT EXECUTED`) | IMPLEMENTED—UNVERIFIED | Date, capacity, and Category constraints are mapped in the initial migration. |
| BR-CAT-001 | Category relational mapping | Category-name uniqueness scenario | DEFERRED | Remaining acceptance behavior: case-insensitive Category-name uniqueness. |
| BR-CAT-002 | Event–Category restricted-delete mapping | Migration FK inspection; rejected-delete test (`NOT EXECUTED`) | IMPLEMENTED—UNVERIFIED | Restricted Category deletion is configured. |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration and 404 handling; `Views/Events`; `wwwroot/css/site.css` | Safe-config review, keyboard/focus inspection, error-page observation, and viewport checks | PARTIAL | Security, accessibility, and responsive behavior require environment-specific observations. |
| NFR-PER-001–002 | Composed public query in `EventsController.Index` | Generated SQL and executed database-command logs | PARTIAL | Eligibility is evaluated in SQL, but result count remains unbounded in this lesson. |
| AC-001 / AC-005 / AC-008–011 / AC-013 | Relational models, queries, migrations, tests, and setup workflow | Build/restart observations; automated SQL Server tests (`NOT EXECUTED`) | PARTIAL | Record requirements individually as related workflows and checks are completed. |

**Evidence context:** `dotnet build` succeeded; automated SQL Server tests in `tests/CampusEvents.Tests` were marked `NOT EXECUTED` due to no SQL Server endpoint in Linux.
