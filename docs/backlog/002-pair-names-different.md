# 002: A match has two pairs with different names

- **Mode:** human
- **Size:** S (≤ 2h)
- **Rules:** M1 (exactly two pairs, names are different), W3

## Context

The players tell the pairs apart by name on the preparation screen (R1), so two pairs with the same name would be confusing. A single pair cannot check this rule, because it does not know the other pair. The match holds both pairs, so the match owns the rule.

Names are compared with W3: letter case and surrounding whitespace are ignored; accents and cedilla count. Pair names are already stored trimmed (item 001).

Choosing the first pair with the die (M2) is a separate item.

## Acceptance criteria

- [x] **Given** two pairs named `"Super Couple"` and `"The Rivals"`, **when** a match is created, **then** the match exists with both pairs.
- [x] **Given** two pairs with the same name (`"Super Couple"` and `"Super Couple"`), **when** a match is created, **then** creation is rejected.
- [x] **Given** two names that differ only in letter case (`"Super Couple"` and `"super couple"`), **when** a match is created, **then** creation is rejected.
- [x] **Given** two names that differ only in surrounding whitespace (`"Super Couple"` and `"  Super Couple "`), **when** a match is created, **then** creation is rejected.
- [x] **Given** two names that differ only by an accent (`"Avó"` and `"Avô"`), **when** a match is created, **then** the match exists with both pairs.
- [x] **Given** a missing pair (`null`), **when** a match is created, **then** creation is rejected.
