// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Assets;

[NotInParallel(Sequential.Engine)]
internal sealed class AssetLibraryLockedFileTests : IDisposable
{
    private const string Story = "story.txt";

    private readonly AssetLibrary _assets = new();
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("khaos-locked-");
    private readonly TestGraphics _graphics = new();

    private readonly string _file;

    public AssetLibraryLockedFileTests()
    {
        _file = Path.Combine(_folder.FullName, Story);
        File.WriteAllText(_file, "Once upon a pond");

        _assets.Ready(_graphics.Renderer, _folder.FullName, NullLogger.Instance);
    }

    public void Dispose()
    {
        _assets.Unload();
        _graphics.Dispose();
        _folder.Delete(true);
    }

    [Test]
    public async Task LoadShouldGiveTheKeyOfAFileThatAnotherProgramHolds()
    {
        await using FileStream held = new(_file, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Text(Story)));

        await exception.Path.Should().BeEqualTo(Story);
    }

    [Test]
    public async Task LoadShouldSayThatTheHeldFileCouldNotBeOpened()
    {
        await using FileStream held = new(_file, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => _assets.Load(Asset.Text(Story)));

        await exception.Message.Should().StartWith($"The file '{Story}' could not be opened: ");
    }
}
