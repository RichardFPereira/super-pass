# SuperPass

A party word-guessing game for the browser, built step by step as a learning portfolio.

Two pairs take turns. In each pair, one player holds the phone, sees the secret words and gives oral clues; the partner guesses against the clock.

The architecture is not designed up front. It grows from the problems each increment reveals, and every significant decision is recorded in [`docs/adr`](docs/adr).

## How it is built
- The game domain is written by hand. AI (Claude Code) acts as a mentor and reviewer.
- The frontend (Blazor WebAssembly) is AI-generated and reviewed by me.
- The rules are in [`AGENTS.md`](AGENTS.md).

## Status
Increment 1: being defined. See [`docs/requirements/business-rules.md`](docs/requirements/business-rules.md).

## License
MIT
