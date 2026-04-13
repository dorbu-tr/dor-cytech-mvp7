---
description: Execute the implementation planning workflow using the plan template to generate design artifacts, then automatically generate the CyTech HLD and security review.
handoffs:
  - label: Create Tasks
    agent: speckit.tasks
    prompt: Break the plan into tasks
    send: true
  - label: Create Checklist
    agent: speckit.checklist
    prompt: Create a checklist for the following domain...
---

## User Input

```text
$ARGUMENTS
```

You **MUST** consider the user input before proceeding (if not empty).

## Outline

1. **Setup**: Run the setup-plan script from repo root and parse JSON for FEATURE_SPEC, IMPL_PLAN, SPECS_DIR, BRANCH. For single quotes in args like "I'm Groot", use escape syntax: e.g 'I'\''m Groot' (or double-quote if possible: "I'm Groot").
   - **Unix/macOS**: `.specify/scripts/sh/setup-plan.sh --json`
   - **Windows (PowerShell)**: `.specify/scripts/powershell/setup-plan.ps1 -Json`

2. **Load context**: Read FEATURE_SPEC and '.specify/memory/constitution.md' + '.specify/memory/constitution-team.md'. Load IMPL_PLAN template (already copied).

3. **Execute plan workflow**: Follow the structure in IMPL_PLAN template to:
   - Fill Technical Context (mark unknowns as "NEEDS CLARIFICATION")
   - Fill Constitution Check section from constitution
   - Evaluate gates (ERROR if violations unjustified)
   - Phase 0: Generate research.md (resolve all NEEDS CLARIFICATION)
   - Phase 1: Generate data-model.md, contracts/, quickstart.md
   - Phase 1: Update agent context by running the agent script
   - Re-evaluate Constitution Check post-design

4. **CyTech Plan Generation**: After plan and design artifacts are complete, automatically run the CyTech plan workflow by reading and following `.cursor/skills/core/cytech-plan/SKILL.md`. The skill is the **single source of truth** — follow it exactly.

5. **Report**: Present branch, IMPL_PLAN path, generated artifacts, CyTech HLD path (`cytech.plan.md`), security verdict, and any remaining `[NEEDS INPUT]` items.

## Phases

### Phase 0: Outline & Research

1. **Extract unknowns from Technical Context** above:
   - For each NEEDS CLARIFICATION → research task
   - For each dependency → best practices task
   - For each integration → patterns task

2. **Generate and dispatch research agents**:

   ```text
   For each unknown in Technical Context:
     Task: "Research {unknown} for {feature context}"
   For each technology choice:
     Task: "Find best practices for {tech} in {domain}"
   ```

3. **Consolidate findings** in `research.md` using format:
   - Decision: [what was chosen]
   - Rationale: [why chosen]
   - Alternatives considered: [what else evaluated]

**Output**: research.md with all NEEDS CLARIFICATION resolved

### Phase 1: Design & Contracts

**Prerequisites:** `research.md` complete

1. **Extract entities from feature spec** → `data-model.md`:
   - Entity name, fields, relationships
   - Validation rules from requirements
   - State transitions if applicable

2. **Generate API contracts** from functional requirements:
   - For each user action → endpoint
   - Use standard REST/GraphQL patterns
   - Output OpenAPI/GraphQL schema to `/contracts/`

3. **Agent context update**:
   - Run the update-agent-context script, auto-detecting the current IDE/agent:
     - **Unix/macOS**: `.specify/scripts/sh/update-agent-context.sh <agent-type>`
     - **Windows (PowerShell)**: `.specify/scripts/powershell/update-agent-context.ps1 -AgentType <agent-type>`
   - Agent type detection: Use `cursor-agent` in Cursor, `claude` in Claude Code, `copilot` in GitHub Copilot, `codex` in Codex, `gemini` in Gemini CLI. If unsure, check which IDE-specific directories exist (`.cursor/`, `.claude/`, `.github/`).
   - Update the appropriate agent-specific context file
   - Add only new technology from current plan
   - Preserve manual additions between markers

**Output**: data-model.md, /contracts/*, quickstart.md, agent-specific file

### Phase 2: CyTech Plan Generation

**Prerequisites:** `plan.md` complete with Phase 0 and Phase 1 artifacts

Read and follow `.cursor/skills/core/cytech-plan/SKILL.md` — it is the **single source of truth** for this entire phase. Do NOT simplify, skip, or hardcode any part of the skill's workflow.

The skill will:

1. Resolve feature context from the current branch and specs directory
2. Load all review inputs: spec, plan, templates, `.github/config.yaml`, `charts/values*.yaml`, constitution files, `teams.json`
3. Review the current plan — identify what it covers well, what is missing, and what can be auto-resolved from the repo
4. Infer cluster placement from `.github/config.yaml` and `charts/values*.yaml` (prefer repo evidence over interactive questions)
5. Generate `cytech.plan.md` in `FEATURE_DIR` using `.specify/templates/cytech-hld-template.md` as the structural base, with a `## Final Verdict` section at the top
6. Generate `security-review.md` in `FEATURE_DIR` with a concise, reviewer-friendly summary
7. Validate consistency between generated files and repo evidence
8. Report plan review findings, CyTech result (verdict + path), and remaining `[NEEDS INPUT]` items

**Output**: `specs/<feature>/cytech.plan.md`, `specs/<feature>/security-review.md`

## Key rules

- Use absolute paths
- ERROR on gate failures or unresolved clarifications
- `.cursor/skills/core/cytech-plan/SKILL.md` is the **single source of truth** for CyTech HLD generation — read it and follow it exactly, do not hardcode or simplify the workflow
- Keep `spec.md` and `plan.md` read-only during CyTech plan generation unless the user explicitly asks for changes
- Prefer repository evidence (config YAML, chart values) over interactive questions for cluster placement and deployment details
- At plan stage, do not reject solely because feature code does not exist yet
