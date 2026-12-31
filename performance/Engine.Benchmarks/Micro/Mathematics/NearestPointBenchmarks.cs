// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Mathematics;

public class NearestPointBenchmarks
{
    private const int Seed = 42;

    private readonly Point _player = new(640f, 360f);

    private Point[] _ducks = [];

    [Params(16, 256, 4096)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        Random random = new(Seed);

        _ducks = new Point[Count];

        for (int i = 0; i < Count; i++)
            _ducks[i] = new Point(random.NextSingle() * 1280f, random.NextSingle() * 720f);
    }

    [Benchmark(Baseline = true)]
    public int NearestByDistance()
    {
        int nearest = -1;
        float best = float.MaxValue;

        for (int i = 0; i < _ducks.Length; i++)
        {
            float distance = Point.Distance(_player, _ducks[i]);

            if (distance < best)
            {
                best = distance;
                nearest = i;
            }
        }

        return nearest;
    }

    [Benchmark]
    public int NearestByDistanceSquared()
    {
        int nearest = -1;
        float best = float.MaxValue;

        for (int i = 0; i < _ducks.Length; i++)
        {
            float distance = Point.DistanceSquared(_player, _ducks[i]);

            if (distance < best)
            {
                best = distance;
                nearest = i;
            }
        }

        return nearest;
    }
}
