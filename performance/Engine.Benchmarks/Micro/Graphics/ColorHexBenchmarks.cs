// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Graphics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Graphics;

public class ColorHexBenchmarks
{
    [Params("#DC143C", "#DC143C80", "#ABC")]
    public string Hex { get; set; } = "";

    [Benchmark(Baseline = true)]
    public Color FromHex() => Color.FromHex(Hex);

    [Benchmark]
    public Color TryFromHex()
    {
        Color.TryFromHex(Hex, out Color color);
        return color;
    }
}
