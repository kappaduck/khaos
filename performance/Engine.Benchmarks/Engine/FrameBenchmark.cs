// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Benchmarks.Frames;
using KappaDuck.Khaos.Graphics;

namespace KappaDuck.Khaos.Benchmarks.Engine;

public abstract class FrameBenchmark
{
    private protected RunningLoop Loop { get; set; } = null!;

    [GlobalCleanup]
    public void StopEngine() => Loop.Dispose();

    private protected void StartDrawing(Action<Canvas> draw, Action<AssetLibrary>? load = null) => Loop = Headless.Start(new DrawingGame(draw, load));
}
