# Data Model: User Profile Lookup

**Feature**: `001-user-profile-lookup`  
**Date**: 2026-04-13

## Logical entities

### User profile (API read model)

| Field | Type | Required on success | Validation / notes |
|-------|------|---------------------|-------------------|
| `id` | string (opaque) | N/A (path input) | Generic path rules: non-empty, max length, allowed charset (implementation constants). Not interpreted as numeric-only for MVP. |
| `displayName` | string | Yes | Returned on 200; never omitted on success. |
| `email` | string | Yes | Returned on 200. |
| `phone` | string or null | Yes (key present) | JSON `null` when no phone on file; never omit key on success. |

**Relationships**: Logical link to canonical user record in upstream directory; this service does not own a database table for MVP.

## HTTP semantics

| Condition | HTTP outcome | Body |
|-----------|--------------|------|
| Valid `{id}`, user exists | 200 | Profile object with three fields |
| Valid `{id}`, user missing | 404 | Error contract (stable code/message per API layer) |
| Invalid `{id}` (fails generic validation) | 400 | Error contract, distinct from 404 |
| Upstream unavailable / timeout / breaker open | 503 (or team-standard dependency code) | Documented error; **not** success profile |

## State transitions

Read-only: no entity state machine in this service.

## Upstream (provider) mapping

Implementation maps upstream DTO fields → application `UserProfileData` (or equivalent) → API response. Field names may differ in provider DTOs; mapping lives in Infrastructure/Application boundaries only.
