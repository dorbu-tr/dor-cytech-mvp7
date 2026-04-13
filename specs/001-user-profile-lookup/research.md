# Phase 0 Research: User Profile Lookup

**Feature**: `001-user-profile-lookup`  
**Date**: 2026-04-13

## 1. Authoritative profile data source

**Decision**: Integrate via a dedicated REST provider to an **internal authoritative user / profile API** selected during implementation using **API Discovery MCP** (and team network approval). The spec table names this dependency as TBD; planning treats it as a single upstream HTTP dependency with CCM-driven base URL, timeouts, and Polly resilience.

**Rationale**: FR-007 requires clear failure when the source is unavailable; the template’s `PolicyRestProviderBase` pattern matches non-cached MVP reads. No direct database access in this service keeps cluster placement and security scope simpler.

**Alternatives considered**:

- **Direct eToroDB / MSSQL repository** — Rejected for MVP: spec positions the service as read-through to an organization directory; adds DB credentials, Cluster 11 consideration, and operational burden beyond the current spec.
- **Cosmos / cache-aside with success on stale data** — Rejected: spec explicitly forbids stale/cached success responses for MVP (FR-007, NFR-002).

## 2. Public unauthenticated endpoint vs team auth defaults

**Decision**: Implement **one** GET route **without** `[Authentication]` or `[AdminActionFilter]`, documented as an intentional exception in API docs, security profile, and CyTech materials. All other existing or future routes remain STS- or API-key–protected per constitution-team.

**Rationale**: FR-003 and spec clarifications require no credentials. NFR-005 explicitly allows superseding the default authenticated checklist for this resource only.

**Alternatives considered**:

- **Optional STS** — Rejected: contradicts FR-003 for MVP.
- **API key only** — Rejected: contradicts “no authentication required” for callers.

## 3. Identifier validation (opaque `{id}`)

**Decision**: Validate `{id}` with **generic path-segment rules** only for MVP: max length, allowed character set (e.g. URL-safe), non-empty; exact limits sourced from `FieldsMaxLength` / configuration constants in implementation.

**Rationale**: Spec says opaque ID; distinguishes invalid input (400-class) from unknown user (404).

**Alternatives considered**:

- **Strict numeric-only GCID** — Deferred until a future spec adds a domain-specific format.

## 4. Rate limiting

**Decision**: **No service-enforced throttling** for MVP per spec. Document reliance on platform ingress/WAF and observability (NFR-003, NFR-004).

**Rationale**: Matches clarified non-functional requirements.

## 5. Performance target

**Decision**: Design and measure **p95 < 250ms** server-side for successful lookups (NFR-001), with latency metrics and tracing at the application monitor wrapper; upstream SLA treated as separate dependency risk.

**Rationale**: Spec sets quantitative bar; aligns with SLO-style monitoring.

## 6. Cluster placement (planning)

**Decision**: **Backend cluster (21)** per `cluster-deployment` / security-review questionnaires: domain **Other**, **not** STS client-facing in the “Front” sense (Q2 = NO), no direct eToroDB (Q3 = NO), no other DB in this service (Q4 = NO).

**Rationale**: Unauthenticated HTTP API is still classified as backend in the questionnaire; no DB pushes to Front (31).

**Alternatives considered**:

- **Front (31)** — Possible if org policy maps “internet-exposed public routes” to Front ingress only; **repository has no `.github/config.yaml` or Helm charts** to confirm. Declared placement should be **validated with DevOps** if standards differ.

## 7. NuGet / packages

**Decision**: Core stack unchanged (CCM, Monitoring.Mvc, Logging, Metrics, Tests). Add **`eToro.Infrastructure.Providers.Rest.Mvc`** (or equivalent team REST package already pulled transitively—confirm in `.csproj` during implementation) for the profile upstream provider.

**Rationale**: REST integration with circuit breaker and health commands per constitution.
