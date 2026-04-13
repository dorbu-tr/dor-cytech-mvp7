# Implementation Plan: User Profile Lookup

**Branch**: `001-user-profile-lookup` | **Date**: 2026-04-13 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-user-profile-lookup/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/commands/plan.md` for the execution workflow.

## Summary

Deliver a **read-only** user profile API: **`GET /api/v1/user/{id}/profile`** returning `displayName`, `email`, and `phone` (`phone` JSON `null` when absent). The endpoint is **intentionally unauthenticated** (FR-003) with generic validation on opaque `{id}`, clear **404** when unknown, **400**-class for invalid `{id}`, and a **dependency-failure** outcome when the authoritative upstream is unavailable (no stale success cache in MVP). Implementation follows Clean Architecture: provider interface + REST provider in Infrastructure, application service with **MonitorWrapper** on async methods, single request DTO per controller action with validation, component tests for all paths, system tests written only.

Upstream contract: **discover and bind** the internal user/profile HTTP API during implementation using **API Discovery MCP**; CCM holds base URLs, timeouts, and resilience settings.

## Technical Context

**Language/Version**: C# / .NET 8.0  
**Primary Dependencies**: eToro Infrastructure NuGets (CCM, Monitoring.Mvc, Logging, Metrics, REST provider stack); see checklist below.  
**Storage**: **None in-service for MVP** — no local DB, no success-returning cache for profile payloads (NFR-002). Optional in-memory diagnostics only if introduced later with spec change.  
**Testing**: NUnit 4.x, Moq, Shouldly (per team constitution).  
**Target Platform**: Linux container (Kubernetes / AKS).  
**Project Type**: ASP.NET Core Web API (layered Clean Architecture).  
**Performance Goals**: **p95 latency under 250ms** for successful lookups under nominal conditions (NFR-001); measure server-side from request acceptance through response; expose metrics for latency and upstream errors.  
**Constraints**: No API-level rate limiting required for MVP (spec); platform/edge controls may still apply. No successful profile body on upstream outage (FR-007).  
**Scale/Scope**: Read-heavy, single GET surface; concurrency handled by horizontal pod scaling (exact replica/autoscaling from deployment config when charts exist).

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- [x] Plan before code principle verified
- [x] Bottom-up layering order defined (Interfaces → Domain → Infrastructure → Application → Api)
- [x] Quality gates defined for each phase (component tests only - NOT system tests)
- [x] Testing plan includes Component tests (run) and System tests (write only - DO NOT run locally)
- [x] External dependencies verification defined (contract, auth to upstream, mock, component tests, health)
- [x] Logging discipline established (structured logging; `[SensitiveData]` for any logged identifiers; no raw email/phone in log templates)
- [x] Infrastructure NuGets checklist reviewed
- [x] API Discovery to run for internal profile source before coding (MCP / team process)
- [x] Monitoring wrapper usage planned for all public async application service methods
- [x] Class size limits acknowledged (~200 lines max)
- [x] **Controller Method Pattern (Section XI)**: Controllers use single request object, binding on DTO properties only

## Security Review Gate

*GATE: The CyTech HLD is generated automatically at the end of `/speckit.plan`. Must resolve before `/speckit.tasks`.*

### Service Security Profile (must be filled by the developer)

- **Data Classification**: **Confidential** (email and phone are customer PII; display name may accompany PII context — treat aggregate exposure as Confidential per security-review data table)
- **Service Type**: **Stateless** (no persistence layer for profile data in this service for MVP)
- **Target Cluster**: **BE (21)** — per Q1=Other, Q2=NO (not STS client-facing pattern), Q3=NO, Q4=NO; align with `cluster-deployment` skill. *If DevOps standards require Front (31) for public ingress, update after review.*
- **eToroDB Access**: **No**
- **PII Handling**: **Read-only** — fields: `displayName`, `email`, `phone` (returned to caller; not persisted in this service for MVP)
- **Sensitive Dependencies**: **Internal user/profile HTTP API** (exact service name and data sensitivity to be confirmed via API Discovery and architecture review)
- **Authentication Model**: **None** for `GET /api/v1/user/{id}/profile` only (explicit product/spec requirement FR-003); all other endpoints remain STS or API-key per team defaults
- **External-Facing Endpoints**: **Yes** — `GET /api/v1/user/{id}/profile` exposes PII-class fields **without caller authentication** — requires **explicit security / product approval** tracked outside this repo (`[NEEDS INPUT: formal waiver or risk acceptance reference]`)
- **PCI Scope**: **No**

### Security Validation Checklist

- [x] Data classification declared and justified
- [x] Cluster placement matches service type (per `cluster-deployment` skill) — declared BE (21)
- [x] Authentication documented: public endpoint exception explicit; private endpoints auth unchanged
- [x] PII handling inventory completed (read-only return path; logging minimized and masked)
- [x] Dependency sensitivity assessment completed (pending upstream API Discovery details)
- [x] Service type qualification identified (Stateless)
- [x] Security review verdict: **Manual review** (Confidential PII + unauthenticated access per FR-003 — cannot auto-approve under standard ruleset; not an implementation oversight)

<!-- TEAM-SPECIFIC: START -->
## Infrastructure NuGets Checklist

| NuGet Package | Required | MCP Checked | Notes |
|--------------|----------|-------------|-------|
| `eToro.Infrastructure.CentralConfigurationManager` | ✅ Yes | [ ] | CCM configuration |
| `eToro.Infrastructure.Monitoring.Mvc` | ✅ Yes | [ ] | Monitoring, health endpoints |
| `eToro.Infrastructure.Logging` | ✅ Yes | [ ] | Structured logging |
| `eToro.Infrastructure.Metrics` | ✅ Yes | [ ] | Metrics and KPIs |
| `eToro.Infrastructure.Providers.Rest.Mvc` | ✅ Yes | [ ] | PolicyRestProviderBase profile upstream |
| `eToro.Infrastructure.Caching` | [ ] | [ ] | Not for MVP profile success path |
| `eToro.Infrastructure.Static.Caching` | [ ] | [ ] | Not for MVP profile success path |
| `eToro.Infrastructure.Auth.Sts` | ✅ Yes | [ ] | Other routes / bootstrap; public route excluded |
| `eToro.Infrastructure.Auth.Sts.Mvc` | ✅ Yes | [ ] | MVC STS integration |
| `eToro.Infrastructure.ExternalUserIds` | [ ] | [ ] | Only if `{id}` maps to encrypted ID handling — TBD |
| `eToro.Infrastructure.Messaging.ServiceBus` | [ ] | [ ] | — |
| `eToro.Infrastructure.Messaging.RabbitMq` | [ ] | [ ] | — |
| `eToro.Infrastructure.Providers.DocumentDb.Cosmos` | [ ] | [ ] | — |
| `eToro.Infrastructure.SubAccounts` | [ ] | [ ] | — |
| `eToro.Infrastructure.Tests.Component` | ✅ Yes | [ ] | Component test infrastructure |
| `eToro.Infrastructure.Tests.System` | ✅ Yes | [ ] | System test infrastructure |
<!-- TEAM-SPECIFIC: END -->

## API Discovery Checklist

| Internal Service | Discovery Status | Provider Created | Health Check | Mock Provider |
|-----------------|------------------|------------------|--------------|---------------|
| Authoritative user/profile HTTP API (name TBD) | [ ] Discovered | [ ] | [ ] | [ ] |

## Project Structure

### Documentation (this feature)

```text
specs/001-user-profile-lookup/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
├── cytech.plan.md       # CyTech HLD (/speckit.plan command)
├── security-review.md   # Security summary (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command)
```

### Source Code (eToro C# Standard Layout)

```text
dor-ctyech-mvp7.Api.sln
├── dor-ctyech-mvp7.Api/                    # 1 - User Interface
│   ├── Bootstrap/
│   │   ├── Program.cs
│   │   └── Startup.cs
│   ├── Controllers/
│   ├── Dto/
│   │   ├── Requests/         # e.g. GetUserProfileRequest with [FromRoute] on properties
│   │   ├── Responses/
│   │   └── Data/
│   ├── Extensions/
│   ├── Constants/
│   ├── Enumerations/
│   ├── Exceptions/
│   └── appsettings.json
├── dor-ctyech-mvp7.Application/
│   ├── Services/
│   ├── Dto/Parameters/       # GetUserProfileParameters
│   ├── Dto/Results/          # GetUserProfileResult + profile data DTO
│   └── ...
├── dor-ctyech-mvp7.Domain/
│   └── Enumerations/         # Only if domain enums needed
├── dor-ctyech-mvp7.Infrastructure/
│   ├── Providers/Interfaces/ # IUserProfileApiProvider (name TBD)
│   ├── Providers/Concrete/     # REST provider to upstream
│   └── ...
├── dor-ctyech-mvp7.Tests.Component/
└── dor-ctyech-mvp7.Tests.System/
```

## Phase Breakdown

### Phase 0: Planning & Research
- [x] FR/NFR specification complete (spec.md + clarifications)
- [x] Architecture plan approved (this document)
- [ ] API Discovery MCP queries executed for upstream profile API
- [ ] Infra NuGets MCP documentation reviewed for any new packages

### Phase 1: Interfaces / Contracts
- [ ] Provider interface + DTOs for upstream request/response (provider folder per API name)
- [ ] Application parameters/results for `GetUserProfile`
- [ ] Error outcomes aligned with API contract (validation, not found, dependency failure)

### Phase 2: Domain Layer
- [ ] Enumerations/constants only as needed (e.g. error codes stay in Api per template)

### Phase 3: Infrastructure Layer
- [ ] `IUserProfileApiProvider` implementation using `PolicyRestProviderBase`
- [ ] CCM keys for upstream URL, timeouts, circuit breaker
- [ ] Health command registration via provider registration pattern

### Phase 4: Application Layer (BL)
- [ ] `IUserProfileService` / implementation with **MonitorWrapper** on public async methods
- [ ] Map upstream to `GetUserProfileResult`; throw/map application exceptions for not-found and dependency failures
- [ ] No caching of successful profile reads for MVP

### Phase 5: Api Layer (Facade)
- [ ] `UserController` (or `UsersController`) — **single** `GetUserProfileRequest` with route `{id}` on properties
- [ ] **No** `[Authentication]` on this action only; document in Swagger (business perspective: public directory-style read)
- [ ] `Validate()` for `{id}` generic rules; `Internalize()` / `Externalize()`
- [ ] Swagger XML + `ProducesResponseType` for 200/400/404/503 (or mapped failure codes per team)

### Phase 6: Testing
- [ ] Component tests: success, not found, invalid id, upstream unavailable
- [ ] System tests written (CI only)
- [ ] `dotnet test --filter "Category=ComponentTests"` green

## Complexity Tracking

> **Constitution exceptions requiring explicit justification**

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Public GET without `[Authentication]` / `[AdminActionFilter]` (team default) | FR-003 and NFR-005 require an unauthenticated read for MVP | STS or API-key would violate the approved spec |
| Confidential PII returned without caller auth | Explicit product/spec decision; legal/compliance outside code | Omitting PII would violate FR-002 |

## Logging & observability (plan-level)

- **R1 / A6**: Do not log raw `email`, `phone`, or full `displayName` in info/debug templates; use hashes/masked tokens for correlation if identifiers are logged; structured fields only as approved.
- **FR-006 / R10**: Error responses without stack traces or internal hostnames; generic dependency failure message for callers.
- **NFR-004**: Metrics for request count, latency p50/p95, upstream error rate, circuit breaker state.
