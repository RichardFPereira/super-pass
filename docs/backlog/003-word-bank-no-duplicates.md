# 003: The word bank never contains the same word twice

- **Mode:** human
- **Size:** S (≤ 2h)
- **Rules:** W2, W3, W4 (surrounding whitespace only), W5 (missing and empty texts only), W6

## Context

The word bank is maintained by hand by the Tech Lead, outside the app. Typing the list by hand makes mistakes likely (a copy and paste, a capital letter, a trailing space). A repeated word would let the same word appear twice in one match from the players' point of view, against the intent of M6.

A mistake in the list must never stop the players from playing: they cannot fix the list during a match. So the bank does not reject a bad list; it leaves out the texts that break the rules, silently (warning, see "Errors vs warnings"), and keeps the first of repeated words (W2). Logging what was left out is a later item.

A missing list (`null`) is different: it is a programming bug, not a typing mistake, so it is rejected (ADR-0003).

Words are compared with W3: letter case and surrounding whitespace are ignored; accents and cedilla count. ADR-0004 asks to revisit where the comparison lives when W2 brings a second place that compares texts; this is that item. How the work is split between a word and the bank is a design decision for the Tech Lead.

Order matters (W6): texts are cleaned first, then invalid ones are left out, then repeated ones.

Out of this item: hyphen cleaning (W4) and the letters-only rule (W5) are item 004; the minimum of 40 words (M5) and drawing words (M6, R2) are later items.

## Acceptance criteria

- [x] **Given** the texts `"Casa"` and `"Praia"`, **when** a word bank is created, **then** the bank has both words.
- [x] **Given** the same text twice (`"Casa"`, `"Casa"`), **when** a word bank is created, **then** the bank has `"Casa"` only once.
- [x] **Given** two texts that differ only in letter case (`"casa"`, `"Casa"`), **when** a word bank is created, **then** the bank has only the first one (`"casa"`).
- [x] **Given** two texts that differ only in surrounding whitespace (`"Casa"`, `"  Casa "`), **when** a word bank is created, **then** the bank has only `"Casa"`.
- [x] **Given** two texts that differ only by an accent (`"avó"`, `"avô"`), **when** a word bank is created, **then** the bank has both words.
- [x] **Given** a text with whitespace at the beginning or at the end (`"  Casa"`, `"Casa\t"`), **when** a word bank is created, **then** the bank has the word trimmed (`"Casa"`).
- [x] **Given** an empty text (`""`) or a text made only of whitespace (`"   "`, `"\t"`) next to `"Casa"`, **when** a word bank is created, **then** the bank has only `"Casa"`.
- [x] **Given** a missing text (`null`) next to `"Casa"`, **when** a word bank is created, **then** the bank has only `"Casa"`.
- [x] **Given** no list of texts (`null`), **when** a word bank is created, **then** creation is rejected.
