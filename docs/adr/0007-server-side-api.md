# ADR-0007: Add a server-side ASP.NET Core API between the frontend and the data

- **Status:** Accepted
- **Date:** 2026-12-19
- **Deciders:** Tech Lead (@RichardFPereira)
- **Related:** ADR-0003, issue #13

## Context

Until now SuperPass had no server: the plan was a Blazor WebAssembly static site (README), with the word bank kept as a list maintained outside the app. Issue #13 changed the business rules: the word bank is now maintained by the administrator **inside the app** (WB1, WB2). This is the first rule that a static site cannot meet on its own:

- **WB1** says only the administrator, after logging in, can add, edit or remove words. Everything a static site does runs in the visitor's browser, and the visitor can read and change it (DevTools, a copied request). A login checked only in the browser protects nothing.
- **WB2** says an added or edited word is cleaned (W4) and rejected when it is invalid (W5) or already in the bank (W2, W3). If this check runs only in the browser, a changed request skips it and an invalid or repeated word reaches the bank. Checking "already in the bank" also needs the whole bank in one place, not a copy in each browser.
- The words must outlive a browser tab and be the same for every phone that starts a match (M5 needs at least 40 of them). So they need storage shared by all users. Which storage is a separate decision (next ADR), but whatever it is, the browser must not hold its credentials: Blazor WebAssembly downloads all its code to the visitor, so a connection string in it is public.

So there must be a component that runs where the visitor cannot change it, holds the storage credentials, checks the login and runs the domain rules before saving. This ADR decides what that component is. It is written now because the storage ADR depends on it: the database is reached only through it.

Forces:
- The domain (`SuperPass.Domain`) already implements W2–W6 in C#. The rules must run once, from that code, not be rewritten in another language or in the database.
- No new dependency without the Tech Lead's approval.
- This is a learning portfolio: the Tech Lead wants to practise a backend with layers in the .NET ecosystem, but only where a rule needs it.
- The project is small: one administrator, a word bank of tens or hundreds of words, no load to plan for.

## Alternatives considered

| Option | Pros | Cons |
|---|---|---|
| Frontend talks to the database directly | No server to build or host | Not possible safely: the credentials ship to every visitor, and WB1/WB2 run where they can be skipped |
| Backend-as-a-service with access rules in the database (e.g. Supabase, Firebase) | No server code; login and storage come ready | WB2 would be enforced by database policies or functions, outside `SuperPass.Domain`, so the rules live in two places and two languages; ties the project to one vendor's model; does not practise the backend the portfolio is for |
| Blazor Web App (ASP.NET Core hosts the Blazor client and serves its own endpoints in the same project) | One project and one deploy; same origin, so no CORS | Frontend and API change and deploy together; mixes the UI and the API in one project before any UI exists; moves away from the static site already planned |
| **Separate ASP.NET Core API project; the Blazor WebAssembly site stays static and calls it over HTTP** | The API runs on the server, so WB1 and WB2 cannot be skipped; it references `SuperPass.Domain`, so the rules run from the same code the tests cover; the frontend stays a static site; API and UI change and deploy separately; can be built and tested now, with no UI yet | Two deployables and two hosts; frontend and API are on different origins, so the API must allow the frontend's origin (CORS); one more project to maintain |

## Decision

Add a **server-side HTTP API built with ASP.NET Core**, as a new project under `src/` that references `SuperPass.Domain`.

1. The API is the **only** component that reaches the word bank's storage and holds its credentials.
2. The API **enforces WB1**: adding, editing and removing words require a logged-in administrator.
3. The API **enforces WB2 through the domain**: it calls `SuperPass.Domain` to clean and validate a word and does not repeat or change those rules itself. The API translates; the domain decides.
4. The frontend stays a **static Blazor WebAssembly site**. It gets and changes words only through the API, over HTTPS.
5. The API is a **single deployable** (a monolith). Splitting it into modules or services is not decided here.

Not decided here, each left to the first increment that needs it: the storage (next ADR), controllers or Minimal APIs, the login mechanism, the layers inside the API, where the API is hosted, and whether a match runs in the browser or on the server.

## Consequences

**Positive**

- WB1 and WB2 are enforced where the visitor cannot change them.
- The rules stay in one place: `SuperPass.Domain`, covered by its tests, is used by the API without change.
- Storage credentials never reach the browser.
- The API can be built and tested before any UI exists, following the order decided for the project (domain, then words in storage with an API, then UI).
- The frontend keeps its static-site model.

**Negative / accepted trade-offs**

- A second thing to run and host. The static host planned for the frontend (README) is not assumed to run .NET; where the API runs is decided by a hosting ADR when the first deploy needs it.
- The frontend and the API are on different origins, so the API must allow the frontend's origin (CORS), and requests from the browser cross the network.
- The domain errors (ADR-0003) now reach a caller for the first time: the API must turn a rejected word into an HTTP response whose message says why (WB2). How it does this is decided when the first endpoint is built.
- More moving parts for a small game: build, tests and the quality gates (ADR-0006) now cover one more project.

**When to revisit**

- When the frontend is built and keeping two deployables costs more than it gives: consider the Blazor Web App option.
- When the game itself needs a server (for example online play on several phones, today out of scope).
- If a hosting choice cannot run an ASP.NET Core app at an acceptable cost.

## Sources

No volatile facts (prices, quotas, licenses) are used in this ADR. Rules cited are from `docs/requirements/business-rules.md` as of 2026-12-19 (issue #13).
