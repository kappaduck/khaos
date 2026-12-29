// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Tests.Fixtures.Ponds;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;
using TUnit.Core.Enums;

namespace KappaDuck.Khaos.Tests.Assets;

[NotInParallel(Sequential.Engine)]
internal sealed class AssetLoaderTests : IDisposable
{
    private readonly AssetLibrary _assets = new();
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Renderer _renderer;

    public AssetLoaderTests()
    {
        _window.Open(null, _options);

        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
        _assets.Ready(_renderer, TestAssets.Root, NullLogger.Instance);
    }

    public void Dispose()
    {
        _assets.Unload();
        _renderer.Dispose();
        _window.Close();

        _session.Dispose();
    }

    [Test]
    public async Task LoadShouldGiveWhatTheLoaderReads()
    {
        Pond pond = _assets.Load(Asset.Custom<Pond, PondLoader>(TestAssets.Harbor));

        await pond.Name.Should().BeEqualTo(TestAssets.HarborName);
    }

    [Test]
    [Arguments("assets/harbor.pond")]
    [Arguments(@"assets\harbor.pond")]
    [Arguments("./assets/harbor.pond")]
    public async Task LoadShouldReadAFileOnlyOnce(string path)
    {
        Pond first = _assets.Load(Asset.Custom<Pond, PondLoader>(TestAssets.Harbor));

        Pond second = _assets.Load(Asset.Custom<Pond, PondLoader>(path));

        await second.Should().BeSameReferenceAs(first);
    }

    [Test]
    public async Task LoadShouldKeepWhatEachLoaderReadsFromOneFile()
    {
        _ = _assets.Load(Asset.Custom<Pond, PondLoader>(TestAssets.Harbor));

        string text = _assets.Load(Asset.Text(TestAssets.Harbor));

        await text.Should().BeEqualTo(TestAssets.HarborName);
    }

    [Test]
    public async Task LoadShouldReadJsonIntoATypeOfTheGame()
    {
        PondLevel level = _assets.Load(Asset.Custom<PondLevel, PondLevelLoader>(TestAssets.HarborJson));

        await level.Name.Should().BeEqualTo(TestAssets.HarborName);
    }

    [Test]
    public async Task LoadShouldGiveTheErrorOfTheJson()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Custom<PondLevel, PondLevelLoader>(TestAssets.Harbor)));
        bool kept = exception.InnerException is JsonException;

        await kept.Should().BeTrue();
    }

    [Test]
    public async Task LoadShouldGiveThePathOfTheFileThatTheLoaderCannotRead()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Custom<Pond, FailingPondLoader>(TestAssets.Harbor)));

        await exception.Path.Should().BeEqualTo(TestAssets.Harbor);
    }

    [Test]
    public async Task LoadShouldNameTheLoaderThatThrows()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Custom<Pond, FailingPondLoader>(TestAssets.Harbor)));

        await exception.Message.Should().BeEqualTo("The file 'assets/harbor.pond' could not be read by FailingPondLoader: The pond has no water.");
    }

    [Test]
    public async Task LoadShouldKeepTheExceptionOfTheLoader()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Custom<Pond, FailingPondLoader>(TestAssets.Harbor)));
        bool kept = exception.InnerException is FormatException;

        await kept.Should().BeTrue();
    }

    [Test]
    public async Task LoadShouldThrowWhenTheLoaderGivesNothing()
    {
        await Assert.That(() => _assets.Load(Asset.Custom<Pond, EmptyPondLoader>(TestAssets.Harbor)))
                    .ThrowsExactly<AssetLoadException>();
    }

    [Test]
    public async Task LoadShouldThrowWhenTheFileOfALoaderIsMissing()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Text("assets/missing.txt")));
        bool kept = exception.InnerException is FileNotFoundException;

        await kept.Should().BeTrue();
    }

    [Test]
    public async Task LoadShouldRefuseAFileOfALoaderOutOfTheGameFolder()
    {
        await Assert.That(() => _assets.Load(Asset.Text("../harbor.pond")))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    [RunOn(OS.Windows)]
    public async Task LoadShouldRefuseAFileOfALoaderInAnotherCaseOnWindows()
    {
        await Assert.That(() => _assets.Load(Asset.Text("assets/Harbor.pond")))
                    .ThrowsExactly<AssetLoadException>();
    }

    [Test]
    public async Task UnloadShouldDisposeWhatALoaderGaveOnce()
    {
        Pond pond = _assets.Load(Asset.Custom<Pond, PondLoader>(TestAssets.Harbor));
        _ = _assets.Load(Asset.Custom<Pond, PondLoader>("./assets/harbor.pond"));

        _assets.Unload();

        await pond.Disposed.Should().BeEqualTo(1);
    }

    [Test]
    public async Task UnloadShouldDisposeTheOthersWhenOneThrows()
    {
        _ = _assets.Load(Asset.Custom<FrozenPond, FrozenPondLoader>(TestAssets.Harbor));
        Pond pond = _assets.Load(Asset.Custom<Pond, PondLoader>(TestAssets.Harbor));

        _ = Assert.ThrowsExactly<InvalidOperationException>(_assets.Unload);

        await pond.Disposed.Should().BeEqualTo(1);
    }

    [Test]
    public async Task LoadShouldThrowForALoaderOnceTheAssetsAreReleased()
    {
        _assets.Unload();

        await Assert.That(() => _assets.Load(Asset.Text(TestAssets.Harbor)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The assets are gone: the game has exited.");
    }
}
