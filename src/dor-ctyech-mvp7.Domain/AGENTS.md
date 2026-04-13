# Domain Directory Instructions

Local scoped instructions for this directory.

## Scope
Use this file when editing `dor-ctyech-mvp7.Domain/` (domain types, contracts, shared enums/value objects).

## Read First
- Note: there is currently no dedicated domain `.mdc` rule file.
- Primary guidance reference: `../.codex/agents/core-app-developer.md`
- Team guidance reference: `../.codex/agents/team-app-developer.md`
- Consult API/Infra rules only when changing cross-layer boundaries.

## Recommended Skills
- `../.codex/skills/core-api-design/SKILL.md` (contract consistency)
- `../.codex/skills/core-monitoring-logging/SKILL.md` (exception/data discipline where relevant)

## Non-Negotiable Constraints
- Keep domain models free from infrastructure concerns.
- Avoid transport/protocol-specific coupling in domain contracts.
- Prefer reusable shared domain types/enums for cross-layer consistency.
- Keep domain changes backward-aware for downstream API/Application usage.

## Out Of Scope
- API endpoint/controller implementation.
- Infrastructure provider/repository/configuration implementation.
