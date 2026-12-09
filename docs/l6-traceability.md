# CEMS Lesson 6 — Working Traceability Evidence

Date: 2026-12-09
Branch / commit: lesson-06 (pending commit)
Application target: net10.0
Database environment: Linux (no LocalDB / no SQL Server test endpoint configured on this machine; automated SQL Server HTTP/DB tests NOT EXECUTED)
Automated results: NOT EXECUTED (no SQL Server test endpoint in Linux)
Manual / build observations: dotnet build succeeded on Linux; Publish, Cancel, Delete confirmation/POST, Published/Draft Edit, Cancelled Details notice, TempData feedback, and lifecycle-aware Manage view implemented

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-005`, `FR-EVT-007`, `BR-EVT-002` | `EventsController.Publish`, Manage POST form, injected `TimeProvider` | Build succeeded; guards role, ownership, Draft state, and future start (`StartDateTime > now`) | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `FR-EVT-008`, `BR-EVT-005`, `FR-SRH-001–002`, `FR-SRH-009` | Inherited Index `search/categoryId/page/pageSize` query | Build succeeded; public Index preserves Published/upcoming filter, search, Category, and 10/25/50 pagination | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `FR-EVT-009`, `BR-EVT-006` | `EventsController.Cancel`, Manage POST form, injected `TimeProvider` | Build succeeded; guards role, ownership, Published state, and start strictly in the future | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `FR-EVT-010`, `FR-SRH-008`, `BR-EVT-007` | Persisted `Cancelled` status; `Details` allows Published/Cancelled with cancellation notice | Build succeeded; Cancelled remains excluded from public Index and cannot be republished | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `FR-EVT-011`, `BR-EVT-008` | `Delete` confirmation GET, `Delete.cshtml`, `DeleteConfirmed` POST | Build succeeded; GET is read-only and POST re-checks owner and Draft status | `PARTIAL` | Automated SQL Server tests NOT EXECUTED; registration count check tracked as `PARTIAL` |
| `FR-EVT-004`, `FR-EVT-006`, `BR-EVT-009–010` | `Edit` GET/POST for Draft and Published; `Edit.cshtml`; Cancelled refusal | Build succeeded; server-controlled owner/status and full input/Category validation | `PARTIAL` | Automated SQL Server tests NOT EXECUTED; current-registration capacity floor tracked as `PARTIAL` |
| `FR-EVT-005`, `FR-ACC-006`, `BR-AUT-001–002`, `BR-AUT-004` | Owned Manage and per-action `[Authorize(Roles = RoleNames.Organizer)]` + owner checks | Build succeeded; scoped by authenticated Organizer ID | `PARTIAL` | Automated SQL Server tests NOT EXECUTED; Participant/Admin flows belong to later lessons |
| `NFR-SEC-001`, `NFR-SEC-003` | Role/ownership guards and `[ValidateAntiForgeryToken]` on mutation POSTs | Build succeeded; antiforgery and authorization enforced on POST commands | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `NFR-USA-003–004`, `NFR-ACC-001–003` | `Delete.cshtml` confirmation, `TempData` `StatusMessage`/`ErrorMessage`, `site.css` | Build succeeded; semantic roles (`status`/`alert`), keyboard focus styles, and confirmation controls | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `NFR-REL-001–002`, `AC-003`, `AC-005`, `AC-009–010` | Guarded mutations, persisted Event state, build verification | Build succeeded on `lesson-06` | `PARTIAL` | Automated SQL Server tests NOT EXECUTED in Linux |
