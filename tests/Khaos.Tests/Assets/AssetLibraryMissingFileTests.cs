// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Assets;

[NotInParallel(Sequential.Engine)]
internal sealed class AssetLibraryMissingFileTests : IDisposable
{
    private readonly AssetLibrary _assets = new();
    private readonly TestGraphics _graphics = new();

    public AssetLibraryMissingFileTests()
    {
        _assets.Ready(_graphics.Renderer, TestAssets.Root, NullLogger.Instance);
    }

    public void Dispose()
    {
        _assets.Unload();
        _graphics.Dispose();
    }

    [Test]
    public async Task LoadShouldThrowWhenTheFileIsMissing()
    {
        await Assert.That(() => _assets.Load(Asset.Image(TestAssets.Missing)))
                    .ThrowsExactly<AssetLoadException>();
    }

    [Test]
    [Arguments("nowhere/duck.png")]
    [Arguments("assets/nowhere/duck.png")]
    [Arguments("assets/nowhere/deeper/duck.png")]
    public async Task LoadShouldThrowWhenTheFolderIsMissing(string path)
    {
        await Assert.That(() => _assets.Load(Asset.Image(path)))
                    .ThrowsExactly<AssetLoadException>();
    }

    [Test]
    public async Task LoadShouldSayThatAFolderCannotBeOpenedAsAFile()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Text("assets")));

        await exception.Message.Should().StartWith("The file 'assets' could not be opened: ");
    }

    [Test]
    public async Task LoadShouldNameTheMissingFile()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Image(TestAssets.Missing)));

        await exception.Message.Should().Contain(TestAssets.Missing);
    }

    [Test]
    public async Task LoadShouldGiveTheKeyOfTheMissingFile()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Image("./assets\\missing.png")));

        await exception.Path.Should().BeEqualTo(TestAssets.Missing);
    }

    [Test]
    public async Task LoadShouldKeepTheFileNotFoundExceptionOfTheMissingFile()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Image(TestAssets.Missing)));

        string? file = (exception.InnerException as FileNotFoundException)?.FileName;
        await file.Should().BeEqualTo(TestAssets.FullPathOf(TestAssets.Missing));
    }

    [Test]
    public async Task LoadShouldThrowWhenTheFileIsNotAnImage()
    {
        await Assert.That(() => _assets.Load(Asset.Image(TestAssets.Broken)))
                    .ThrowsExactly<AssetLoadException>();
    }

    [Test]
    public async Task LoadShouldTryAgainAfterAFileThatIsNotAnImage()
    {
        _ = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Image(TestAssets.Broken)));

        await Assert.That(() => _assets.Load(Asset.Image(TestAssets.Broken)))
                    .ThrowsExactly<AssetLoadException>();
    }
}
