<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/skills/core/cluster-deployment/SKILL.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh claude-code -->
---
name: cluster-deployment
description: >-
  Determines the correct production AKS cluster for deploying the service based
  on domain ownership, database access, and service type. Use when the user asks
  "which cluster", "where to deploy", "deployment target", "production cluster",
  "cluster recommendation", or any similar intent to determine the correct
  production deployment target.
---

# Production Cluster Deployment Recommendation

## Overview

eToro production services are deployed to one of several AKS clusters based on
two decision axes: **domain ownership** (which team/domain the service belongs to)
and **technical requirements** (database access, service type).

This skill asks the user four targeted questions and returns a cluster
recommendation. The interactive questionnaire is the **primary** path;
code-based analysis is used only as a fallback.

---

## Cluster Map

Each logical cluster is deployed across multiple Azure regions. Services are
typically deployed to **all locations** for their cluster.

### General Clusters

| Cluster | Subnet | North Europe | West Europe | East US |
|---------|--------|-------------|-------------|---------|
| **Front** | 31 | `prod-aks-ne31` | `prod-aks-we31` | — |
| **BE** | 21 | `prod-aks-ne21` | `prod-aks-we21` | `prod-aks-eu21` |
| **BE with eToro DB** | 11 | `prod-aks-ne11` | `prod-aks-we11` | — |

### Trading Clusters

| North Europe | West Europe |
|-------------|-------------|
| `prod-aks-trading-ne01` | `prod-aks-trading-we01` |
| `prod-aks-trading-r-ne01` | `prod-aks-trading-r-we01` |

### Money Clusters

| West Europe |
|-------------|
| `prod-money-aks-01-we` |
| `prod-money-restricted-aks-01-we` |

### Other Clusters (out of scope for this skill)

| Cluster | North Europe | West Europe |
|---------|-------------|-------------|
| Backtrader | `prod-backtrader-aks-01-ne` | `prod-backtrader-aks-01-we` |
| Management | `prod-mgmt-aks-01-ne` | `prod-mgmt-aks-01-we` |
| Runner | — | `prod-runner-aks-01-we` |

### Quick Reference

- Frontend-facing, no DB access → **Cluster 31 (Front)**
- Backend, no eToro DB → **Cluster 21 (BE)**
- Any eToro DB access → **Cluster 11 (BE with eToro DB)**
- Trading domain → **Trading cluster**
- Money domain → **Money cluster**

### Networking

- **Ingress**: All external traffic enters through **Cloudflare**.
- **Intra-cluster** (service → resource): Managed identity / connection string per resource.
- **Cross-cluster** (service → service): Cluster Subnet → HA Proxy → target service (requires DNS entry).
- **PCI / WALLET**: Out of scope — requires manual security review.

---

## Interactive Questionnaire (Primary Path)

Ask the questions below **in order**. Record every answer. Some questions may
be skipped depending on prior answers.

### Step 1 — Q1: What is the service domain?

Ask the user:

> **What is the service domain?**
> - **Trading**
> - **Money**
> - **Other**

| Answer | Action |
|--------|--------|
| Trading | Record domain = Trading. Skip to Step 5. |
| Money | Record domain = Money. Skip to Step 5. |
| Other | Record domain = Other. Continue to Step 2. |

### Step 2 — Q2: Is this a frontend-facing service?

Ask the user:

> **Is this a frontend-facing service?**
> _(Endpoints accessed by end-users with STS tokens)_
> - **YES**
> - **NO**

Record the answer and continue to Step 3.

### Step 3 — Q3: Does the service have direct access to eToro DB?

Ask the user:

> **Does the service have direct access to eToro DB?**
> _(SQL connection to eToro production databases)_
> - **YES**
> - **NO**

Record the answer and continue to Step 4.

### Step 4 — Q4: Does the service have access to any other database?

Ask the user:

> **Does the service have access to any other database?**
> _(Non-eToro databases, team-owned DBs, third-party data stores)_
> - **YES**
> - **NO**

Record the answer and continue to Step 5.

### Step 5 — Map Answers to Cluster

For **Trading** or **Money** domains (Q1), the cluster is already determined:

| Q1 | Clusters |
|----|----------|
| Trading | `prod-aks-trading-ne01`, `prod-aks-trading-we01`, `prod-aks-trading-r-ne01`, `prod-aks-trading-r-we01` |
| Money | `prod-money-aks-01-we`, `prod-money-restricted-aks-01-we` |

For **Other** domain, apply the decision table (first matching row wins):

| Q3 (eToro DB?) | Q4 (Other DB?) | Q2 (Frontend?) | Cluster | Instances |
|:-:|:-:|:-:|---|---|
| YES | * | * | **Cluster 11** (BE with eToro DB) | `prod-aks-ne11`, `prod-aks-we11` |
| NO | YES | * | **Cluster 21** (BE) | → ask Q5 |
| NO | NO | YES | **Cluster 31** (Front) | `prod-aks-ne31`, `prod-aks-we31` |
| NO | NO | NO | **Cluster 21** (BE) | → ask Q5 |

> `*` = any value (YES or NO); the column does not affect the result for that row.

#### Q5: Which Cluster 21 locations? (only if result is Cluster 21)

Cluster 21 (BE) has **3 locations**. Ask the user which ones:

> **Which Cluster 21 locations should this service be deployed to?**
> _(Select all that apply)_
> - **North Europe** (`prod-aks-ne21`)
> - **West Europe** (`prod-aks-we21`)
> - **East US** (`prod-aks-eu21`)

Record the selected locations and continue to Step 6.

### Step 6 — Return Recommendation

Present the result using this format:

```
## Cluster Deployment Recommendation

**Recommended cluster**: <cluster name> (Subnet <number>)

### Production Cluster Instances
| Location | Cluster Name |
|----------|-------------|
| North Europe | <prod-aks-neXX> |
| West Europe  | <prod-aks-weXX> |
| East US      | <prod-aks-euXX or N/A> |

### Answers
- Q1 Domain: <Trading / Money / Other>
- Q2 Frontend-facing: <YES / NO / skipped>
- Q3 eToro DB access: <YES / NO / skipped>
- Q4 Other DB access: <YES / NO>
- Q5 Cluster 21 locations: <selected locations / N/A>

### Evidence
- Domain: <declared domain>
- eToroDB access: <Yes / No>
- Service type: <Frontend / Backend / Mixed>

### Traffic Flow
<describe how traffic reaches this service>

### Cross-Cluster Access
<if the service calls other clusters, describe the HA Proxy routing needed>
```

---

## Decision Tree (Visual Summary)

```
START
 │
 ├─ ASK Q1: What is the service domain?
 │   ├─ Trading → ✅ Trading clusters (DONE → Step 6)
 │   ├─ Money   → ✅ Money clusters   (DONE → Step 6)
 │   └─ Other   → continue ↓
 │
 ├─ Is the service in PCI / WALLET scope?
 │   ├─ YES → ⚠ STOP — manual security review required
 │   └─ NO  → continue ↓
 │
 ├─ ASK Q2: Is this a frontend-facing service? (YES / NO)
 ├─ ASK Q3: Does the service have access to eToro DB? (YES / NO)
 ├─ ASK Q4: Does the service have access to any other database? (YES / NO)
 │
 │  Apply decision table:
 ├─ Q3 = YES           → ✅ Cluster 11 — prod-aks-{ne,we}11
 ├─ Q4 = YES           → Cluster 21 → ASK Q5: which locations?
 ├─ Q2 = YES, no DB    → ✅ Cluster 31 — prod-aks-{ne,we}31
 ├─ Q2 = NO,  no DB    → Cluster 21 → ASK Q5: which locations?
 │
 │  Q5 (Cluster 21 only): Which locations?
 ├─ Select from: NE (prod-aks-ne21), WE (prod-aks-we21), EU (prod-aks-eu21)
 │
 └─ ❓ Conflicting or insufficient signals → ASK THE USER
```

---

## Special Cases

### PCI / WALLET Services
If the project contains any of these indicators, **do not recommend a cluster** — flag for manual review:
- NuGet packages containing `PCI`, `Payment.Card`, `Wallet`
- Controller routes containing `/pci/`, `/wallet/`, `/card/`
- References to PCI-DSS compliance in constitution or specs

Output:
```
⚠ This service appears to be in PCI/WALLET scope.
Cluster deployment requires manual security review.
Contact the infrastructure team for PCI-compliant cluster assignment.
```

### Hybrid Services (DB + Client-Facing)
A service that has BOTH STS-authenticated client-facing endpoints AND direct eToroDB access
goes to **Cluster 11 (BE with eToro DB)** — the DB access requirement takes precedence.
The Front cluster (31) would route to it via the BE cluster (21).

### Worker / Background Services
Services with no HTTP controllers (pure workers, queue consumers) are **backend** by definition.
Apply the eToroDB access check:
- Worker + eToroDB access → Cluster 11
- Worker without eToroDB access → Cluster 21
