---
paths:
  - "src/**/*.cs"
---

# XML docs of the public API

- Touch only the `///` comments of public types and members. Never a line of code, never an internal or private
  member (they have no comments at all, except the safety contract below).
- A quick reference: one or two sentences on what the member does, its unit and its default. A short value inline
  (`2560 × 1440`) is fine.
- Add a condition only when it changes what the developer does: two screens can share a name, so use `Key` to tell
  them apart; in the browser, the game always has a single screen.
- Leave out, even when true: code samples, performance and internals (allocations, caching), workflows that tie
  members together, edge cases such as `default` values. They go in a guide under `docs/`.
- Plain sentences without colons. Do not mention SDL.
- Start with what the reader looks for. The editor already shows `{ get; set; }`, so a summary never says "Gets or sets".

  | Member | Starts with | Such as |
  | :--- | :--- | :--- |
  | A type, a property | What it is | The size of the window, without its borders. |
  | A boolean | Whether | Whether the player can resize the window. |
  | A method | What it does | Loads an image. |
  | A method that answers yes or no | Checks whether | Checks whether the key is down. |
  | A constructor | Creates | Creates a circle with this radius. |
  | An event | What just happened | A key went down. |

- End a summary with the default value, when there is one ("Black by default.").
- Write `<see langword="true"/>`, `<see langword="false"/>` and `<see langword="null"/>`, never the plain word.
- Say how the developer meets a type, rather than what it "represents" (the time that `Update` receives).
- The order is `<summary>`, `<remarks>`, `<param>`, `<returns>`, then `<exception>`. An `<exception>` stays on one line, even a long
  one.
- Write for the people in "Who Khaos is for" (`CLAUDE.md`), and write the shortest version first, then cut again.

## The safety contract of an unsafe member

Under the updated memory safety rules, an `unsafe` member, internal or private, carries a `/// <safety>` block and
nothing else: no `<summary>`. It states what the caller must guarantee, one condition per sentence, with
`<paramref>` for the parameters. It may name SDL, since it is internal. The thread is never part of it: `GameThread`
keeps the main thread (the `design` skill, "Safe or unsafe").

```csharp
/// <safety>
/// <paramref name="memory"/> must be null or a pointer SDL allocated that has not been freed yet.
/// </safety>
internal static unsafe void Free<T>(T* memory) where T : unmanaged
```

- No `// SAFETY:` comment in the `unsafe { }` block that discharges the contract: the `<safety>` block is enough.
- RCS1139 (missing `<summary>`) is off everywhere in `rules/roslynator.editorconfig`: a member that is not public
  carries only its `<safety>`, and a public member always has its `<summary>`.
- IDE0380 keeps the `unsafe` modifier only when the `<safety>` block is there ([dotnet/roslyn#85842]); without it,
  the modifier shows as unnecessary.
- Claude writes these contracts in a design or in the conversation, not in the code (rule 2 of `CLAUDE.md`).

Source: [`<safety>`](https://learn.microsoft.com/dotnet/csharp/language-reference/xmldoc/recommended-tags) in the
recommended tags, and [Safety documentation] in the C# reference.

[dotnet/roslyn#85842]: https://github.com/dotnet/roslyn/pull/85842
[Safety documentation]: https://learn.microsoft.com/dotnet/csharp/language-reference/unsafe-code#safety-documentation
