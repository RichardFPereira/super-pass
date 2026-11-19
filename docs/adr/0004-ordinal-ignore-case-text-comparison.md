# ADR-0004: Compare texts with ordinal, case-insensitive comparison

- **Status:** Accepted
- **Date:** 2026-11-19
- **Deciders:** Tech Lead (@RichardFPereira)
- **Related:** ADR-0001, backlog item 002

## Context

W3 defines when two texts are the same: letter case and surrounding whitespace are ignored; accents and cedilla count (`Casa` = `casa `, `avó` ≠ `avô`). It applies to pair names (M1) and will apply to words in the bank (W2).

Surrounding whitespace is already removed when a `Pair` is created (item 001), so the comparison only has to ignore letter case. Item 002 was the first place two names were compared. The first version used `ToLower()` on both names, which reads the culture of the device it runs on. That made a fixed game rule depend on hidden global state: on a device set to Turkish, `"I"` does not lower to `"i"`, so `"TITANS"` and `"titans"` would be accepted as different names, against W3.

W3 does not depend on the language of the players; it is a rule of the game.

## Alternatives considered

| Option                                   | Pros                                                                                                                   | Cons                                                                                                                                                                    |
| ---------------------------------------- | ---------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `ToLower()` / `CurrentCultureIgnoreCase` | Follows the language rules of the player's device                                                                      | The result changes with device settings; breaks W3 in some cultures; `ToLower().Equals(...)` is flagged by code analysis rule CA1862                                    |
| `InvariantCultureIgnoreCase`             | Same result on every device                                                                                            | Still a linguistic comparison: it follows Unicode language rules that W3 does not define, such as treating different Unicode forms of the same accented letter as equal |
| **`OrdinalIgnoreCase`**                  | Compares the characters themselves, ignoring only case, which is what W3 says; deterministic; no culture data involved | Two texts that look the same but use different Unicode forms (a precomposed `ó` vs `o` plus a combining accent) are treated as different                                |

## Decision

Texts covered by W3 are compared with `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)`, after surrounding whitespace has been removed. Methods that read the device culture (`ToLower()`, `ToUpper()`, comparisons without a `StringComparison`) are not used for W3.

## Consequences

**Positive**

- The domain gives the same answer on every device and in every test run.
- The code states the rule directly: "equal, ignoring case".
- Accents count, as W3 requires, without extra code.

**Negative / accepted trade-offs**

- Texts that differ only in their Unicode form are treated as different. Accepted because names are typed on the same phone keyboard during a match, so both forms are unlikely to appear together.
- The comparison is written inline in `Match`. When W2 needs the same rule, it must use the same comparison.

**When to revisit**

- When W2 adds a second place that compares texts: decide whether the rule should live in one place instead of being repeated.
- If texts start coming from sources that may use different Unicode forms (for example an imported word list), consider normalizing them when they are stored.
