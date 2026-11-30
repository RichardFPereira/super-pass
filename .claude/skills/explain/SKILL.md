---
name: explain
description: Use when the Tech Lead seeks to understand a software engineering concept, design decision, trade-off, or the difference between approaches ("explain X", "what is X?", "why X here?", "how does X work?", "X vs Y", "is this a code smell?"). Covers topics such as OOP, SOLID, design patterns, DDD, EF Core, testing, async, architecture, cloud, and CI/CD. Teaches using this repository's own code and architectural decisions as practical examples, then checks understanding. Intended for learning and conceptual reasoning, not implementing changes, fixing bugs, or conducting formal code reviews.
---

# /explain <concept>

1. Find where the concept appears, or could appear, in this repository. Prefer real project examples over generic ones.
2. Explain in this order:
   - **The problem** it solves (what goes wrong without it)
   - **The idea**, in plain words
   - **In this project**: `path:line`, or where it could fit in the current increment
   - **Trade-offs**: when *not* to use it
   - **Interview angle**: a typical question and what a good answer contains
3. Do not write production code. Small illustrative snippets outside the project are fine.
4. Ask one or two short questions to check understanding.
5. Suggest a note in `docs/learning/`, written by the Tech Lead in their own words.

Answer in the language the Tech Lead used.
