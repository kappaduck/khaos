// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Benchmarks.Engine;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;

namespace KappaDuck.Khaos.Benchmarks.Micro.Assets;

[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class FirstLoadBenchmarks
{
    private const string LargeImage = "assets/pond.png";
    private const string LevelFile = "assets/harbor.level.json";
    private const string SmallImage = "assets/tile.png";
    private const string TextFile = "assets/harbor.txt";

    private readonly string _levelPath = FullPathOf(LevelFile);
    private readonly string _textPath = FullPathOf(TextFile);

    private TestGraphics _graphics = null!;

    [GlobalSetup]
    public void Setup() => _graphics = Headless.StartGraphics();

    [GlobalCleanup]
    public void Cleanup() => _graphics.Dispose();

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Image 32 × 32")]
    public bool SmallImageWithSDL() => LoadWithSDL(SmallImage);

    [Benchmark]
    [BenchmarkCategory("Image 32 × 32")]
    public object SmallImageWithKhaos() => LoadOnce(Asset.Image(SmallImage));

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Image 640 × 360")]
    public bool LargeImageWithSDL() => LoadWithSDL(LargeImage);

    [Benchmark]
    [BenchmarkCategory("Image 640 × 360")]
    public object LargeImageWithKhaos() => LoadOnce(Asset.Image(LargeImage));

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("JSON")]
    public object? JsonWithDotnet()
    {
        using FileStream file = File.OpenRead(_levelPath);
        return JsonSerializer.Deserialize(file, LevelJson.Default.Level);
    }

    [Benchmark]
    [BenchmarkCategory("JSON")]
    public object JsonWithKhaos() => LoadOnce(Asset.Custom<Level, LevelLoader>(LevelFile));

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Text")]
    public object TextWithDotnet() => File.ReadAllText(_textPath);

    [Benchmark]
    [BenchmarkCategory("Text")]
    public object TextWithKhaos() => LoadOnce(Asset.Text(TextFile));

    private static string FullPathOf(string path) => Path.Combine(AppContext.BaseDirectory, path);

    private T LoadOnce<T>(Asset<T> asset) where T : class
    {
        AssetLibrary assets = new();
        assets.Ready(_graphics.Renderer, AppContext.BaseDirectory, NullLogger.Instance);

        T loaded = assets.Load(asset);
        assets.Unload();

        return loaded;
    }

    private bool LoadWithSDL(string path)
    {
        SDL_Surface* surface = SDL3_image.Load(FullPathOf(path));

        unsafe
        {
            SDL_Texture* texture = SDL3.CreateTextureFromSurface(_graphics.Renderer.Handle, surface);
            bool loaded = texture is not null;

            SDL3.DestroySurface(surface);
            SDL3.DestroyTexture(texture);

            return loaded;
        }
    }
}
