# Feature Specification: User Profile Lookup

**Feature Branch**: `001-user-profile-lookup`
**Created**: 2026-04-13
**Status**: Draft
**Input**: User description: "A fast user profile lookup service. Exposes GET /api/v1/user/{id}/profile returning the user's display name, email, and phone number. No authentication required."

**Constitution Reference**: `.specify/memory/constitution.md` + `.specify/memory/constitution-team.md`

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Retrieve profile by user identifier (Priority: P1)

A caller needs to obtain a person’s display name, email address, and phone number when they know that person’s stable user identifier, without signing in or presenting credentials.

**Why this priority**: This is the core value: fast, simple read access to the three profile fields for known users.

**Independent Test**: Can be validated end-to-end by requesting the documented read-only address with a valid user identifier and confirming the three fields are returned as expected.

**Acceptance Scenarios**:

1. **Given** a user exists for a supplied identifier, **When** a caller requests that user’s profile, **Then** the response includes that user’s display name, email, and phone number.
2. **Given** a successful response, **When** the caller inspects the payload, **Then** each of the three fields is present in a predictable shape suitable for downstream use (including empty or absent phone when not on file, per Assumptions).

**Component Test Scenarios**:

- Test case: Valid identifier, profile present → Expected: success outcome, payload contains display name, email, and phone fields.
- Test case: Valid identifier, profile missing → Expected: not-found outcome with stable error contract.

**System Test Scenarios**:

- Test case: Integration environment, known test user → Expected: real response matches expected display name, email, and phone for that user.

---

### User Story 2 - Predictable outcomes when no profile exists (Priority: P2)

Callers need a clear, consistent result when the identifier does not match any profile so integrations can branch without guessing.

**Why this priority**: Prevents silent failures and supports reliable automation; secondary to the happy path but required for production-grade use.

**Independent Test**: Can be validated by requesting a non-existent identifier and asserting the documented not-found behavior without relying on Story 1 data setup beyond “no such record.”

**Acceptance Scenarios**:

1. **Given** no profile exists for the supplied identifier, **When** a caller requests the profile, **Then** the service returns a single, documented not-found outcome (not an ambiguous empty success).
2. **Given** the identifier is not in an acceptable form, **When** a caller requests the profile, **Then** the service returns a documented validation outcome that distinguishes invalid input from “not found” where feasible.

**Component Test Scenarios**:

- Test case: Unknown identifier → Expected: not-found outcome per contract.
- Test case: Malformed identifier (if validation applies) → Expected: validation outcome per contract.

**System Test Scenarios**:

- Test case: Non-existent identifier in integration environment → Expected: not-found outcome consistent with component behavior.

---

### Edge Cases

- Identifier valid in format but unknown in the system → not-found outcome (Story 2).
- Identifier malformed or out of allowed set → validation error where validation is in scope.
- Profile exists but phone is missing or not permitted to be returned → phone field follows agreed representation (empty string, null, or omission) documented in Assumptions.
- High concurrent read volume → service remains responsive; degradation behavior (e.g., throttling) defined in technical design if needed.
- Downstream source temporarily unavailable → caller-visible error or health signaling per reliability NFR, not silent wrong data.

## Assumptions

- **User identifier**: The `{id}` segment identifies the user in the same way other internal systems already use for that user (opaque to callers; format and validation rules finalized in planning).
- **Phone representation**: If a user has no phone on file, the API still exposes a phone field using a single agreed convention (e.g., empty value or omission) chosen in planning and applied consistently.
- **Public access**: Exposing display name, email, and phone without authentication is an explicit product decision; privacy, compliance, and abuse controls (rate limits, monitoring, data minimization in logs) are handled in non-functional requirements and technical design, not left implicit.
- **Data source**: Profile data is sourced from the organization’s authoritative user or directory store; the exact upstream is named and contracted during planning (see External Dependencies).

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The service MUST expose a single read-only operation to obtain a user’s profile using a path-shaped resource address of the form `/api/v1/user/{id}/profile` where `{id}` is the user identifier.
- **FR-002**: For an existing user, the successful response MUST include the user’s display name, email address, and phone number as distinct fields.
- **FR-003**: The operation MUST NOT require callers to authenticate (no credentials or tokens required for access).
- **FR-004**: When no profile exists for the given identifier, the service MUST return a documented not-found outcome distinguishable from success.
- **FR-005**: When the identifier fails validation rules agreed in planning, the service MUST return a documented validation outcome.
- **FR-006**: Responses MUST not leak internal stack traces or sensitive implementation details to callers.

### Non-Functional Requirements

- **NFR-001**: Performance: Under nominal operating conditions, profile reads MUST complete quickly enough for interactive use; exact percentile targets (e.g., p95) are set during technical planning to match the “fast” requirement.
- **NFR-002**: Reliability: The service SHOULD avoid returning stale success when the backing source is known to be unavailable; behavior (error vs. cached read) is defined in planning.
- **NFR-003**: Security & privacy: Even without caller authentication, the service MUST apply organization-appropriate controls (e.g., rate limiting, anomaly detection, minimal sensitive data in operational logs, and alignment with data-handling policies for email and phone).
- **NFR-004**: Observability: Operations MUST be measurable (health, key metrics, structured logging) so support teams can detect abuse and outages without logging unnecessary PII.
- **NFR-005**: Maintainability: Implementation MUST follow the project constitution (layering, tests, monitoring discipline) with an explicit exception note for authentication: this endpoint is intentionally public, superseding the default “authenticated client endpoint” checklist item for this resource only.

### Key Entities *(include if feature involves data)*

- **User profile (read model)**: The subset of a person’s data needed for this feature: stable user identifier (input), display name, email, phone (outputs). Logical link to the canonical user record elsewhere in the organization.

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
- **SC-003**: Representative callers (e.g., QA or pilot integrators) report that results arrive **without noticeable delay** for interactive workflows in pilot usage—qualitatively verified alongside the quantitative performance targets in NFR-001.
- **SC-004**: Automated regression tests cover the happy path, not-found path, and invalid-input path at least at the level required by the project constitution before release.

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
