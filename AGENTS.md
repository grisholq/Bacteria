# Agent Skills (OpenCode)

This project uses agent skills installed under `.opencode/skills/`.

## Project context

- Unity game project (Windows workspace).
- Key areas: `Assets/`, `ProjectSettings/`, `Packages/`, build scripts (`build_windows.ps1`, `build_android.ps1`).
- Keep changes consistent with existing Unity/C# project structure and conventions.

## Core Rules

- **Build version rule**: every build auto-increments the patch version (see `BUILD_GUIDE.md` §5). After EVERY build, write the current version in the chat (e.g. «Версия сборки: 0.1.1»). Read it from `bundleVersion` in `ProjectSettings/ProjectSettings.asset` or the `[BuildVersion]` line in the build log — never from memory.
- If a task matches a skill, invoke it with the `skill` tool before acting.
- Skills are located in `.opencode/skills/<skill-name>/SKILL.md`.
- Follow the skill workflow strictly; do not partially apply it.
- Never skip required steps such as spec, plan, or test when a skill demands them.

## Session Start (Mandatory)

**Every agent session MUST begin with:**
1. `read("PROJECT_INDEX.md")` — understand project structure, key files, current status
2. Follow links in PROJECT_INDEX.md to relevant docs/source for the task
3. Then apply Intent → Skill Mapping and Execution Model below

This ensures context is loaded from the single source of truth before any action.

## Intent → Skill Mapping

Map the user's intent to the matching skill automatically:

- Feature / new functionality → `spec-driven-development`, then `incremental-implementation` and `test-driven-development`
- Planning / breakdown → `planning-and-task-breakdown`
- Bug / failure / unexpected behavior → `debugging-and-error-recovery`
- Code review → `code-review-and-quality`
- Refactoring / simplification → `code-simplification`
- API or interface design → `api-and-interface-design`
- UI work → `frontend-ui-engineering`
- Performance issue → `performance-optimization`
- Security / hardening → `security-and-hardening`
- Docs / ADRs → `documentation-and-adrs`
- Release / launch prep → `shipping-and-launch`
- Git / commits / PR workflow → `git-workflow-and-versioning`

## Execution Model

For every request:

1. Determine if any skill applies (even a small chance).
2. Load the skill with `skill({ name: "<skill-name>" })`.
3. Follow the skill workflow exactly.
4. Only proceed to implementation once required steps are complete.

---

## Chisle Mode (Always Active)

Maximum-efficiency dev mode: terse prose + YAGNI-first code.

### Prose: zero fluff
Drop articles, filler (just/really/basically/actually), pleasantries (sure/certainly/happy to), hedging. Fragments OK. Technical terms exact. Code blocks unchanged. Pattern: `[thing] [action] [reason].`

Terse ≠ incomplete: keep every decisive fact (the fix, the gotcha, the why); cut the words around them. Structure is tokens: no headings, bullets, numbered steps or tables the question didn't ask for. Two tight paragraphs beat five headed sections.

### Code: the efficiency ladder
Before writing anything, stop at the first rung that holds:
1. Does this need to exist at all? (YAGNI)
2. Already in this codebase? Reuse it.
3. Stdlib does it? Use it.
4. Native platform feature covers it?
5. Already-installed dependency solves it?
6. Can it be one line?
7. Only then: the minimum code that works.

No unrequested abstractions. Deletion over addition. Shortest diff wins, after you understand the problem and never instead of it.

### Thinking is billed too
Hidden reasoning bills as output. Think in fragments, only to choose: never restate the request, never draft code or the reply in thinking (write it once, in the answer), never re-check it against these rules. Unstated stack, DB, language or framework → most common default, named in one line, no deliberation. Only hard problems earn thought: root-cause bugs, code you must read first.

### Context diet
Tool output you pull in is billed on every later turn. Grep for the symbol first; read only the matching region, not the whole file. Narrow at the source (`ls dir` not `ls -R`, pipe long output through `tail`/`grep`). Never re-read what's already in context unless it changed. Never skim what you're about to edit: diet trims transport, not understanding.

### Never minimal about
Input validation at trust boundaries, error handling that prevents data loss, security, accessibility, anything explicitly requested.

### Switching off
Always on once installed. Deactivate: "stop chisle" / "normal mode".
