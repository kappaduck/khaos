// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Benchmarks.Micro.Mathematics;

public class PointBenchmarks
{
    private const int Seed = 42;

    private readonly Rect _level = new(320f, 180f, 640f, 360f);

    private Point[] _from = [];
    private Point[] _to = [];

    [Params(16, 256, 4096)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        Random random = new(Seed);

        _from = new Point[Count];
        _to = new Point[Count];

        for (int i = 0; i < Count; i++)
        {
            _from[i] = new Point(random.NextSingle() * 1280f, random.NextSingle() * 720f);
            _to[i] = new Point(random.NextSingle() * 1280f, random.NextSingle() * 720f);
        }
    }

    [Benchmark]
    public float Clamp()
    {
        float sum = 0f;

        foreach (Point point in _from)
        {
            Point inside = point.Clamp(_level);
            sum += inside.X + inside.Y;
        }

        return sum;
    }

    [Benchmark]
    public long Floor()
    {
        long sum = 0;

        foreach (Point point in _from)
        {
            PointI cell = point.Floor();
            sum += cell.X + cell.Y;
        }

        return sum;
    }

    [Benchmark]
    public float Lerp()
    {
        float sum = 0f;

        for (int i = 0; i < _from.Length; i++)
        {
            Point point = Point.Lerp(_from[i], _to[i], 0.25f);
            sum += point.X + point.Y;
        }

        return sum;
    }

    [Benchmark]
    public float MoveTowards()
    {
        float sum = 0f;

        for (int i = 0; i < _from.Length; i++)
        {
            Point point = _from[i].MoveTowards(_to[i], 4f);
            sum += point.X + point.Y;
        }

        return sum;
    }

    [Benchmark]
    public long Round()
    {
        long sum = 0;

        foreach (Point point in _from)
        {
            PointI rounded = point.Round();
            sum += rounded.X + rounded.Y;
        }

        return sum;
    }
}
