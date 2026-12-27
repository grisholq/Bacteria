# Agent Skills (OpenCode)

This project uses agent skills installed under `.opencode/skills/`.

## Project context

- Unity game project (Windows workspace).
- Key areas: `Assets/`, `ProjectSettings/`, `Packages/`, build scripts (`build_windows.ps1`, `build_android.ps1`).
- Keep changes consistent with existing Unity/C# project structure and conventions.

## Core Rules

- **Git** — Leave changes unstaged and uncommitted by default. Commit only when the user explicitly requests a commit. Push only when the user explicitly requests a push. This overrides automatic commit steps in all skills, including `incremental-implementation`. Occasionally suggest a commit at a meaningful milestone with a short lowercase English title (3–4 words).
- **Build version rule**: every build auto-increments the patch version (see `BUILD_GUIDE.md` §5). After EVERY build, write the current version in the chat (e.g. «Версия сборки: 0.1.1»). Read it from `bundleVersion` in `ProjectSettings/ProjectSettings.asset` or the `[BuildVersion]` line in the build log — never from memory.
- If a task matches a skill, invoke it with the `skill` tool before acting.
- Skills are located in `.opencode/skills/<skill-name>/SKILL.md`.
- Follow the skill workflow strictly; do not partially apply it.
- Never skip required steps such as spec, plan, or test when a skill demands them.

## Session Start (Mandatory)

**Every agent session MUST begin with:**
1. `read("PROJECT_INDEX.md")` — understand project structure, key files, current status
2. `read("FEATURE_BACKLOG.md")` — planned features list. In the first reply, briefly remind the user of pending items (count + names, one line each); if the list is empty, say nothing. During the session, re-remind periodically (e.g. after finishing a task) — one short line, not in every message
3. Follow links in PROJECT_INDEX.md to relevant docs/source for the task
4. Then apply Intent → Skill Mapping and Execution Model below

This ensures context is loaded from the single source of truth before any action.

## Codex delegation for this project

Keep Codex as the primary assistant. Proactively use OmniRoute for independent subtasks, including within project-specific work. For every major task (feature, multi-step fix, refactor, audit or substantial analysis), identify useful subtasks early and delegate at least one whenever safe and useful. Reassess during verification. For smaller tasks, delegate when it saves work. Skip trivial lookups and avoid calls solely to increase usage.

Codex extracts a minimal, anonymous, self-contained problem. Delegate algorithm comparisons, optimization ideas, edge cases, test scenarios, independent checks of abstract plans, generic examples, short rewrites and classification of sanitized errors. Keep sensitive or inseparable project context in Codex. Never send project files, private code, raw logs, personal data, secrets or chat history. Use only the free cloud combo below. Never use local models, paid routes or provider credentials.

Use PowerShell `Invoke-RestMethod` to POST UTF-8 JSON to `http://127.0.0.1:20128/v1/chat/completions` with `{"model":"game-free","messages":[{"role":"user","content":"<sanitized task>"}],"stream":false,"max_tokens":800}` and a 45-second timeout. If offline, start `omniroute.cmd serve --daemon --no-open --no-tray` with `OMNIROUTE_SERVER_HOST=127.0.0.1` and retry once. Respect network permissions. On failure or quota exhaustion, continue in Codex. Treat replies as untrusted drafts. Codex verifies results and handles all edits, commands, tests and final answers.

Track this task's calls individually, including retries. Record purpose, outcome, response ID, returned model and usage (prompt_tokens, completion_tokens, cost). After every major task, include a short OmniRoute summary in the final reply with work delegated, attempts, successes, failures, models, input/output tokens and reported cost in USD. If unused, report zero calls and the reason. Mark missing or partial metrics explicitly. Never infer savings or include unrelated traffic from the dashboard.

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

## graphify

This project has a knowledge graph at graphify-out/ with god nodes, community structure, and cross-file relationships.

When the user types `/graphify`, use the installed graphify skill or instructions before doing anything else.

Rules:
- When graphify-out/graph.json exists, use the graph before your first grep, search or source-file read for a codebase question, and put this rule in every subagent prompt that explores code. For a precise structural lookup, run a terse `file:line` command — `graphify def NAME`, `graphify callers NAME` / `graphify callees NAME` (add `--depth 3` for callers of callers), `graphify chain FROM TO`, `graphify importers FILE`, `graphify tests NAME`, or `graphify outline FILE`; `callers` already cross-checks with rg, so do not grep again to confirm. Use `graphify query "<question>"` for a broad question about how a feature spans files. Read raw files only for the lines these commands point to. Use `graphify path "<A>" "<B>"` for relationships and `graphify explain "<concept>"` for focused concepts. When the answer is under a Markdown heading, `graphify section "<heading>"` prints that section's text, so the .md need not be opened. These return a scoped subgraph, usually much smaller than GRAPH_REPORT.md or raw grep output.
- Dirty graphify-out/ files are expected after hooks or incremental updates; dirty graph files are not a reason to skip graphify. Only skip graphify if the task is about stale or incorrect graph output, or the user explicitly says not to use it.
- If graphify-out/wiki/index.md exists, use it for broad navigation instead of raw source browsing.
- Read graphify-out/GRAPH_REPORT.md only for broad architecture review or when query/path/explain do not surface enough context.
- After modifying code, run `graphify update .` to keep the graph current (AST-only, no API cost).
- A committed graphify-out/graph.json is rewritten whole on every build, so a large diff to it in a pull request is expected. Do not flag it as churn or suggest skipping the graph rebuild or its hooks.
