# CEMS Lesson 7 — Working Traceability Evidence

Date: 2026-12-10
Branch / commit: lesson-07 (pending commit)
Application target: net10.0
Database environment: Linux (SQLite configured for Development; no SQL Server / LocalDB test endpoint configured on this machine; automated SQL Server tests NOT EXECUTED)
Automated results: NOT EXECUTED (no SQL Server / LocalDB endpoint in Linux)
Manual / build observations: dotnet build ./CampusEvents.slnx succeeded on Linux; AddParticipantRegistrations migration generated and applied; Registration model, EventDetailsViewModel, RegistrationService, RegistrationsController, Mine.cshtml, navigation, and Registration-aware Organizer Edit/Delete rules implemented

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-003`; `FR-REG-001`–`FR-REG-005`; `BR-REG-001`–`BR-REG-004` | `Registration`, `ApplicationDbContext` unique/restrict mapping, `AddParticipantRegistrations` migration, `RegistrationService`, `RegistrationsController.Register` | Build succeeded & migration applied; duplicate protection, availability/capacity checks, and antiforgery/auth guards in place | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `UC-004`; `FR-REG-006`–`FR-REG-008`; `BR-REG-005`–`BR-REG-006` | `RegistrationsController.Mine`, `RegistrationsController.Cancel`, `Mine.cshtml`, derived counts | Build succeeded; owner-scoped query and start-time check before cancellation | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `FR-SRH-004`; `FR-SRH-008` | `EventDetailsViewModel`, `EventsController.Details`, `Details.cshtml` | Build succeeded; shows live current/remaining capacity, user registration status, and Cancelled notice | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `FR-EVT-011`; `BR-EVT-008` | `EventsController.DeleteConfirmed` with `LoadOwnedEventForUpdateAsync` and registration existence check | Build succeeded; blocks Draft deletion when current Registrations exist | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `FR-EVT-004`; `FR-EVT-006`; `BR-EVT-009` | `EventsController.Edit` (`POST`) with `LoadOwnedEventForUpdateAsync` and capacity floor check | Build succeeded; rejects Published Capacity lower than current registration count | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `NFR-REL-001`–`NFR-REL-003`; `AC-005`; `AC-009` | Transactional event-row locking (`UPDLOCK, HOLDLOCK`), unique index `(UserId, EventId)`, `DeleteBehavior.Restrict` | Build succeeded & schema verified in migration output | `PARTIAL` | Automated SQL Server tests NOT EXECUTED in Linux |
| `AC-004` | Participant `Register`, `Mine`, `Cancel`, and navigation/styling | Build succeeded; UI flows wired for authenticated users | `IMPLEMENTED—UNVERIFIED` | Automated SQL Server tests NOT EXECUTED in Linux |
| `AC-010` | Solution build and schema migration on `lesson-07` | `dotnet build ./CampusEvents.slnx` succeeded | `PARTIAL` | Automated SQL Server tests NOT EXECUTED in Linux |
| `FR-ACC-006` | `[Authorize]` on `RegistrationsController` and role/ownership checks on `EventsController` | Build succeeded | `PARTIAL` | Automated SQL Server tests NOT EXECUTED in Linux |
