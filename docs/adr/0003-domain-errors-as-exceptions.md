# ADR-0003: Report domain rule violations with exceptions

- **Status:** Accepted
- **Date:** 2026-11-19
- **Deciders:** Tech Lead (@RichardFPereira)
- **Related:** ADR-0001, backlog items 001 and 002

## Context

The business rules list invariants (M1, M5, M6, R6, W2) whose violation must be **rejected with a message that says why**. Item 001 (`Pair`) and item 002 (`Match`) were the first places the domain had to reject an action, so the project needed a way to signal it.

Two kinds of failure appeared:

- **Programming bugs**: a caller passes `null` where a pair is required. Correct code never does this.
- **Expected rule violations**: players type the names, so two pairs with the same name is normal input that the domain must refuse.

The .NET convention is that exceptions signal failures, and the Result pattern is the common alternative for failures the caller is expected to handle. No caller of the domain exists yet (the Blazor UI is not built), so nothing tells us how the caller wants to receive the error.

## Alternatives considered

| Option                                           | Pros                                                                                                                       | Cons                                                                                                                                                                                                              |
| ------------------------------------------------ | -------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Exceptions (standard .NET types)**             | Built in; no extra types or dependency; a constructor can reject invalid state directly, so an invalid object never exists | The caller cannot see in the signature that the call may fail; a bug and a rule violation can share the same base type (`ArgumentException`)                                                                      |
| Result pattern                                   | Failure is explicit in the return type; no exception cost on a normal path                                                 | A constructor cannot return a Result, so creation moves to a factory method; needs a `Result` type written by hand or a new dependency; `Pair` (item 001) would change too, or the project would mix two patterns |
| Custom domain exception (e.g. `DomainException`) | The UI could catch rule violations apart from bugs                                                                         | A new type and pattern with no consumer asking for it yet                                                                                                                                                         |

## Decision

Domain classes validate in their constructors and methods and throw standard .NET exceptions:

- `ArgumentNullException` when a required argument is `null` (a programming bug). Each argument is checked separately so that `ParamName` names the one that was missing.
- `ArgumentException` when an argument, or a combination of arguments, breaks a business rule (for example M1: two pairs with the same name).
- `InvalidOperationException` when an action is invalid for the current state of an object.

The domain never throws `NullReferenceException` on purpose: it is reserved for the runtime and means a bug (code analysis rule CA2201).

Tests assert the exception type. Exception messages and `ParamName` are not asserted for now.

## Consequences

**Positive**

- One error mechanism across the domain, the same one `Pair` already uses.
- Objects are always valid: if a constructor returns, the invariants hold.
- No new type or dependency.

**Negative / accepted trade-offs**

- Method signatures do not show that a call can fail; callers must know which exceptions to catch.
- A rule violation (`ArgumentException`) and a null bug (`ArgumentNullException`, a subclass) are told apart only by their type. A caller that catches `ArgumentException` also catches the null case.
- Messages are not protected by tests, so their wording can regress unnoticed.

**When to revisit**

- When the UI starts calling the domain and needs to tell rule violations apart from bugs, or to show the message to the players. Options then: a domain exception type, or the Result pattern through a new ADR that supersedes this one.
- If the message becomes part of the contract (shown on screen), start asserting it in tests.
