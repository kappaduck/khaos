## Mutation testing

Stryker.NET mutated the code this pull request changes. A surviving mutant shows on its line in *Files changed*,
and the full reports are in the [artifacts of the run](https://github.com/kappaduck/khaos/actions/runs/7).

### Khaos.Internal.Analyzers

| File                                        |  Score | Killed | Timeout | Survived | No coverage |
| :------------------------------------------ | -----: | -----: | ------: | -------: | ----------: |
| `Events/EventCaseRules.cs`                  | 50.00% |      1 |       0 |        0 |           1 |
| `Interop/InteropBoolMarshallingAnalyzer.cs` | 75.00% |      2 |       1 |        1 |           0 |

Score: 66.67%, 4 of 6 mutants detected.

### Khaos.Analyzers

| File      |  Score | Killed | Timeout | Survived | No coverage |
| :-------- | -----: | -----: | ------: | -------: | ----------: |
| `Rule.cs` | 50.00% |      1 |       0 |        1 |           0 |

Score: 50.00%, 1 of 2 mutants detected.
