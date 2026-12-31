// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Graphics.Rendering;

namespace KappaDuck.Khaos.Benchmarks.Micro.Graphics.Rendering;

public class CircleSegmentsBenchmarks
{
    [Params(4f, 64f, 1_024f)]
    public float Radius { get; set; }

    [Benchmark]
    public int For() => CircleSegments.For(Radius);
}
