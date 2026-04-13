# API Directory Instructions

Local scoped instructions for this directory.

## Scope
Use this file when editing `dor-ctyech-mvp7.Api/` (controllers, API DTOs, validation, Swagger, route conventions).

## Read First
- Rule (canonical): `../.cursor/rules/api-developer.mdc`
- Rule (codex): `../.codex/rules/api-developer.mdc`
- Core agent: `../.codex/agents/core-api-developer.md`
- Team agent: `../.codex/agents/team-api-developer.md`

## Recommended Skills
- `../.codex/skills/core-api-controllers/SKILL.md`
- `../.codex/skills/team-api-controllers/SKILL.md`
- `../.codex/skills/core-api-design/SKILL.md`
- `../.codex/skills/core-swagger-docs/SKILL.md`

## Non-Negotiable Constraints
- Single request object per action.
- Call `request.Validate()` first.
- Keep routes in `api/v1/{resource}` shape.
- Place binding attributes on DTO properties, not action method parameters.
- Use `Internalize()` and `Externalize()` extensions at API boundaries.

## Out Of Scope
- Infrastructure provider/repository implementation.
- Test bootstrap/mocking patterns outside API concerns.
