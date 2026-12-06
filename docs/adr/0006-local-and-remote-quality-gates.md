# ADR-0006: Check formatting and lint in a local and a remote quality gate

- **Status:** Accepted
- **Date:** 2026-12-06
- **Deciders:** Tech Lead (@RichardFPereira)
- **Related:** ADR-0001

## Context

Today nothing checks the code before it reaches `main`. Style and correctness depend on the author remembering the conventions, and on the AI reviewer noticing what slipped. Two writers share the codebase (the Tech Lead for the domain, AI agents for tooling and, later, the frontend), so the conventions must be written down as rules a tool checks, not as habits.

Code analysis already helped twice without being enforced: CA2201 shaped ADR-0003 and CA1862 shaped ADR-0004. Those rules show up as warnings that are easy to miss.

`main` only changes through pull requests merged by the Tech Lead. A check that runs only on the developer's machine can be skipped (`git push --no-verify`, a new clone without the hook), so a check is only **enforced** if GitHub refuses the merge when it fails. A check that runs only on GitHub gives feedback late, after the push.

Forces:
- No new dependency without the Tech Lead's approval (AGENTS.md).
- The Tech Lead works test-first: a red test on a feature branch is a normal state, not a defect.
- The rules must live in the repository, so that every IDE, the CLI and CI apply the same ones.

## Alternatives considered

**Where the rules live**

| Option | Pros | Cons |
|---|---|---|
| **`.editorconfig` at the repository root** | Read by `dotnet format`, the compiler, Visual Studio, Rider and VS Code; versioned; one source for formatting and analyzer severities | One more file to learn |
| IDE settings only | No file | Not shared, not read by CI |

**Lint (code analysis)**

| Option | Pros | Cons |
|---|---|---|
| **Roslyn analyzers shipped with the .NET SDK** (`CA*` quality rules, `IDE*` style rules) | Already in the SDK: no new package; run during `dotnet build`; severities set in `.editorconfig` | Fewer rules than third-party sets; `IDE*` rules run on build only when `EnforceCodeStyleInBuild` is on |
| StyleCop.Analyzers / SonarAnalyzer.CSharp (NuGet) | Many more rules | New dependency; overlaps the SDK rules; no current problem asks for it |
| SonarCloud or another hosted service | Dashboards, history | External account and service; far more than a two-project solution needs |

**Formatting**

| Option | Pros | Cons |
|---|---|---|
| **`dotnet format whitespace --verify-no-changes`** | In the SDK; fails with a non-zero exit code when a file is not formatted; the same command without the flag fixes the files; checks layout only, so it does not overlap the build lint | Style rules are reported only by the build; `dotnet format style` must be run by hand to fix them automatically |
| `dotnet format --verify-no-changes` (all subcommands) | One command checks layout and style | Overlaps the build lint: one style problem is reported twice, by the format check and by the build |
| CSharpier | Opinionated, little configuration | New tool (dependency); ignores `.editorconfig` style rules |

**Local gate**

| Option | Pros | Cons |
|---|---|---|
| **Git `pre-push` hook, versioned in `.githooks/`, enabled with `git config core.hooksPath .githooks`** | No dependency; runs once per push, so it does not slow every commit | Each clone must run the `git config` command once; can be skipped |
| `pre-commit` hook | Earliest feedback | Builds the solution on every commit; blocks the small, frequent commits of a test-first cycle |
| Husky.Net (dotnet tool) | Familiar to anyone who used Husky in JavaScript | New dependency; still manual (`dotnet tool restore`, then `dotnet husky install`), because `dotnet restore` has no hook like npm's `prepare` script |
| MSBuild target in `Directory.Build.props` that runs `git config core.hooksPath .githooks` | No dependency; enabled automatically by the first build | The build changes the Git configuration, a side effect that surprises whoever does not know about it |

**Remote gate**

| Option | Pros | Cons |
|---|---|---|
| **GitHub Actions workflow on pull requests to `main`, its job required by a repository ruleset** | The merge button is blocked while the check fails; available for this public repository | The job name becomes part of the ruleset: renaming it silently removes the requirement |
| Workflow without a required check | Simple | Only informs: a red check can still be merged |

## Decision

1. **Rules.** A root `.editorconfig` is the single source of formatting rules and analyzer severities. It starts small and grows when a real case asks for a rule.
2. **Lint.** Use the Roslyn analyzers that ship with the .NET SDK. A root `Directory.Build.props` sets, for every project:
   - `EnforceCodeStyleInBuild` = `true`, so `IDE*` style rules run on `dotnet build`;
   - `AnalysisLevel` = `latest-recommended`, a wider set of `CA*` rules than the default.
   Warnings are **not** errors in everyday builds (a test-first cycle often has temporary warnings). The gates build with `-warnaserror`, so a warning cannot reach `main`.
3. **Formatting.** `dotnet format whitespace --verify-no-changes` must pass. To fix, run `dotnet format whitespace`. Style (`IDE*`) and quality (`CA*`) rules are checked only by the lint build, so each problem is reported once.
4. **Local gate.** A `pre-push` hook in `.githooks/` runs the formatting check and the lint build. It does **not** run the tests, so a branch with a red test can still be pushed and shared. Enabled once per clone with `git config core.hooksPath .githooks` (documented in the README).
5. **Remote gate.** A GitHub Actions workflow runs on every pull request to `main`: restore, formatting check, `dotnet build -warnaserror`, `dotnet test`. A repository ruleset on `main` requires this job to pass before merging, with **no bypass**, the Tech Lead included.

The remote gate is the one that enforces; the local gate exists to fail early, on the developer's machine.

## Consequences

**Positive**

- Conventions are executable: the AI agents and the Tech Lead are checked by the same rules.
- Analyzer warnings, which already led to two ADRs, can no longer be ignored on the way to `main`.
- No new dependency: everything used is in the .NET SDK, Git or GitHub.
- A pull request with a failing test cannot be merged.

**Negative / accepted trade-offs**

- The first run will report existing warnings in the domain and the tests. Fixing them is domain work, done by the Tech Lead.
- The format check covers layout only. A style problem found by the build must be fixed by hand or with `dotnet format style`.
- The local gate can be skipped and must be enabled in each clone; only the remote gate is guaranteed.
- With no bypass, a broken CI (for example a GitHub Actions outage) blocks every merge until it is fixed or the ruleset is changed by hand.
- The job name in the workflow and in the ruleset must stay in sync.

**When to revisit**

- When a rule from `latest-recommended` creates more noise than value: lower its severity in `.editorconfig` and say why in the PR.
- When a problem appears that the SDK analyzers cannot catch (then consider a third-party analyzer package through a new ADR).
- When the manual `git config` step is forgotten often enough to matter (for example, new contributors or more machines): enable the hook automatically, for example with the MSBuild target above.
- When the solution grows (a frontend or API project) and the gates become slow enough to hurt.
- If the repository becomes private or moves to an organization: plan availability of rulesets may change.

## Sources

- `dotnet format --help`, SDK 10.0.404, run on 2026-12-06: lists `--verify-no-changes` and the `whitespace`, `style` and `analyzers` subcommands.
- GitHub REST API on this repository, 2026-12-06: `GET /repos/RichardFPereira/super-pass/rulesets` returned `[]` and `GET .../branches/main/protection` returned `404 Branch not protected` (not a plan error), so rulesets and branch protection are available for this public repository.
- GitHub Docs, "About protected branches", accessed 2026-12-06: "After enabling required status checks, all required status checks must pass before collaborators can merge changes into the protected branch"; jobs used as required checks should have unique names across workflows. https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches
