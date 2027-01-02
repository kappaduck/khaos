# Performance

How Khaos is measured.

## Compared with 0.1.0

No change.

## One whole picture

### Event

| Method | Events | .NET 11.0 | NativeAOT 11.0 | Allocated |
| :--- | ---: | ---: | ---: | ---: |
| `FrameWithEvents` | 8 | 30.00 μs | 31.00 μs | - / 72 B |
| `FrameWithEvents` | 64 | 40.00 μs | 41.00 μs | - |

## One call at a time

Open the one that you need.

<details>
<summary>Color</summary>

| Method | Mean | Allocated |
| :--- | ---: | ---: |
| `Lerp` | 1 ns | - |

</details>

<details>
<summary>The computer that measured</summary>

```text
BenchmarkDotNet v1.0, a made-up computer
Memory: 16 GB
```

</details>
