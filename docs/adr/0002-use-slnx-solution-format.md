# ADR-0002: Use the .slnx solution format

- **Status:** Accepted
- **Date:** 2026-11-17
- **Deciders:** Tech Lead (@RichardFPereira)
- **Related:** ADR-0001

## Context

The solution needs a file that lists its projects, so that the IDE and `dotnet build` / `dotnet test` at the repository root find them. .NET offers two formats. The Tech Lead has always worked with `.sln`, but this project exists to learn current practice, and habit alone is not a technical reason.

## Alternatives considered

| Option            | Pros                                                                                                                                                                        | Cons                                                                                  |
| ----------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------- |
| **`.slnx` (XML)** | Short and readable without an IDE; no project GUIDs or configuration sections, so fewer merge conflicts; the default of `dotnet new sln` in the SDK pinned by `global.json` | Newer format: older tools may not open it                                             |
| `.sln`            | Familiar; supported by every tool and version                                                                                                                               | Verbose proprietary format full of GUIDs; merge conflicts are common and hard to read |

## Decision

Use `SuperPass.slnx`, created with `dotnet new sln` (SDK 10.0.404, pinned in `global.json`).

## Consequences

**Positive**

- The solution file is easy to read and review in diffs.
- No conversion needed: the SDK default is followed.

**Negative / accepted trade-offs**

- An editor or tool that does not support `.slnx` cannot open the solution directly.

**When to revisit**

- If a tool the project needs (IDE, CI, hosting build) cannot handle `.slnx`. Then a `.sln` created with `dotnet new sln --format sln` would supersede this ADR.

## Sources

- `dotnet new sln` run with SDK 10.0.404 on 2026-11-17 created `.slnx` by default; `dotnet new sln --help` lists `--format <sln|slnx>`.
