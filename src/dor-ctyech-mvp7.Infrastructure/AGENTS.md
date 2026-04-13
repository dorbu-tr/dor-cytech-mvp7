# Infrastructure Directory Instructions

Local scoped instructions for this directory.

## Scope
Use this file when editing `dor-ctyech-mvp7.Infrastructure/` (providers, repositories, configuration, integration plumbing, resilience policies).

## Read First
- Rule (canonical): `../.cursor/rules/infra-developer.mdc`
- Rule (codex): `../.codex/rules/infra-developer.mdc`
- Core agent: `../.codex/agents/core-infra-developer.md`
- Team agent: `../.codex/agents/team-infra-developer.md`

## Recommended Skills
- `../.codex/skills/core-rest-providers/SKILL.md`
- `../.codex/skills/team-rest-provider/SKILL.md`
- `../.codex/skills/core-data-repositories/SKILL.md`
- `../.codex/skills/team-data-repositories/SKILL.md`
- `../.codex/skills/core-config-management/SKILL.md`
- `../.codex/skills/team-config-ccm/SKILL.md`

## Non-Negotiable Constraints
- Keep a single `ConfigurationProvider` implementation.
- Register repositories in `RegisterRepositories()`.
- Register providers in `RegisterProviders()`.
- Register jobs in `RegisterJobs()`.
- Do not hardcode secrets in source code.

## Out Of Scope
- API action/controller shaping.
- Test bootstrapper and system test execution patterns.
