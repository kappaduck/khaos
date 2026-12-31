// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Mathematics;

public class AngleBenchmarks
{
    private const int Seed = 42;

    private readonly Angle _turn = Angle.FromDegrees(3f);

    private Angle[] _from = [];
    private Angle[] _to = [];

    [Params(16, 256, 4096)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        Random random = new(Seed);

        _from = new Angle[Count];
        _to = new Angle[Count];

        for (int i = 0; i < Count; i++)
        {
            _from[i] = Angle.FromDegrees((random.NextSingle() * 1440f) - 720f);
            _to[i] = Angle.FromDegrees((random.NextSingle() * 1440f) - 720f);
        }
    }

    [Benchmark]
    public Angle Lerp()
    {
        Angle sum = Angle.Zero;

        for (int i = 0; i < _from.Length; i++)
            sum += Angle.Lerp(_from[i], _to[i], 0.25f);

        return sum;
    }

    [Benchmark]
    public Angle MoveTowards()
    {
        Angle sum = Angle.Zero;

        for (int i = 0; i < _from.Length; i++)
            sum += _from[i].MoveTowards(_to[i], _turn);

        return sum;
    }

    [Benchmark]
    public Angle Normalize()
    {
        Angle sum = Angle.Zero;

        foreach (Angle angle in _from)
            sum += angle.Normalize();

        return sum;
    }

    [Benchmark]
    public Angle NormalizeSigned()
    {
        Angle sum = Angle.Zero;

        foreach (Angle angle in _from)
            sum += angle.NormalizeSigned();

        return sum;
    }
}
