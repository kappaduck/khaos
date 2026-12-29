// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;
using TUnit.Core.Enums;

namespace KappaDuck.Khaos.Tests.Assets;

[NotInParallel(Sequential.Engine)]
internal sealed class AssetLibraryPathTests : IDisposable
{
    private readonly AssetLibrary _assets = new();
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Renderer _renderer;

    public AssetLibraryPathTests()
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
    public async Task LoadShouldTakeABackslashAsASlash()
    {
        Texture first = _assets.Load(Asset.Image(TestAssets.Quadrants));

        Texture second = _assets.Load(Asset.Image(@"assets\quadrants.png"));

        await second.Should().BeSameReferenceAs(first);
    }

    [Test]
    public async Task LoadShouldReturnTheSameTextureForAPathWithADot()
    {
        Texture first = _assets.Load(Asset.Image(TestAssets.Quadrants));

        Texture second = _assets.Load(Asset.Image("./assets/quadrants.png"));

        await second.Should().BeSameReferenceAs(first);
    }

    [Test]
    public async Task LoadShouldReturnTheSameTextureForAPathWithTwoSlashes()
    {
        Texture first = _assets.Load(Asset.Image(TestAssets.Quadrants));

        Texture second = _assets.Load(Asset.Image("assets//quadrants.png"));

        await second.Should().BeSameReferenceAs(first);
    }

    [Test]
    public async Task LoadShouldReturnTheSameTextureForAPathThroughASubfolder()
    {
        Texture first = _assets.Load(Asset.Image(TestAssets.Quadrants));

        Texture second = _assets.Load(Asset.Image("assets/sprites/../quadrants.png"));

        await second.Should().BeSameReferenceAs(first);
    }

    [Test]
    public async Task LoadShouldRefuseAFullPath()
    {
        string path = TestAssets.FullPathOf(TestAssets.Quadrants);

        await Assert.That(() => _assets.Load(Asset.Image(path)))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    public async Task LoadShouldRefuseAPathOutOfTheGameFolder()
    {
        await Assert.That(() => _assets.Load(Asset.Image("../quadrants.png")))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    public async Task LoadShouldRefuseAPathThatGoesOutOfTheGameFolderAndBack()
    {
        string path = $"../{Path.GetFileName(Path.TrimEndingDirectorySeparator(TestAssets.Root))}/{TestAssets.Quadrants}";

        await Assert.That(() => _assets.Load(Asset.Image(path)))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    [RunOn(OS.Windows)]
    public async Task LoadShouldRefuseAPathInAnotherCaseOnWindows()
    {
        await Assert.That(() => _assets.Load(Asset.Image("Assets/Quadrants.png")))
                    .ThrowsExactly<AssetLoadException>();
    }

    [Test]
    [RunOn(OS.Windows)]
    public async Task LoadShouldNameTheFileAsOnTheDiskOnWindows()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Image("Assets/Quadrants.png")));

        await exception.Message.Should().Contain($"'{TestAssets.Quadrants}'");
    }

    [Test]
    [RunOn(OS.Windows)]
    public async Task LoadShouldRefuseAPathInAnotherCaseAfterTheRightOneOnWindows()
    {
        _ = _assets.Load(Asset.Image(TestAssets.Quadrants));

        await Assert.That(() => _assets.Load(Asset.Image("assets/Quadrants.png")))
                    .ThrowsExactly<AssetLoadException>();
    }
}
