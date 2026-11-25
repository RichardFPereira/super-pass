# 004: A word has only Latin letters and hyphens

- **Mode:** human
- **Size:** M (≤ 4h)
- **Rules:** W4 (hyphen cleaning), W5 (letters and hyphens only), W6, W2

## Context

A word in the game is a single word: the clue giver needs one clear target. Compound words with a hyphen are allowed (`"guarda-chuva"`); expressions with more than one word are not (`"caixa d'água"`). Only letters of the Latin alphabet count, with or without accents, including `ç`. Other alphabets are out of scope for now.

Stray hyphens are a typing mistake that can be fixed without asking: hyphens at the ends are removed and repeated hyphens become one (W4). Any other invalid text is left out of the bank silently (W5, warning), so a mistake in the list never stops the players from playing.

Cleaning happens before the repeated-word check (W6), so two texts that become the same after cleaning are one word, and the first stays (W2).

ADR-0004 noted that an accented letter can be typed as one character (`ó`) or as a letter followed by a separate accent mark. The separate mark is not a letter, so W5 leaves such a text out. This is accepted: phone keyboards type the single character.

Depends on item 003 (the word bank, trimming, missing and empty texts, repeated words).

## Acceptance criteria

- [ ] **Given** a compound word (`"guarda-chuva"`, `"pé-de-moleque"`), **when** a word bank is created, **then** the bank has the word as it is.
- [ ] **Given** words with accents or cedilla (`"maçã"`, `"avô"`), **when** a word bank is created, **then** the bank has the words as they are.
- [ ] **Given** a text with a hyphen at the beginning or at the end (`"-chuva"`, `"guarda-"`), **when** a word bank is created, **then** the bank has the word without it (`"chuva"`, `"guarda"`).
- [ ] **Given** a text with two or more hyphens in a row (`"guarda--chuva"`, `"guarda---chuva"`), **when** a word bank is created, **then** the bank has the word with one hyphen (`"guarda-chuva"`).
- [ ] **Given** a text made only of hyphens (`"-"`, `"---"`) next to `"Casa"`, **when** a word bank is created, **then** the bank has only `"Casa"`.
- [ ] **Given** a text with a digit (`"3D"`) next to `"Casa"`, **when** a word bank is created, **then** the bank has only `"Casa"`.
- [ ] **Given** a text with more than one word (`"caixa azul"`, `"caixa\tazul"`) next to `"Casa"`, **when** a word bank is created, **then** the bank has only `"Casa"`.
- [ ] **Given** a text with an apostrophe or quotes (`"d'água"`, `"caixa d'água"`, `"\"casa\""`) next to `"Casa"`, **when** a word bank is created, **then** the bank has only `"Casa"`.
- [ ] **Given** a text with letters from another alphabet (`"мир"`) next to `"Casa"`, **when** a word bank is created, **then** the bank has only `"Casa"`.
- [ ] **Given** two texts that are the same word after cleaning (`"guarda--chuva"`, `"guarda-chuva"`), **when** a word bank is created, **then** the bank has only the first one, cleaned (`"guarda-chuva"`).
