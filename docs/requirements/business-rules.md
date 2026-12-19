# Business rules — Increment 1: a match of normal rounds

Decided by the Tech Lead on 2026-11-17; word rules (W2, W4–W6) revised on 2026-11-20; W5 Latin letters defined on 2026-11-27; word bank management (WB1–WB2) added on 2026-12-19. Played on a single phone, passed between players. No money round yet.

## Glossary
| Term | Meaning |
|---|---|
| **Match** | A full game, from start until it ends. In this increment it ends after the normal rounds (M4). |
| **Pair** | A team of two players. The game knows the pair, never which player gives clues or guesses. |
| **Round** | One pair's turn: 30 seconds to guess up to 5 words. |
| **Clue giver** | The pair member holding the phone. Sees the word, gives **oral** clues, and taps *Hit* or *Skip*. Not modelled by the game. |
| **Word bank** | All words available to the game. Its content is original and maintained by the administrator, inside the app. It is built from a list of texts; texts that are not valid words or that repeat a word are left out (W2, W4–W6). |
| **Drawn word** | A word taken from the bank for a round. A drawn word is **used** for the rest of the match. |
| **Round queue** | The 5 words drawn for a round, in the order they are shown. |
| **Hit** | The clue giver confirms the partner guessed the word on screen. |
| **Skip** | The word on screen moves to the end of the round queue. |
| **Administrator** | The only person who can add, edit or remove words in the word bank. Not a player. |

## Match
- **M1.** A match has exactly two pairs. Each pair has a required name, and the two names are different. A name is stored without surrounding whitespace: `"  Super Couple\t"` is stored as `"Super Couple"`.
- **M2.** Before the first round, each pair rolls a virtual six-sided die. The higher number plays first. On a tie, both pairs roll again until one number is higher. After that, pairs alternate, one round at a time: first pair, second pair, first pair, second pair...
- **M3.** Each pair plays 4 rounds.
- **M4.** In this increment, the match ends after the 4th round of each pair and shows the final score of both pairs.
- **M5.** A match cannot start if the word bank has fewer than 40 words.
- **M6.** A word is never drawn twice in the same match. A new match starts with all words of the bank available again.

## Round
- **R1.** A round starts in a preparation state that shows the name of the pair whose turn it is. No word is shown.
- **R2.** When the clue giver starts the round, 5 words not yet drawn in the match are drawn, the 30-second timer starts, and the first word is shown.
- **R3.** A *Hit* gives the pair 1 point and removes the word from the round queue.
- **R4.** A *Skip* moves the word to the end of the round queue. It may be shown again in the same round.
- **R5.** The round ends when all 5 words are hit or when the 30 seconds run out, whichever comes first.
- **R6.** After the round ends, no *Hit* or *Skip* is accepted. The word on screen when time runs out earns no point.
- **R7.** A pair's match score is the sum of its hits across its rounds.

## Words
- **W1.** All 5 drawn words of a round are used (M6), whether they were hit, skipped, on screen when time ran out, or never shown.
- **W2.** The word bank never contains the same word twice (compared with W3). When the list has the same word more than once, the first one stays and the others are left out: from `"casa"`, `"Casa"`, only `"casa"` stays.
- **W3.** Two texts (pair names in M1, words in W2) are the same when they match ignoring letter case and surrounding whitespace (spaces, tabs, line breaks). Accents and cedilla count: `Casa` and `casa ` are the same word; `avó` and `avô` are different words.
- **W4.** Each text in the list is cleaned before it enters the bank: surrounding whitespace is removed, hyphens at the beginning or at the end are removed, and two or more hyphens in a row become one. `"  Caixa "` → `"Caixa"`; `"-chuva"` → `"chuva"`; `"guarda--chuva"` → `"guarda-chuva"`.
- **W5.** After cleaning, a text is a valid word when it is not empty and has only letters of the Latin alphabet (with or without accents, including `ç`) and hyphens. Any other text is left out of the bank: a missing text (`null`), an empty text (`""`, `"   "`, `"-"`), or a text with any other character, such as a digit, a space between words, an apostrophe, a quote or a letter from another alphabet (`"3D"`, `"caixa d'água"`, `"d'água"`). Valid: `"guarda-chuva"`, `"pé-de-moleque"`, `"maçã"`. An accent typed as a separate character after the letter (Unicode combining mark) is not a letter, so a text with one is left out (see ADR-0004). A Latin letter is a letter with upper and lower case (Unicode categories Lu and Ll) up to the end of the Latin Extended-B block (U+024F). So letters without case are left out, such as `ª`, `º` and click letters (`ǃ`), and so are Latin letters beyond Latin Extended-B, such as Vietnamese `ạ`. The micro sign `µ` has letter case and is accepted.
- **W6.** The bank is built in this order: clean each text (W4), leave out the invalid ones (W5), then leave out the repeated ones (W2). So `"guarda--chuva"` and `"guarda-chuva"` are the same word, and only the first stays.

## Word bank management
- **WB1.** Only the administrator can add, edit or remove words, and only after logging in.
- **WB2.** A word that is added or edited is first cleaned (W4) and then saved. It is rejected with a message that says why when, after cleaning, it is not a valid word (W5) or it is the same as another word in the bank (W2, W3). `"  -chuva"` is saved as `"chuva"`; `"3D"` is rejected; `"Casa"` is rejected when `"casa"` is already in the bank.

## Errors vs warnings
| Kind | Rules | Behaviour |
|---|---|---|
| **Invariant (error)** | M1, M5, M6, R6, WB2 | The action is **rejected** and the message says why. Examples: two pairs with the same name; starting a match with fewer than 40 words; a *Hit* after the 30 seconds; adding a word that is invalid or already in the bank. |
| **Warning** | W2, W5 | The text is **left out silently** and the action goes on, so a mistake in the word list never stops the players from playing. The bank is maintained by the administrator, not by the players, so the players cannot fix it during a match. The left-out texts are to be logged for the administrator later (see out of scope). |

Errors and warnings are about the players' input, the administrator's input and the word list. A missing list of words (`null`) is a programming bug, not a word mistake, and is rejected (ADR-0003).

## Out of scope (for now)
Money round and prize · winning condition and tie-break · words running out in the middle of a match · player names and roles · online play on several phones · logging the texts left out of the word bank · letters from alphabets other than Latin.
