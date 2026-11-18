# 001: Pair name is required

- **Mode:** human
- **Size:** S (≤ 2h)
- **Rules:** M1 (first half: a pair has a required name), W3

## Context

A pair is shown by its name on the preparation screen (R1), so a pair without a name cannot exist. W3 says surrounding whitespace is ignored when comparing texts, so a name made only of whitespace is the same as an empty name. The name is stored trimmed (M1), so the screen never shows stray spaces.

The second half of M1 (the two names are different) involves two pairs and is a separate item.

## Acceptance criteria

- [x] **Given** a name with at least one visible character, **when** a pair is created, **then** the pair exists with that name.
- [x] **Given** no name (`null`), **when** a pair is created, **then** creation is rejected.
- [x] **Given** an empty name (`""`), **when** a pair is created, **then** creation is rejected.
- [x] **Given** a name made only of whitespace (`"   "`, `"\t"`), **when** a pair is created, **then** creation is rejected.
- [x] **Given** a name with whitespace at the beginning or at the end (`"  Super Couple"`, `"Super Couple\t"`), **when** a pair is created, **then** the pair exists with the name trimmed (`"Super Couple"`).
