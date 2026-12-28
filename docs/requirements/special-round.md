# Business rules — Special round

**Next increment: approved, not started.** Decided by the Tech Lead on 2026-12-28. Until this increment starts, the code follows `business-rules.md` alone.

These rules add to `business-rules.md` and use its glossary. A rule there stays valid unless [Changes to the existing rules](#changes-to-the-existing-rules) says otherwise.

## Glossary
| Term | Meaning |
|---|---|
| **Normal round** | What `business-rules.md` calls a round: 30 seconds to guess up to 5 words. |
| **Points** | The sum of a pair's hits in normal rounds (R7). |
| **Cycle** | 4 normal rounds for each pair, followed by one special round. |
| **Special round** | The part of a cycle in which each pair, one after the other, plays for prizes. |
| **Level** | One step of the special round, with its own prize and number of words (L1). |
| **Current level** | The next level a pair has to pass. It is 100,000 at the start of the match. |
| **Prize** | The value of the highest level a pair has passed, or 0 if it has passed none. |

## Cycle
- **C1.** A match is a sequence of cycles. After a special round in which no pair passes the 1,000,000 level, a new cycle starts. There is no limit of cycles.
- **C2.** Points are never reset. They keep adding up from one cycle to the next.
- **C3.** Before the normal rounds of every cycle, both pairs roll the virtual die, as in M2, to decide which pair plays first in them.
- **C4.** Before the normal rounds of a new cycle, and before the die is rolled, the bank must have at least 40 words not yet drawn in the match (2 pairs × 4 rounds × 5 words). If it has fewer, the match ends (E2). The first cycle is covered by the minimum to start a match (M5).

## Special round
- **S1.** The pair with more points in the match so far plays the special round first. On a tie, both pairs roll the virtual die, again until one number is higher; the higher number plays first.
- **S2.** Before the special round starts, the bank must have enough words not yet drawn in the match for **both** pairs to play all the levels they have left (L1). If it does not, the match ends before either pair plays (E2). The check is made once for the two pairs, so one pair never plays while the other is left without words.
- **S3.** The first pair plays until it fails a level or passes the 1,000,000 level. If it fails, the other pair then plays in the same way.
- **S4.** A pair starts at its current level. In its first special round that is 100,000. In the next ones, it is the level it failed last time: a pair that passed 100,000 and 250,000 and failed 500,000 plays for 500,000 again.
- **S5.** Hits in the special round do not add points.

## Level
- **L1.** Every level needs 5 hits in 90 seconds. What changes is the number of words drawn:

| Level (prize) | Words drawn | Hits to pass | Words for this and all later levels |
|---|---|---|---|
| 100,000 | 10 | 5 | 40 |
| 250,000 | 9 | 5 | 30 |
| 500,000 | 8 | 5 | 21 |
| 750,000 | 7 | 5 | 13 |
| 1,000,000 | 6 | 5 | 6 |

- **L2.** Before every level there is a pause screen with the name of the pair that plays next, the prize it is playing for and a button to continue. No word is shown and no time is counted, so the players can swap who gives clues and who guesses. When the button is pressed, the words of the level are drawn, the 90-second timer starts, and the first word is shown. The pause also appears when the turn passes to the other pair.
- **L3.** A *Hit* removes the word from the queue. A *Skip* moves the word to the end of the queue, and it may be shown again in the same level.
- **L4.** The level is **passed** at the 5th hit, even if there are words and time left. It is **failed** when the 90 seconds run out with fewer than 5 hits.
- **L5.** After the level ends, no *Hit* or *Skip* is accepted. The word on screen when time runs out does not count.
- **L6.** A pair that passes a level now holds that prize and goes on to the next level. The prize replaces the previous one and is not added to it: after passing 100,000 and 250,000, the prize is 250,000.
- **L7.** A pair that fails a level keeps the prize it already holds, and its turn in this special round ends.
- **L8.** All words drawn for a level are used (M6), including the ones never shown. Words of levels the pair did not reach were not drawn and stay available. A pair that plays a level again gets new words.

## End of the match
- **E1.** A pair that passes the 1,000,000 level wins, and the match ends at once. If it is the first pair of that special round, the other pair does not play.
- **E2.** When the bank does not have enough words for the next step (C4, S2), the match ends with a notice that the words have run out. The winner is decided in this order:
  1. The pair with the higher prize wins.
  2. If the prizes are equal, the pair with more points wins.
  3. If the points are also equal, the match is a draw.
- **E3.** The players may stop playing whenever they want. The game has no rule for it.

## Examples
| Situation | Result |
|---|---|
| Pair A has 14 points and pair B has 11 after the first 4 rounds each. | Pair A plays the special round first. |
| Pair A gets 5 hits at 100,000, 5 at 250,000 and 3 at 500,000. | Pair A holds 250,000. Pair B starts at 100,000. |
| In the next cycle, pair B has more points in total. | Pair B plays the special round first, from its own current level. Pair A resumes at 500,000. |
| A match is started with 119 words in the bank. | Rejected (M5). |
| Pair A resumes at 500,000 and pair B at 100,000. | The special round needs 21 + 40 = 61 words available. |
| Words run out. Pair A holds 250,000 with 20 points; pair B holds 100,000 with 30 points. | Pair A wins. |
| Words run out. Both hold 100,000; pair A has 20 points and pair B has 30. | Pair B wins. |

## How many words the bank needs
A consequence of the rules above, with no word repeated in a match:

| Words in the bank | What is guaranteed |
|---|---|
| 120 (minimum, M5) | The first special round: 40 for the normal rounds and 40 for each pair. |
| 180 | The second special round. |
| +60 | Each further special round. |

The 60 is the worst case for one more cycle: 40 words in the normal rounds, plus 10 for each pair that fails and replays the 100,000 level.

## Errors and match end
| Kind | Rules | Behaviour |
|---|---|---|
| **Invariant (error)** | M5, L5 | The action is rejected and the message says why: starting a match with fewer than 120 words, or a *Hit* after the 90 seconds. |
| **Match end** | C4, S2 | Not an error. The match ends with a notice and a result (E2). |

## Changes to the existing rules
To apply to `business-rules.md` when this increment starts, not before: the normal rounds are still being built on the current text.

| Where | Change |
|---|---|
| Introduction | "No money round yet" no longer holds. |
| Glossary: *Match* | It no longer ends after the normal rounds (E1, E2). |
| Glossary: *Round*, *Drawn word*, *Round queue* | They describe the normal round. Words are also drawn for a level, with a queue of 10 to 6 words. |
| **M2** | The die is rolled before the normal rounds of every cycle, not only before the first round of the match (C3). |
| **M3** | "4 rounds" becomes "4 normal rounds per cycle". |
| **M4** | Replaced by C1, E1 and E2. The match no longer ends after the 4th round of each pair. |
| **M5** | The minimum to start a match goes from 40 to **120 words**, so that every match has at least one special round. |
| Errors vs warnings | The M5 example "fewer than 40 words" becomes "fewer than 120 words". |
| **M6** | No change. It now also covers the words drawn for levels. |
| **R7** | The score adds up across all cycles (C2) and is called points, to tell it apart from the prize. |
| **W1** | Applies to normal rounds; L8 says the same for levels. |
| Out of scope | Remove "Money round and prize", "winning condition and tie-break" and "words running out in the middle of a match". |

`AGENTS.md` presents this file as the next increment, and `.claude/agents/reviewer.md` names only `business-rules.md`. Both need to treat this file as current rules when the increment starts.

The new M5 also changes what is already built: `MinimumWords` in `src/SuperPass.Domain/Match.cs`, the tests in `MatchTests.cs` that depend on the minimum, and the M5 line in `README.md`.
