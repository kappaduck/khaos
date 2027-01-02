# Analyzers

They read the code while someone types it, and say what is wrong before it runs.

| Project | Its codes | Who sees them |
| :--- | :--- | :--- |
| `Khaos.Analyzers` | `KHAOS`, and `KHS` for a compiler warning it removes | The person who makes a game |
| `Khaos.CodeFixes` | | The same person, as quick actions in the editor |
| `Khaos.Internal.Analyzers` | `KHI` | Only us, in this repository |

## Pick a number

The first digit is the topic. Take the next free number of the topic.

| `KHAOS` and `KHS` | Topic | | `KHI` | Topic |
| :--- | :--- | :--- | :--- | :--- |
| `0xx` | The project, checked by the build files | | `0xx` | The calls to SDL |
| `1xx` | The game | | `1xx` | The events |
| `2xx` | Events | | `2xx` | The shape of the engine |
| `3xx` | Input | | `3xx` | The tests |
| `4xx` | Assets | | | |
| `5xx` | Drawing and mathematics | | | |

`6xx` to `9xx` are kept for the sound, the menus, the files with the network, and the tools. A test fails when the
number of a rule does not match its topic.

## Add a rule

1. Add it to `Descriptors.cs`, with the address of its page.
2. Add its line to `AnalyzerReleases.Unshipped.md`. The build fails without it.
3. Write the analyzer, in the folder of its topic.
4. Write its tests. Test the code as it is once the generators have run, since a test does not run them.
5. Write its page in `docs/rules/`, from one that exists. Somebody is stuck when they open it, so it says what happened in two
   sentences, then **Fix it**, **What you see** with the real message, and **Why**. End with when to turn it off, if it can be.
6. For a `KHAOS` rule, add the page to `docs/rules/toc.yml` and `docs/rules/readme.md`.

A `KHS` goes in `Suppressions.cs` instead, and skips step 2.
