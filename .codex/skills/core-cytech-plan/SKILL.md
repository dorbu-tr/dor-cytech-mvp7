---
name: "core-cytech-plan"
description: "Review an existing feature plan together with the current repository state, infer deployment and security details from project YAML/config files, and generate or update the CyTech HLD plus a human-friendly security summary. Use when working from an existing feature plan under `specs/`, when preparing infra/security review, when validating current plan completeness, or when you need CyTech outputs without asking the user for information that already exists in the repo."
metadata:
  short-description: "Review an existing feature plan together with the current repository state, infer deployment and security details from project YAML/config files, and generate or update the CyTech HLD plus a human-friendly security summary. Use when working from an existing feature plan under `specs/`, when preparing infra/security review, when validating current plan completeness, or when you need CyTech outputs without asking the user for information that already exists in the repo."
---

<!-- AUTO-GENERATED from .cursor/ canonical source. Do not edit directly. -->
<!-- Source: .cursor/skills/core/cytech-plan/SKILL.md | Regenerate: .specify/scripts/sh/sync-ai-rules.sh codex -->
# CyTech Plan

Generate `cytech.plan.md` and `security-review.md` from the active feature context, but do **not** treat `plan.md` as the only source of truth. Review the current project state first and auto-fill anything that can be derived from the repository.

Keep `spec.md` and `plan.md` read-only unless the user explicitly asks to update them.

This workflow runs at **plan stage**. Assume the feature may not be implemented yet.

That means:

- missing controllers, providers, DTOs, tests, Helm values, or runtime wiring for the new feature are expected unless they already exist
- do **not** treat "not implemented yet" as a security or CyTech failure by itself
- evaluate whether the **plan** is sound and whether the current repo gives enough platform evidence to classify the planned change
- only use existing repo evidence to enrich or validate the plan, not to require that the feature already exists in code

## Workflow

### 1. Resolve Feature Context

Resolve the active feature without requiring user input:

1. Check the current git branch.
2. If it matches `###-*`, use it.
3. Otherwise check `SPECIFY_FEATURE`.
4. Otherwise scan `specs/` and use the highest-numbered feature directory.
5. Error if no feature can be resolved.

Set:

- `FEATURE_DIR = specs/<feature>/`
- `FEATURE_SPEC = specs/<feature>/spec.md`
- `IMPL_PLAN = specs/<feature>/plan.md`
- `HLD_FILE = specs/<feature>/cytech.plan.md`
- `SECURITY_REVIEW_FILE = specs/<feature>/security-review.md`

Require `spec.md`, `plan.md`, and `.specify/templates/cytech-hld-template.md`.

### 2. Load Review Inputs

Always read:

- `FEATURE_SPEC`
- `IMPL_PLAN`
- `.specify/templates/cytech-hld-template.md`
- `.specify/memory/constitution.md` if present
- `.specify/memory/constitution-team.md` if present
- `teams.json` if present
- `.github/config.yaml` if present
- `charts/values.yaml`
- any environment-specific chart values that exist, especially `values-integration.yaml`, `values-staging.yaml`, `values-prod-*.yaml`

If the feature references an internal API and the repo/plan does not give enough detail, use API Discovery MCP as an additional source of truth.

Preferred MCP flow:

1. If the spec or plan already contains an `apiId`, use API Discovery MCP to fetch that API directly.
2. Otherwise, if the repository/service name is known, use API Discovery MCP to enumerate APIs for that repository.
3. Use the OpenAPI result to understand:
   - path and method
   - query/path/header parameters
   - request/response schemas
   - whether the endpoint appears read-only or write-capable
   - whether the payload contains customer identifiers, tokens, auth artifacts, PII-like fields, financial/trading data, or admin signals
   - environment base URLs when repo YAML does not provide them

Treat repository deployment/config YAML as part of the evidence set, not as optional context.

### 3. Review The Current Plan Before Generating HLD

Before writing anything, produce a quick internal review:

- What the plan already covers well
- What is missing from the plan
- What can be auto-resolved from the repo state
- What still requires `[NEEDS INPUT]`

At this stage, distinguish clearly between:

- `not implemented yet` -> acceptable for plan-stage review
- `missing from the plan` -> valid gap
- `contradicted by current repo/platform evidence` -> valid warning or review item

Prefer repo-derived answers over interactive questions. Do **not** wait for the user when the answer is already present in versioned project files.

Examples of answers that should usually be auto-resolved:

- target clusters
- health endpoint
- replica counts
- resource requests/limits
- namespaces
- workload identity / key vault names
- whether the service is public-facing or internal
- whether the service already deploys to multiple regions

### 4. Infer Cluster Placement

Use this precedence order:

1. `.github/config.yaml`
2. `charts/values*.yaml`
3. explicit declarations in `plan.md`
4. ask the user only if the repo still does not provide a stable answer

Rules:

- If `.github/config.yaml` contains environment-to-cluster mappings, treat it as authoritative.
- If production clusters end with `31`, classify them as Front cluster deployments.
- If production clusters end with `21`, classify them as BE cluster deployments.
- If production clusters end with `11`, classify them as BE-with-eToroDB deployments.
- Use chart YAML to enrich the story: `service.type`, `httpRoute`, `hostnames`, `serviceDomain`, `replicaCount`, `autoscaling`, `workloadIdentity`.
- If repo YAML and the plan conflict, trust the repo for current-state reporting and call out the plan mismatch explicitly.

### 5. Generate `cytech.plan.md`

Use `.specify/templates/cytech-hld-template.md` as the structural base.

Populate every section by combining `plan.md` with repo evidence.

The document title must be `# CyTech HLD`.

The document must begin with a `## Final Verdict` section before service metadata.

Use these verdict values exactly:

- `Approved`
- `Manual Review`
- `Reject`

Interpret them this way:

- `Approved`: no developer changes are required before continuing the review flow
- `Manual Review`: no blocking developer changes are currently required, but a human reviewer must approve the plan/HLD
- `Reject`: the developer must change something and then run the CyTech flow again

If the verdict is `Reject`, explicitly list the required developer changes in both:

- the `Final Verdict` section in `cytech.plan.md`
- the summary/recommendation text in `security-review.md`

Section guidance:

- Service metadata: use plan, constitution, git remote, and repo identity
- Architecture overview: use plan summary plus dependencies already wired in the repo
- Deployment: use `.github/config.yaml` and chart YAML first
- Scalability and reliability: prefer `charts/values*.yaml` over assumptions
- Dependencies/network: use exact names when the repo provides them; otherwise mark `[NEEDS INPUT: ...]`
- Security tables: fill the template rows with concrete evidence
- **Section 5.2 completeness (critical)**: The HLD must include **every** R-row
  **R1–R12** as defined in `.specify/templates/cytech-hld-template.md`. If any R-row
  is **missing from the Section 5.2 markdown table**, CI re-validation treats it as
  **NOT EVALUATED** and forces at least **Manual Review** — even when `plan.md`
  would independently pass that criterion. That outcome is **structural
  (table incomplete)**, not the same as “the plan failed R# on substance.” Always
  emit the full R1–R12 row set with Values and Results.
- Monitoring/observability: use chart health endpoints and observability settings where present

Result column rules for Section 5 tables (5.1, 5.2, 5.3):

- If the Value column contains a concrete, actionable answer → evaluate normally and set Result to `PASS`, `FAIL`, `REVIEW`, or `N/A`
- If the Value column is still `TBD`, a placeholder (`<...>`), `[NEEDS INPUT]`, or otherwise undetermined → set Result to `NOT EVALUATED`
- Only `NOT EVALUATED` results in **5.2** (A-rows, R-rows) affect the verdict — they force at minimum `Manual Review`
- `NOT EVALUATED` results in **5.1** (D-rows) are informational — they track data-classification completeness but do not directly change the verdict. The verdict is determined exclusively by 5.2 and 5.3 (security-review skill criteria)
- When reporting back, list all `NOT EVALUATED` rows alongside `[NEEDS INPUT]` items so the user knows what to resolve

For architecture documentation:

- A linked system diagram is optional, not mandatory
- If no diagram link exists, infer the dependency map yourself from the plan, contracts, repo config, and YAML files
- Always include a clear dependency map/list in the generated document so reviewers can understand the traffic flow without opening a diagram

For dependency approvals and network evidence:

- Do **not** require explicit approval references for every internal API dependency
- Perform a shallow sensitivity check for each dependency using available evidence from the spec, plan, contracts, naming, and config
- If the dependency appears to be a low-risk internal read-only API with no signals for PII, auth/token handling, financial/trading data, admin writes, or third-party exposure, mark approval as not required
- If the dependency handles auth, tokens, customer identifiers, PII, financial/trading data, admin actions, third-party traffic, or the sensitivity is unclear, require stronger evidence and prefer manual review when the repo is incomplete
- If the exact Azure resource name is not discoverable from the repo, use the best available logical service name or hostname and do **not** reject solely for that gap when the dependency is low-risk
- If API Discovery MCP provides environment base URLs or response schemas, prefer that evidence over guessing from the repository name alone

Plan-stage evidence rules:

- planned endpoints, providers, validation, and monitoring are allowed to rely on `plan.md`, `spec.md`, and contracts even if no code exists yet
- do not fail A5/R4/R11 or similar checks just because the controller/action/request class is not implemented yet
- fail only when the **plan itself** omits auth, validation, dependency handling, cluster logic, or other required behavior
- if the repo already contains conflicting implementation or platform config, call that out explicitly as a mismatch between current state and planned state

For Section 5.1:

- Use the current template row set only
- Do **not** add a rate-limit row
- If the template changes, follow the template

### 6. Generate `security-review.md`

Write a concise, reviewer-friendly summary.

Preferred structure:

- `## Verdict`
- `## Summary`
- `## Authentication`
- `## Data And Logging`
- `## Dependency Scope`
- `## Cluster Placement`
- `## Remaining HLD Inputs`
- `## Recommendation`

Do **not** turn the summary into a raw dump of `R1`, `R4`, `M1`, `M8`, and similar row IDs. Use headings by topic. Mention row IDs only when they are essential evidence for a specific finding.

When the outcome is `Reject`, the summary must say that the developer needs to make the listed changes and rerun the CyTech flow. State the required changes explicitly.

Use these outcome guidelines:

- `Approved`: sufficient repo and plan evidence exists, and no blocking developer follow-up is needed
- `Manual Review`: use only when there is a real reviewer decision to make around sensitive dependencies, production exposure, auth posture, data classification, or another materially risky area
- `Reject`: use only when the developer must materially change the plan, dependency handling, security posture, cluster choice, or other blocking inputs before rerunning

Plan-stage verdict guardrails:

- absence of implementation must not be the reason for `Reject`
- lack of repo evidence for a **new** feature is acceptable when the plan states the intended design clearly
- use `Reject` only for plan defects, security/design contradictions, or missing mandatory CyTech inputs that the developer truly must add before the next run
- low-risk operational metadata gaps alone should usually remain `Approved`
- use `Manual Review` only when a human reviewer is genuinely needed, not as a generic fallback for incomplete repo metadata

### 7. Validation

Validate before finishing:

- no unresolved angle-bracket placeholders remain
- `cytech.plan.md` and `security-review.md` agree on the security verdict
- cluster evidence in `cytech.plan.md` matches `.github/config.yaml` when that file exists
- health endpoint, replicas, and resources match the current chart values when present
- remaining missing fields are explicitly marked as `[NEEDS INPUT: ...]`

Validation rules for this skill:

- missing system diagram link alone must not cause `Reject` if the dependency map is clear
- missing approval for a low-risk internal read-only API must not cause `Reject`
- unresolved low-risk logical-vs-Azure naming gaps should prefer `Manual Review` over `Reject`
- feature code not existing yet must not cause `Reject`
- missing planned artifacts in the repo should be treated as expected unless the workflow is explicitly rerun after implementation
- unresolved low-risk operational metadata such as logging sourcetype, retention, or non-critical endpoint naming should prefer `Approved` over `Manual Review`

If validation fails, fix the generated files.

### 8. Report Back

When summarizing to the user:

1. Start with the **plan review**:
   - current project state
   - what the current plan is missing
   - what you auto-resolved from the repo
2. Then give the CyTech result:
   - branch name
   - `cytech.plan.md` path
   - security verdict
3. Then list remaining `[NEEDS INPUT]` items.

## Guardrails

- Use absolute paths when referencing files in the workflow.
- Keep `spec.md` and `plan.md` read-only unless the user explicitly asks for changes.
- Prefer repository evidence over user prompts whenever both are available.
- Ask follow-up questions only for genuinely missing information that cannot be inferred from the repo.
