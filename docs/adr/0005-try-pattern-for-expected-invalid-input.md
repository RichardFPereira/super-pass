# ADR-0005: Use the Try pattern when invalid input is an expected outcome

- **Status:** Accepted
- **Date:** 2026-11-23
- **Deciders:** Tech Lead (@RichardFPereira)
- **Related:** ADR-0003, backlog items 003 and 004

## Context

ADR-0003 decided that domain classes validate in their constructors and throw exceptions, so an invalid object never exists. That works when invalid input must be **rejected**: two pairs with the same name stop the match from being created.

The revised word rules (W2, W5) bring a different case. The word bank is built from a list maintained by hand by the Tech Lead. A text that is not a valid word (`null`, empty, only whitespace and, in item 004, digits or more than one word) is **left out silently** so that a mistake in the list never stops the players from playing. For the bank, an invalid text is a normal, expected outcome, not an error.

`Word` must stay always valid: `new Word(...)` with an invalid text still throws, as ADR-0003 says, because a caller that passes invalid text to the constructor has a bug. The bank, however, needs a way to turn each text into a `Word` **or learn that it cannot**, without treating that as a failure.

## Alternatives considered

| Option                                                                                                          | Pros                                                                                                                                                      | Cons                                                                                                                                                                                                         |
| --------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Constructor throws; the bank catches the exception and skips the text                                           | No new member on `Word`                                                                                                                                   | Exceptions used as control flow for an expected outcome; catching `ArgumentException` also hides real bugs (`ArgumentNullException` is a subclass); exceptions are costly on a path that runs for every text |
| Constructor throws; `Word` also offers a check (e.g. "is this text valid?") that the bank calls before creating | Simple to read                                                                                                                                            | Two calls for one job; the check and the constructor can drift apart; the bank needs the **cleaned** text to compare words (W6), so cleaning would run twice or leak into the bank                           |
| **Constructor throws; `Word` also offers a static `TryCreate` (Try pattern)**                                   | One call gives the cleaned `Word` or `false`; same convention as `int.TryParse` and `Dictionary.TryGetValue`; the constructor keeps its ADR-0003 contract | Two entry points to create a `Word`, both to be tested; `out` parameters are less natural to read than a return value                                                                                        |
| Factory that returns `Word?` (`null` when invalid)                                                              | One entry point, short call site                                                                                                                          | Less explicit than a `bool`: the meaning of `null` is not in the name; not the usual .NET convention for this case                                                                                           |
| Result pattern                                                                                                  | Can say **why** a text was left out                                                                                                                       | Rejected by ADR-0003 for now; needs a hand-written type or a new dependency; no caller needs the reason yet                                                                                                  |

## Decision

When a caller of a domain type receives invalid input as an **expected outcome**, the type offers a static Try method next to its throwing constructor:

```csharp
public static bool TryCreate(string? text, [NotNullWhen(true)] out Word? word)
```

- It returns `true` and a valid, cleaned object when the input follows the rules.
- It returns `false` and `null` when it does not, **including when the input is `null`**. It never throws for invalid input.
- The constructor keeps the ADR-0003 contract: it throws for invalid input.
- Both entry points apply the **same rules, written once**. How they share them is an implementation choice.
- Tests of the Try method assert the returned `bool` and the `out` value.

This applies to `Word` now. Other types get a Try method only when a caller needs one; `Pair` does not, because an invalid pair name is still rejected (M1).

ADR-0003 still holds for rejected input. This ADR adds the case it did not cover; it does not supersede it.

## Consequences

**Positive**

- No exception is thrown or caught on the normal path of building the word bank.
- `Word` stays always valid: no entry point returns an invalid `Word`.
- The rules of a word live in `Word` only; the bank only decides what to do with the answer (keep or leave out).
- Follows a convention any .NET developer already knows.

**Negative / accepted trade-offs**

- Two ways to create a `Word`, and both need tests.
- `TryCreate` says only **whether** the text is valid, not **why**. A caller that needs the reason does not get it.

**When to revisit**

- When the texts left out of the word bank are logged (out of scope for now) and the log needs the reason (missing text, empty, invalid character). Options then: a Try method that also returns the reason, or the Result pattern through a new ADR.
- If a third type needs the same pattern, check that the convention still fits.
