# Security Review: User Profile Lookup

**Feature**: `001-user-profile-lookup`  
**Date**: 2026-04-13  
**Plan**: [plan.md](./plan.md) · **Spec**: [spec.md](./spec.md)

## Verdict

**Manual Review**

This design **cannot** meet standard **auto-approve** rules: it returns **Confidential**-class PII (email, phone) from an **unauthenticated** endpoint (FR-003). That is an explicit product choice documented in the spec and plan, not an accidental omission. **Implementation may proceed** only with **security / product sign-off** and a recorded **risk acceptance or waiver** reference.

---

## Summary

The service adds **`GET /api/v1/user/{id}/profile`** returning `displayName`, `email`, and `phone`. There is **no** caller authentication for this route in MVP. Data is **read-only** from an internal upstream HTTP API (exact service TBD via API Discovery). **No** eToroDB in this service for MVP; **no** successful responses served from stale cache when upstream is down (FR-007).

Logging and error handling are planned to **avoid** raw PII and internal details in logs and responses (A6 / R1 / R10). **Cluster** target is **BE (21)** per the standard questionnaire (Other domain, not STS client-facing, no DB in-service).

---

## Authentication

- **Public route**: Single GET is intentionally **without** STS or API key, per **FR-003** and **NFR-005** (constitution exception for this resource only).
- **Other routes** (if any): Must follow team defaults (`[Authentication]` or `[AdminActionFilter]` as appropriate).
- **Gap**: Formal **waiver or approval record** for public PII read — **`[NEEDS INPUT: waiver / risk acceptance ID]`**.

---

## Data And Logging

- **Classification**: Treat as **Confidential** / PII for email and phone.
- **Storage**: No profile persistence in this service for MVP (read-through only).
- **Logging**: Plan commits to structured logging with **no** raw email/phone in log templates; use masking/hashing for any identifier logging. **Sourcetype** and **retention** are **`[NEEDS INPUT]`** (platform defaults).

---

## Dependency Scope

- **Upstream**: Internal authoritative profile **HTTP** API — name, network path, and auth model **`[NEEDS INPUT]`** (API Discovery MCP + architecture review).
- **Third-party**: None planned for MVP.

---

## Cluster Placement

- **Declared**: **BE (subnet 21)** — consistent with **Other** domain, **not** STS client-facing (Q2 = NO), **no** direct eToroDB (Q3 = NO), **no** other DB in this service (Q4 = NO).
- **Repo**: No `.github/config.yaml` or Helm `values*.yaml` found — **exact cluster names per environment** are **`[NEEDS INPUT]`** from DevOps/pipeline.
- If org policy requires **Front (31)** for any internet-exposed route, **reconcile** with DevOps — not inferable from this repo alone.

---

## Remaining HLD Inputs

| Item | Status |
|------|--------|
| Security / product **waiver** for unauthenticated PII | `[NEEDS INPUT]` |
| **API Discovery** result (upstream API id, OpenAPI, auth) | `[NEEDS INPUT]` |
| **PROD/INT/STG** cluster names and regions | `[NEEDS INPUT]` |
| **CPU/memory** requests/limits, **replica** min/max | `[NEEDS INPUT]` |
| **Log sourcetype** / retention | `[NEEDS INPUT]` |
| **Owning R&D team** | `[NEEDS INPUT]` |
| **Architecture diagram** link | `[NEEDS INPUT]` |

---

## Recommendation

1. **Security architect / product**: Review and **approve or reject** the intentional **unauthenticated PII** exposure; attach reference into **plan** and **CyTech** materials.
2. **Complete API Discovery** for the profile upstream before implementation locks.
3. **DevOps**: Confirm **AKS cluster** assignments and **ingress** posture when Helm/charts are added to the repo.
4. After waiver + Discovery: re-run CyTech if material facts change.

**Reject** is **not** recommended solely because code does not exist yet. **Reject** would apply if the team **cannot** obtain approval for FR-003 as stated and must change the security model (e.g. add authentication).
