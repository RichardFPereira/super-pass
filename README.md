# SuperPass

A party word-guessing game for the browser, built step by step as a learning portfolio.

Two pairs take turns. In each pair, one player holds the phone, sees the secret words and gives oral clues; the partner guesses against the clock.

The architecture is not designed up front. It grows from the problems each increment reveals, and every significant decision is recorded in [`docs/adr`](docs/adr).

## Status

**Increment 1: a match of normal rounds.** The rules are defined in [`docs/requirements/business-rules.md`](docs/requirements/business-rules.md). Only the game domain exists so far, covered by unit tests; there is no UI yet.

| Area | Rules | State |
|---|---|---|
| Pairs and match | M1 (two pairs, required and different names) | Done |
| Word bank | W2–W6 (cleaning, valid words, no repeated words) | Done |
| Match | M5 (at least 40 words to start) | Done |
| Match | M2–M4, M6 (first pair, rounds per pair, end of match, words drawn once) | Not started |
| Round | R3, R4 (*Hit* and *Skip*); R5, R6 for a round that ends with all words hit | Done |
| Round | R1, R2, R7 (preparation, drawing words, timer, match score); R5, R6 when time runs out | Not started |

Open work: [GitHub issues](https://github.com/RichardFPereira/super-pass/issues).

### Planned direction

The project is built in this order:

1. **Domain:** the normal rounds, then the [special round](docs/requirements/special-round.md) (rules approved, not started).
2. **API** to maintain the word bank, behind an administrator login ([ADR-0007](docs/adr/0007-server-side-api.md)). [#16](https://github.com/RichardFPereira/super-pass/issues/16) is on hold until the domain is done.
3. **Database** for the word bank.
4. **Docker.**
5. **Frontend** (Blazor).

Decisions still open in each step are recorded in an ADR when the step needs them.

## Getting started

Requires the .NET 10 SDK (version pinned in [`global.json`](global.json)).

```bash
dotnet build
dotnet test
```

### Quality gates

Formatting and lint are checked before code reaches `main` ([ADR-0006](docs/adr/0006-local-and-remote-quality-gates.md)). Rules live in [`.editorconfig`](.editorconfig) and [`Directory.Build.props`](Directory.Build.props).

| Check | Command | Fix |
|---|---|---|
| Formatting | `dotnet format whitespace --verify-no-changes` | `dotnet format whitespace` |
| Lint (SDK Roslyn analyzers) | `dotnet build -warnaserror` | Fix the reported warnings; `dotnet format style` fixes some style rules |

- **Local gate:** a `pre-push` hook runs both checks (not the tests). Enable it once per clone:

  ```bash
  git config core.hooksPath .githooks
  ```

- **Remote gate:** the [Quality workflow](.github/workflows/quality.yml) runs both checks and the tests on every pull request to `main`. A ruleset blocks the merge while it fails, with no bypass.

## Project structure

```
src/SuperPass.Domain/          Game domain: Pair, Match, Round, Word, WordBank
tests/SuperPass.Domain.Tests/  xUnit tests for the domain
docs/requirements/             Business rules of the current and the next increment
docs/adr/                      Architecture Decision Records
docs/backlog/                  Frozen history of the first work items (001–004)
.claude/                       AI agent setup: hooks, reviewer agent, skills
```

## How it is built

- **The game domain and its tests are written by hand.** AI (Claude Code) acts as a mentor and reviewer, not as the author.
- **The frontend** (Blazor) will be AI-generated and reviewed by me.
- **Work items** are GitHub issues, one branch per issue (`feature/NNN-short-slug`), merged through pull requests.
- **Decisions** are ADRs: written when a real problem forces a decision, never edited once accepted.
- **AI rules** are in [`AGENTS.md`](AGENTS.md). The agent setup in [`.claude/`](.claude) adds guard hooks (risky commands, secrets), a build-and-test check when the agent stops, an independent `reviewer` agent and an `explain` skill for learning concepts from this codebase.

## License

MIT
