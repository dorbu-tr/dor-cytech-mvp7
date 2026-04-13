# Feature Specification: User Profile Lookup

**Feature Branch**: `001-user-profile-lookup`
**Created**: 2026-04-13
**Status**: Draft
**Input**: User description: "A fast user profile lookup service. Exposes GET /api/v1/user/{id}/profile returning the user's display name, email, and phone number. No authentication required."

**Constitution Reference**: `.specify/memory/constitution.md` + `.specify/memory/constitution-team.md`

## Clarifications

### Session 2026-04-13

- Q: When a user has no phone on file, how MUST the API represent `phone` in a successful response? → A: JSON `null` for `phone`; the success payload MUST always include `displayName`, `email`, and `phone` keys.
- Q: What validation MUST apply to `{id}` before a profile lookup? → A: `{id}` is opaque; only generic path-segment rules apply (e.g. length, charset, URL/path safety). Unknown user after passing those rules → not-found. Additional format-specific rules may be added in planning.
- Q: For this unauthenticated endpoint, what is the minimum requirement for rate limiting / abuse protection in MVP? → A: No mandatory rate limiting; MVP does not require API-level throttling or per-caller limits.
- Q: When the authoritative profile source is unavailable or cannot answer, what MUST the service do? → A: MUST return a documented error/outcome (not a successful profile body); MUST NOT return success from stale/cached reads in MVP unless a future spec explicitly allows it.
- Q: What quantitative latency requirement should the spec set for profile reads (MVP)? → A: **p95 under 250ms** for successful lookups under nominal conditions (server-side; measurement boundary per planning/monitoring).

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Retrieve profile by user identifier (Priority: P1)

A caller needs to obtain a person’s display name, email address, and phone number when they know that person’s stable user identifier, without signing in or presenting credentials.

**Why this priority**: This is the core value: fast, simple read access to the three profile fields for known users.

**Independent Test**: Can be validated end-to-end by requesting the documented read-only address with a valid user identifier and confirming the three fields are returned as expected.

**Acceptance Scenarios**:

1. **Given** a user exists for a supplied identifier, **When** a caller requests that user’s profile, **Then** the response includes that user’s display name, email, and phone number.
2. **Given** a successful response, **When** the caller inspects the payload, **Then** each of the three fields is present in a predictable shape suitable for downstream use (`phone` is JSON `null` when no phone is on file, per Assumptions).

**Component Test Scenarios**:

- Test case: Valid identifier, profile present → Expected: success outcome, payload contains display name, email, and phone fields.
- Test case: Valid identifier, profile missing → Expected: not-found outcome with stable error contract.
- Test case: Authoritative source unavailable → Expected: documented dependency/error outcome (not success, not indistinguishable from not-found).

**System Test Scenarios**:

- Test case: Integration environment, known test user → Expected: real response matches expected display name, email, and phone for that user.

---

### User Story 2 - Predictable outcomes when no profile exists (Priority: P2)

Callers need a clear, consistent result when the identifier does not match any profile so integrations can branch without guessing.

**Why this priority**: Prevents silent failures and supports reliable automation; secondary to the happy path but required for production-grade use.

**Independent Test**: Can be validated by requesting a non-existent identifier and asserting the documented not-found behavior without relying on Story 1 data setup beyond “no such record.”

**Acceptance Scenarios**:

1. **Given** no profile exists for the supplied identifier, **When** a caller requests the profile, **Then** the service returns a single, documented not-found outcome (not an ambiguous empty success).
2. **Given** `{id}` fails generic path-segment validation (or other rules documented for this service), **When** a caller requests the profile, **Then** the service returns a documented validation outcome that distinguishes invalid input from “not found.”

**Component Test Scenarios**:

- Test case: Unknown identifier → Expected: not-found outcome per contract.
- Test case: Malformed identifier (fails generic path rules) → Expected: validation outcome per contract.

**System Test Scenarios**:

- Test case: Non-existent identifier in integration environment → Expected: not-found outcome consistent with component behavior.

---

### Edge Cases

- Identifier passes generic path rules but no user exists → not-found outcome (Story 2).
- Identifier fails generic path-segment rules (length, charset, etc.) → documented validation outcome (not not-found).
- Profile exists but phone is missing or not permitted to be returned → `phone` is JSON `null` (field still present).
- High concurrent read volume → service remains responsive; degradation behavior (e.g., throttling) defined in technical design if needed.
- Authoritative profile source temporarily unavailable → documented error outcome per FR-007 (not a successful profile payload, not silent wrong data); health/metrics reflect dependency failure per NFR-002 and NFR-004.

## Assumptions

- **User identifier**: The `{id}` path segment is **opaque** to callers and matches how internal systems refer to the user semantically. The service validates only **generic path-segment constraints** (e.g. maximum length, allowed characters for URL/path safety); it does **not** require a domain-specific pattern (e.g. numeric-only) unless explicitly added later in planning. An `{id}` that passes generic validation but does not match any user yields **not-found**.
- **Phone representation**: If a user has no phone on file, the API still exposes a `phone` field with JSON `null` as the value; empty string and omission are not used for this case.
- **Public access**: Exposing display name, email, and phone without authentication is an explicit product decision; privacy, compliance, and operational controls (monitoring, data minimization in logs) are handled in non-functional requirements and technical design. **MVP does not require service-enforced rate limiting**; platform or edge controls may still apply separately.
- **Data source**: Profile data is sourced from the organization’s authoritative user or directory store; the exact upstream is named and contracted during planning (see External Dependencies).

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The service MUST expose a single read-only operation to obtain a user’s profile using a path-shaped resource address of the form `/api/v1/user/{id}/profile` where `{id}` is the user identifier.
- **FR-002**: For an existing user, the successful response MUST include `displayName`, `email`, and `phone` as distinct properties. `displayName` and `email` MUST be strings. `phone` MUST be a string when a number is on file, or JSON `null` when no phone is on file.
- **FR-003**: The operation MUST NOT require callers to authenticate (no credentials or tokens required for access).
- **FR-004**: When no profile exists for the given identifier, the service MUST return a documented not-found outcome distinguishable from success.
- **FR-005**: When `{id}` fails the service’s generic path-segment validation (and any additional rules documented for this feature), the service MUST return a documented validation outcome distinguishable from not-found.
- **FR-006**: Responses MUST not leak internal stack traces or sensitive implementation details to callers.
- **FR-007**: When the authoritative profile source is unavailable or cannot complete the lookup, the service MUST return a documented dependency-failure outcome distinguishable from success, validation failure, and (where applicable) not-found. For MVP, the service MUST NOT return a successful profile response based solely on stale or cached data; introducing cached success responses requires a future spec revision.

### Non-Functional Requirements

- **NFR-001**: Performance: Under nominal operating conditions, successful profile lookups MUST meet **p95 latency under 250ms** (server-side handling from request acceptance through response; exact measurement points and dashboards are defined in planning). Stricter or additional targets (e.g. p99) may be added in planning.
- **NFR-002**: Reliability: The service MUST satisfy FR-007 when the backing source is unavailable. Stale-read or cache-aside **success** paths for profile data are **out of scope for MVP**. Operators MUST be able to detect dependency outages via health and metrics (see NFR-004).
- **NFR-003**: Security & privacy: Even without caller authentication, the service MUST apply organization-appropriate controls (e.g., anomaly detection where applicable, minimal sensitive data in operational logs, and alignment with data-handling policies for email and phone). **MVP does not require** API-level rate limiting or throttling; abuse posture may rely on observability (NFR-004) and platform/edge controls outside this spec.
- **NFR-004**: Observability: Operations MUST be measurable (health, key metrics, structured logging) so support teams can detect abuse and outages without logging unnecessary PII.
- **NFR-005**: Maintainability: Implementation MUST follow the project constitution (layering, tests, monitoring discipline) with an explicit exception note for authentication: this endpoint is intentionally public, superseding the default “authenticated client endpoint” checklist item for this resource only.

### Key Entities *(include if feature involves data)*

- **User profile (read model)**: The subset of a person’s data needed for this feature: stable user identifier (opaque path segment, subject to generic validation); display name and email (strings); phone (string or JSON `null`). Logical link to the canonical user record elsewhere in the organization.

## External Dependencies

### Internal eToro Services (Use API Discovery MCP)

| Service | API Discovery Status | Contract Defined | Auth Method | Timeout | Retry Policy |
|---------|---------------------|------------------|-------------|---------|--------------|
| Authoritative user / profile source (TBD in planning) | [ ] Discovered | [ ] | Per upstream | TBD in planning | TBD in planning |

### External Services

| Service | Contract Defined | Auth Method | Timeout | Retry Policy | Health Check |
|---------|------------------|-------------|---------|--------------|--------------|
| — | — | — | — | — | — |

<!-- TEAM-SPECIFIC: START - Replace this section with your team's required library packages -->
## Infrastructure NuGets Required

| NuGet Package | Required | MCP Documentation Reviewed |
|--------------|----------|---------------------------|
| `eToro.Infrastructure.CentralConfigurationManager` | ✅ | [ ] |
| `eToro.Infrastructure.Monitoring.Mvc` | ✅ | [ ] |
| `eToro.Infrastructure.Logging` | ✅ | [ ] |
| `eToro.Infrastructure.Metrics` | ✅ | [ ] |
| `eToro.Infrastructure.Tests.Component` | ✅ | [ ] |
| `eToro.Infrastructure.Tests.System` | ✅ | [ ] |
| As needed for chosen profile source integration | [ ] | [ ] |
<!-- TEAM-SPECIFIC: END -->

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: For a valid, existing user identifier, at least **95%** of lookup attempts complete successfully with all three profile fields present per the agreed contract, under nominal operating conditions.
- **SC-002**: For a non-existent user identifier, **100%** of lookup attempts return the documented not-found outcome (no false success with empty identity data).
- **SC-003**: Representative callers (e.g., QA or pilot integrators) report that results arrive **without noticeable delay** for interactive workflows in pilot usage—qualitatively verified alongside **NFR-001** (p95 under 250ms).
- **SC-004**: Automated regression tests cover the happy path, not-found path, invalid-input path, and dependency-unavailable path (FR-007) at least at the level required by the project constitution before release.

### Constitution Compliance Checklist

- [ ] All phases completed in order (Interfaces → Domain → Infrastructure → Application → Api)
- [ ] Monitoring wrapper on all public async service methods
- [ ] Class sizes < 200 lines
- [ ] **Controller Method Pattern (Section XI)**: Single request object per method, NO `[FromQuery]`/`[FromRoute]`/`[FromBody]` on method params
- [ ] **Authentication**: Auth attribute on client-facing endpoints **except** where this spec explicitly requires a public endpoint (`/api/v1/user/{id}/profile`); document exception in API security review
- [ ] Request DTOs have `Validate()` method, binding attributes on **properties**
- [ ] **Request Validation Error Pattern**: ErrorCode enum + ErrorMessageConsts + RequestValidationException
- [ ] Validation uses `string.Format(ErrorMessageConsts.X, nameof(Property))` - NO hard-coded messages
- [ ] **Request Default Values Pattern**: NO hardcoded defaults in DTOs - defaults MUST come from ConfigurationProvider
- [ ] Application services use `Normalize*()` methods to apply defaults from configuration
- [ ] `Internalize()`/`Externalize()` extension methods for request/response conversion
- [ ] Component tests implemented and passing
- [ ] System tests implemented (written only - DO NOT run locally, CI/CD handles execution)
- [ ] External dependencies have contracts + mocks + health checks
- [ ] Logging cleaned for production
