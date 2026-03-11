```prompt
---
name: dotnet10.modernize.agent-upgrades-v1
description: Re-run phases 1-8 from scratch using existing local repos, writing outputs to a new versioned folder under versions/.
agent: appmodernization-dotnet
argument-hint: "[legacyPath] e.g. legacy/eShopLegacyWebFormsSolution"
tools: ['read/readFile', 'search/codebase', 'search/fileSearch', 'search/textSearch', 'search/listDirectory', 'todo', 'agent', 'execute', 'edit', 'search']
---

# .NET 10 Modernization Replay

Read `.github/skills/dotnet10-modernization-customer/SKILL.md` first.

Use existing local repositories only. Do not clone or re-download anything.

Target legacy source:
`${input:legacyPath:legacy/eShopLegacyWebFormsSolution}`

Run version name (each run gets its own folder):
`${input:versionName:demo-run-1}`

## Output Contract

Create the folder `versions/${input:versionName}/` and write all replay artifacts into:
- `versions/${input:versionName}/docs/`
- `versions/${input:versionName}/modernized/`
- `versions/${input:versionName}/logs/`

Before starting, create these directories if they don't exist. Never overwrite a previous version's folder — if the folder already exists, append `-2`, `-3`, etc. until the path is unique.

## Phase Workflow (1-8)

1. Run precheck and install AppCAT if needed.
2. Generate legacy assessment in `versions/${input:versionName}/docs/01-legacy-assessment.md`.
3. Generate security baseline in `versions/${input:versionName}/docs/02-security-baseline.md`.
4. Build modernization plan in `versions/${input:versionName}/docs/03-modernization-plan.md` by merging awesome-copilot + dotnet-upgrade inputs.
5. Implement modernization to `versions/${input:versionName}/modernized/`.
6. Generate security comparison in `versions/${input:versionName}/docs/05-security-comparison.md`.
7. Run build and tests; save summary to `versions/${input:versionName}/logs/validation-summary.md`.
8. Generate architecture and deployment docs in:
   - `versions/${input:versionName}/docs/07-architecture-documentation.md`
   - `versions/${input:versionName}/docs/08-deployment-plan.md`

## Guardrails

- Never re-download repos.
- Always target `net10.0`.
- Always merge awesome-copilot patterns + dotnet-upgrade output in phase 3.
- Keep orchestration in `.github`; keep outputs in `versions/${input:versionName}/` only.
- Each demo run must produce its own isolated folder — never reuse a previous run's output path.
```