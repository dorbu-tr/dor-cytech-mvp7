# CyTech HLD

## Final Verdict

**Manual Review**

**Rationale**: The plan and spec intentionally expose **Confidential**-class PII (email, phone) via an **unauthenticated** GET (FR-003). That combination cannot meet standard **auto-approve** criteria (see Section 5.2: A1 fails Public/Internal; R4 is **NOT EVALUATED** pending explicit **product/security waiver** reference). Cluster placement (**BE / 21**) matches the `cluster-deployment` questionnaire (Other domain, not STS client-facing, no DB in this service). **Not** a **Reject** solely for missing implementation — gaps are governance and upstream API Discovery details.

**Required before or during implementation** (non-blocking for plan artifact, blocking for production launch as determined by security):

1. Attach **`[NEEDS INPUT: security / product waiver or risk acceptance ID]`** for public PII read.
2. Complete **API Discovery** for the authoritative profile HTTP API (name, auth, sensitivity).
3. Confirm **DevOps** placement if public ingress policy differs from BE (21).

---

## Service Metadata

| Field | Value |
|-------|-------|
| **Service Name** (mandatory) | `dor-ctyech-mvp7` |
| **Service Repository** (mandatory) | `https://github.com/dorbu-tr/dor-cytech-mvp7.git` |
| **Domain** (mandatory) | Other (Infrastructure / platform API) |
| **Owner (R&D team)** (mandatory) | `[NEEDS INPUT: owning R&D team]` |
| **Author** (mandatory) | Feature plan (`/speckit.plan`) |
| **Target Environments** (mandatory) | `[x]` QA  `[x]` INT  `[x]` STG  `[ ]` DEMO  `[ ]` REAL  `[x]` PROD |
| **Main Technology** (mandatory) | .NET 8 (C#) |
| **Service Type** (mandatory) | API |

---

## 1. Architecture Overview

**Reviewers: IT, Security, SRE**

### 1.1 Service Classification (mandatory)

| Field | Value |
|-------|-------|
| Classification | public-facing HTTP (unauthenticated read; PII in response) |
| AKS Service | Yes |

### 1.2 System Diagram (mandatory)

Link to draw.io / Confluence diagram: `[NEEDS INPUT: diagram link when available]`

**Dependency map (text)**:

1. **Internet / ingress** → **dor-ctyech-mvp7** (AKS, BE cluster per plan) → **internal user/profile HTTP API** (authoritative source, TBD via API Discovery).
2. **Configuration**: CCM / KeyVault / Etcd for non-secret and secret config (team pattern).
3. **Observability**: Monitoring.Mvc health + metrics + structured logs (no raw PII in logs per plan).

### 1.3 External Dependencies

| Dependency | Type | Purpose |
|-----------|------|---------|
| Authoritative user/profile HTTP API | Internal REST | Source of display name, email, phone |
| Azure Key Vault / CCM / Etcd | Configuration | URLs, secrets, resilience settings |
| (Optional) Azure Monitor / Splunk sink | Observability | Logs and metrics — sourcetype per platform |

---

## 2. Deployment

**Reviewers: DevOps, SRE**

| Field | Value |
|-------|-------|
| **Platform** | AKS |
| **Health Endpoint** (mandatory) | `/healthcheck` (eToro Monitoring.Mvc pattern; confirm in running service) |
| **High Availability Required** (mandatory) | Yes |

### 2.1 Cluster Assignments

Repository does **not** contain `.github/config.yaml` or `charts/values*.yaml` at plan time. Planned placement from `plan.md` + `cluster-deployment` skill:

| Environment | Cluster |
|------------|---------|
| QA | `[NEEDS INPUT: confirm cluster name from pipeline]` |
| INT | `[NEEDS INPUT: confirm cluster name from pipeline]` |
| STG | `[NEEDS INPUT: confirm cluster name from pipeline]` |
| PROD | **BE (subnet 21)** — e.g. `prod-aks-ne21`, `prod-aks-we21`, `prod-aks-eu21` per region rollout `[NEEDS INPUT: exact assignment]` |

**Evidence note**: Target **BE (21)** for domain **Other**, Q2 = NO (not STS client-facing), Q3 = NO, Q4 = NO.

---

## 3. Scalability & Reliability

**Reviewer: SRE**

### 3.1 Autoscaling (HPA)

| Resource | Request | Limit |
|----------|---------|-------|
| **CPU** (mandatory) | `[NEEDS INPUT]` | `[NEEDS INPUT]` |
| **Memory** (mandatory) | `[NEEDS INPUT]` | `[NEEDS INPUT]` |

*Chart values not present in repo; align with team defaults when Helm is added.*

### 3.2 Replica Configuration

| Field | Value |
|-------|-------|
| **Min Replicas** (mandatory) | `[NEEDS INPUT: suggest ≥2 for HA]` |
| **Max Replicas** (mandatory) | `[NEEDS INPUT]` |

> **Validation Rule**: Min replicas must be > 1. If set to 1, provide justification:
>
> Justification (if min = 1): N/A — prefer ≥2 when chart exists.

### 3.3 Multi-Region

| Field | Value |
|-------|-------|
| **Supported Regions** (mandatory) | `[NEEDS INPUT: typically NE + WE for cluster 21]` |

> **Validation Rule**: Must support > 1 region. If single region, provide justification:
>
> Justification (if single region): `[NEEDS INPUT]`

---

## 4. Dependencies / Network

**Reviewers: IT, Security, SRE**

### 4.1 Network Rules

| # | Source (exact Azure name) | Destination (exact Azure name) | Protocol / Port | Environments | Security Architect Approval |
|---|--------------------------|-------------------------------|----------------|-------------|---------------------------|
| 1 | `dor-ctyech-mvp7` workload (AKS BE) | `[NEEDS INPUT: upstream API hostname / private endpoint]` | HTTPS / 443 | INT, STG, PROD | `[NEEDS INPUT]` |
| 2 | Ingress / clients | `dor-ctyech-mvp7` service | HTTPS / 443 | Per env | Platform standard |

---

## 5. Security

**Reviewer: Security**

### 5.1 Data Classification (mandatory)

| # | Field | Value | Result | Rule Applied | Evidence |
|---|-------|-------|--------|-------------|----------|
| D1 | **Third-Party Interaction** | No | PASS | No external vendor API in MVP | plan.md |
| D2 | **Third-Party Due Diligence Approved** (if D1=Yes) | N/A | N/A | D1 = No | — |
| D3 | **Customer / User Identifiers** | Yes — opaque `id` path segment | PASS | Spec | spec.md |
| D4 | **Rate Limit (requests/second)** (mandatory) | 0 (no service-level throttle; MVP); platform may enforce | PASS | Spec clarification | spec.md |
| D5 | **PII Level** (mandatory) | Yes — email, phone; display name in combination | REVIEW | Confidential / PII exposure | plan.md Service Security Profile |
| D6 | **Financial / Trading Data** (mandatory) | None | PASS | Profile read only | spec.md |
| D7 | **Authentication / Authorization Artifacts** (mandatory) | None for public GET; STS/API-key for other routes | REVIEW | Public PII without caller auth | plan.md |
| D8 | **Configuration System** (mandatory) | CCM (etcd) + KeyVault secrets | PASS | Team constitution | constitution-team.md |

### 5.2 Security Criteria Evaluation

| # | Criterion | Source Field in plan.md | Value | Result | Consequence if FAIL | Evidence |
|---|-----------|----------------------|-------|--------|-------------------|----------|
| A1 | Data classification = Public or Internal | Data Classification | Confidential (PII) | FAIL | Blocks auto-approve | plan.md |
| A2 | No direct eToroDB access | eToroDB Access | No | PASS | Blocks auto-approve | plan.md |
| A3 | No PII storage/processing | PII Handling | Read-only transit; no persistence in this service | PASS | Blocks auto-approve | plan.md |
| A4 | No sensitive dependencies | Sensitive Dependencies | Internal profile API (sensitivity TBD via Discovery) | REVIEW | Blocks auto-approve | plan.md |
| A5 | Auth present on private endpoints | Authentication Model + External-Facing Endpoints | Intentional unauthenticated GET for PII per FR-003; other endpoints use team auth | REVIEW | R4 risk if mis-implemented | spec.md + plan.md |
| A6 | No PII/secrets in logs | plan logging declarations | Mask/hash discipline; no raw email/phone in templates | PASS | R1 if violated | plan.md |
| A7 | Cluster placement matches service type | Target Cluster | BE (21) matches Q2=NO, Q3=NO, Q4=NO | PASS | R12 if wrong cluster | cluster-deployment skill |
| A8 | Service matches qualifying type | Service Type | Stateless | PASS | Manual if Other without justification | plan.md |
| R1 | PII in logs without masking | plan logging declarations | Plan requires SensitiveData / no raw PII | PASS | **Auto-reject** | plan.md |
| R2 | Hardcoded secrets/credentials | plan text scan | None declared | PASS | **Auto-reject** | plan.md |
| R3 | Secrets embedded in plan text | plan text scan | None | PASS | **Auto-reject** | plan.md |
| R4 | Sensitive endpoint without auth | External-Facing + Authentication | Unauthenticated GET returns email/phone per approved spec; waiver ref `[NEEDS INPUT]` | NOT EVALUATED | **Auto-reject** if oversight; here pending waiver | FR-003, plan.md |
| R5 | Plan/spec internal contradictions | spec.md vs plan.md | Aligned on no auth, no stale cache, outcomes | PASS | **Auto-reject** | spec.md, plan.md |
| R6 | Data classification mismatch | Classification vs access | Confidential declared; PII read — consistent | PASS | **Auto-reject** | plan.md |
| R7 | Known vulnerable dependencies | Declared packages | Standard NuGets; no CVE called out in plan | PASS | **Auto-reject** | plan.md |
| R8 | Hardcoded IPs, hostnames, connection strings | plan text | None | PASS | **Auto-reject** | plan.md |
| R9 | Overly permissive IAM/RBAC | plan declarations | Not applicable at plan stage | N/A | **Auto-reject** | — |
| R10 | Sensitive data in error responses | plan error-handling | No stack traces; generic dependency errors | PASS | **Auto-reject** | plan.md |
| R11 | Missing input validation | Endpoint declarations | Generic `{id}` validation required | PASS | **Auto-reject** | plan.md |
| R12 | Cluster placement mismatch | Target Cluster vs skill | BE (21) declared; matches questionnaire | PASS | **Auto-reject** | plan.md |

### 5.3 Manual Review Triggers

| # | Trigger | Source Field in plan.md | Detected | Evidence |
|---|---------|----------------------|----------|----------|
| M1 | PCI scope | PCI Scope | No | plan.md |
| M2 | Auth/authz module changes | Service description | No custom STS module — route-level exception only | plan.md |
| M3 | Unclear or mixed data classification | Data Classification | Clear: Confidential + explicit public read | plan.md |
| M4 | Trading or Money cluster | Target Cluster | No — BE 21 | plan.md |
| M5 | Ambiguous external-facing endpoints | External-Facing Endpoints | Clear path; sensitivity high | plan.md |
| M6 | Confidential data classification | Data Classification | Yes | plan.md |
| M7 | Restricted data with authenticated access | Data Classification + Auth Model | N/A — unauthenticated | spec FR-003 |
| M8 | Cluster-deployment skill conflict | Q1–Q4 vs plan | No conflict for BE 21 | research.md |

---

## 6. Monitoring & Observability

**Reviewer: SRE**

### 6.1 Logging (mandatory)

| Field | Value |
|-------|-------|
| **Log Retention** | `[NEEDS INPUT: platform default, e.g. 14 days]` |
| **Sourcetype** | `[NEEDS INPUT]` |
| **PII Redaction Confirmed** | Yes (planned — mask/hash; no raw PII in messages) |

### 6.2 Custom Alerts (mandatory - at least one)

| Alert Name | Metric | Threshold | Severity |
|-----------|--------|-----------|----------|
| ProfileUpstreamFailureRate | Upstream error / timeout rate | > `[NEEDS INPUT]` % over 5m | P2 |
| HighLatencyP95 | Request latency p95 | > 250ms sustained | P3 |

### 6.3 Required Instrumentation

| Instrumentation | Implemented |
|----------------|-------------|
| **Tracing** | Planned (correlation headers per constitution) |
| **Metrics** | Planned (latency, errors, breaker) |
| **Logs** | Planned (structured, PII-safe) |

---

## 7. Agent Decision Overrides

> Auto-populated by CyTech Agent in CI — placeholders for local plan generation.

### 7.1 DevOps Agent

| Field | Value |
|-------|-------|
| Resolved Cluster - QA | `[NEEDS INPUT]` |
| Resolved Cluster - INT | `[NEEDS INPUT]` |
| Resolved Cluster - STG | `[NEEDS INPUT]` |
| Resolved Cluster - PROD | BE (21) candidate |
| Assignment Rationale | No repo `config.yaml`; use plan + skill |

### 7.2 IT Agent

| Dependency # | Status | Action | Jira Ticket |
|-------------|--------|--------|-------------|
| 1 | Open | Confirm upstream API + network path | `[NEEDS INPUT]` |

### 7.3 Security Agent

| Field | Value |
|-------|-------|
| Decision | Manual review |
| Reason | Confidential PII + unauthenticated access + waiver pending |
| Reviewer (if manual) | `[NEEDS INPUT]` |

### 7.4 SRE Agent

| Field | Value |
|-------|-------|
| Decision | `[NEEDS INPUT]` |
| Monitoring Jira Task | `[NEEDS INPUT]` |
| Reason (if reject) | N/A |

---

## 8. Final Approvals

| Reviewer | Domain | Approved (Y/N) | Date | Comments |
|----------|--------|:--------------:|------|----------|
| Security | | | | |
| IT | | | | |
| SRE | | | | |

---

## Version History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | 2026-04-13 | `/speckit.plan` | Initial CyTech HLD from plan + repo evidence |
