# Application Directory Instructions

Local scoped instructions for this directory.

## Scope
Use this file when editing `dor-ctyech-mvp7.Application/` (application services, DTO orchestration, jobs, health commands, event publishing contracts).

## Read First
- Note: there is currently no dedicated `app-developer.mdc` rule file.
- Core agent: `../.codex/agents/core-app-developer.md`
- Team agent: `../.codex/agents/team-app-developer.md`

## Recommended Skills
- `../.codex/skills/core-monitoring-logging/SKILL.md`
- `../.codex/skills/team-monitoring-logging/SKILL.md`
- `../.codex/skills/core-api-design/SKILL.md`

## Non-Negotiable Constraints
- Wrap every public async method with the monitoring wrapper.
- Keep raw monitor as the last constructor parameter.
- Return dedicated result DTO types from service methods (avoid naked collections).
- Keep application layer independent from concrete infrastructure implementations.
- Use handled application exceptions with static messages and contextual data payloads.

## Out Of Scope
- API controller route/binding definitions.
- Provider/repository concrete implementation details from infrastructure layer.
