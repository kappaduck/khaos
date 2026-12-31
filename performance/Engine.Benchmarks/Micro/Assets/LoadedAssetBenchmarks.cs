// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Benchmarks.Engine;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Benchmarks.Micro.Assets;

public class LoadedAssetBenchmarks
{
    private readonly AssetLibrary _assets = new();
    private readonly string _image = "assets/tile.png";
    private readonly string _level = "assets/harbor.level.json";
    private readonly string _text = "assets/harbor.txt";

    private TestGraphics _graphics = null!;

    [GlobalSetup]
    public void Setup()
    {
        _graphics = Headless.StartGraphics();
        _assets.Ready(_graphics.Renderer, AppContext.BaseDirectory, NullLogger.Instance);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _assets.Unload();
        _graphics.Dispose();
    }

    [Benchmark]
    public object LoadImageAlreadyLoaded() => _assets.Load(Asset.Image(_image));

    [Benchmark]
    public object LoadLevelAlreadyLoaded() => _assets.Load(Asset.Custom<Level, LevelLoader>(_level));

    [Benchmark]
    public object LoadTextAlreadyLoaded() => _assets.Load(Asset.Text(_text));
}
