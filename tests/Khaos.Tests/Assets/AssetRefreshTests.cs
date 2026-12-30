// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Graphics.Shapes;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Tests.Fixtures.Ponds;

namespace KappaDuck.Khaos.Tests.Assets;

[NotInParallel(Sequential.Engine)]
internal sealed class AssetRefreshTests : IDisposable
{
    private const string Duck = "assets/duck.png";
    private const string Story = "assets/story.txt";

    private readonly AssetLibrary _assets = new();
    private readonly ChangedAssetQueue _queue;
    private readonly SteppedClock _clock = new();
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("khaos-refresh-");
    private readonly LogRecorder _logs = new();
    private readonly string _root;
    private readonly TestGraphics _graphics = new();
    private readonly string _source;

    private readonly Renderer _renderer;

    public AssetRefreshTests()
    {
        _root = Path.Combine(_folder.FullName, "bin");
        _source = Path.Combine(_folder.FullName, "source");

        _ = Directory.CreateDirectory(Path.Combine(_root, "assets"));
        _ = Directory.CreateDirectory(_source);

        File.Copy(TestAssets.FullPathOf(TestAssets.Quadrants), Path.Combine(_root, Duck));
        File.WriteAllText(Path.Combine(_root, Story), "Once upon a pond");

        _renderer = _graphics.Renderer;

        _queue = new ChangedAssetQueue(_clock);
        _assets.Ready(_renderer, _root, _logs.CreateLogger("Assets"));
        _assets.Follow(_queue);
    }

    public void Dispose()
    {
        _assets.Unload();
        _graphics.Dispose();
        _logs.Dispose();
        _folder.Delete(true);
    }

    [Test]
    public async Task RefreshShouldChangeTheImageOfTheTexture()
    {
        Texture duck = _assets.Load(Asset.Image(Duck));

        Save("duck.png", TestAssets.LargeQuadrants);
        _assets.Refresh();

        await duck.Size.Should().BeEqualTo(new SizeI(8, 8));
    }

    [Test]
    public async Task RefreshShouldKeepTheSameTexture()
    {
        Texture duck = _assets.Load(Asset.Image(Duck));

        Save("duck.png", TestAssets.LargeQuadrants);
        _assets.Refresh();

        Texture loadedAgain = _assets.Load(Asset.Image(Duck));
        await loadedAgain.Should().BeSameReferenceAs(duck);
    }

    [Test]
    public async Task RefreshShouldLogTheFileThatChanged()
    {
        _ = _assets.Load(Asset.Image(Duck));

        Save("duck.png", TestAssets.LargeQuadrants);

        _assets.Refresh();
        string messages = Messages();

        await messages.Should().BeEqualTo("assets/duck.png changed, so the game uses the new one.");
    }

    [Test]
    public async Task RefreshShouldKeepTheImageWhenTheNewOneCannotBeRead()
    {
        Texture duck = _assets.Load(Asset.Image(Duck));
        nint before = unsafe ((nint)duck.Handle);

        Save("duck.png", TestAssets.Broken);

        _assets.Refresh();
        nint after = unsafe ((nint)duck.Handle);

        await after.Should().BeEqualTo(before);
    }

    [Test]
    public async Task RefreshShouldWarnWhenTheNewImageCannotBeRead()
    {
        _ = _assets.Load(Asset.Image(Duck));

        Save("duck.png", TestAssets.Broken);

        _assets.Refresh();
        string messages = Messages();

        await messages.Should().StartWith("assets/duck.png changed, but the game keeps the old one. ");
    }

    [Test]
    public async Task RefreshShouldPutTheImageInPlaceOfItsPlaceholder()
    {
        Texture boss = _assets.Load(Asset.PlaceholderImage("assets/boss.png", 64, 64));

        Save("boss.png", TestAssets.Quadrants);
        _assets.Refresh();

        await boss.Size.Should().BeEqualTo(new SizeI(TestAssets.QuadrantsSize, TestAssets.QuadrantsSize));
    }

    [Test]
    public async Task RefreshShouldDrawASpriteAtTheNewSizeOfItsImage()
    {
        Canvas canvas = new(_renderer);
        Sprite duck = new(_assets.Load(Asset.Image(Duck)));

        duck.Draw(canvas);
        canvas.Clear(Color.Black);

        Save("duck.png", TestAssets.LargeQuadrants);
        _assets.Refresh();

        duck.Draw(canvas);

        Color pixel = _renderer.ReadPixel(7, 0);
        await pixel.Should().BeEqualTo(Color.Lime);
    }

    [Test]
    public async Task RefreshShouldDrawAShapeWithTheNewSizeOfItsImage()
    {
        Texture image = _assets.Load(Asset.Image(Duck));
        image.PixelArt = true;

        Canvas canvas = new(_renderer);
        RectangleShape pond = new(new Size(80f, 80f)) { Texture = image, Region = new RectI(0, 0, 4, 4) };
        pond.Draw(canvas);

        Save("duck.png", TestAssets.LargeQuadrants);
        _assets.Refresh();

        pond.Draw(canvas);

        Color pixel = _renderer.ReadPixel(75, 5);
        await pixel.Should().BeEqualTo(Color.Red);
    }

    [Test]
    [Arguments(Story)]
    [Arguments("./assets/story.txt")]
    public async Task RefreshShouldGiveTheNewTextToTheNextLoad(string path)
    {
        _ = _assets.Load(Asset.Text(path));

        await File.WriteAllTextAsync(Path.Combine(_source, "story.txt"), "Once upon another pond");
        Change("story.txt");

        _assets.Refresh();
        string text = _assets.Load(Asset.Text(path));

        await text.Should().BeEqualTo("Once upon another pond");
    }

    [Test]
    public async Task RefreshShouldNotDisposeWhatTheGameStillHolds()
    {
        Pond pond = _assets.Load(Asset.Custom<Pond, PondLoader>(Story));

        await File.WriteAllTextAsync(Path.Combine(_source, "story.txt"), "Once upon another pond");
        Change("story.txt");

        _assets.Refresh();

        await pond.Disposed.Should().BeZero();
    }

    [Test]
    public async Task UnloadShouldDisposeWhatRefreshReplaced()
    {
        Pond pond = _assets.Load(Asset.Custom<Pond, PondLoader>(Story));

        await File.WriteAllTextAsync(Path.Combine(_source, "story.txt"), "Once upon another pond");
        Change("story.txt");

        _assets.Refresh();

        _assets.Unload();

        await pond.Disposed.Should().BeEqualTo(1);
    }

    [Test]
    public async Task RefreshShouldPrepareAFileThatTheGameLoadsLater()
    {
        Save("duck.png", TestAssets.LargeQuadrants);

        _assets.Refresh();
        Texture duck = _assets.Load(Asset.Image(Duck));

        await duck.Size.Should().BeEqualTo(new SizeI(8, 8));
    }

    [Test]
    public async Task RefreshShouldLogNothingForAFileThatTheGameHasNotLoaded()
    {
        Save("duck.png", TestAssets.LargeQuadrants);

        _assets.Refresh();
        string messages = Messages();

        await messages.Should().BeEmpty();
    }

    [Test]
    public async Task RefreshShouldLeaveOutAFileThatTheGameDoesNotHave()
    {
        Save("duck.png.tmp", TestAssets.Quadrants);

        _assets.Refresh();
        bool copied = File.Exists(Path.Combine(_root, "assets", "duck.png.tmp"));

        await copied.Should().BeFalse();
    }

    [Test]
    public async Task RefreshShouldKeepTheImageWhileTheFileIsLocked()
    {
        Texture duck = _assets.Load(Asset.Image(Duck));
        Save("duck.png", TestAssets.LargeQuadrants);

        using (File.Open(Path.Combine(_root, Duck), FileMode.Open, FileAccess.Read, FileShare.None))
            _assets.Refresh();

        await duck.Size.Should().BeEqualTo(new SizeI(TestAssets.QuadrantsSize, TestAssets.QuadrantsSize));
    }

    [Test]
    public async Task RefreshShouldTryAgainOnceTheFileIsNoLongerLocked()
    {
        Texture duck = _assets.Load(Asset.Image(Duck));
        Save("duck.png", TestAssets.LargeQuadrants);

        using (File.Open(Path.Combine(_root, Duck), FileMode.Open, FileAccess.Read, FileShare.None))
            _assets.Refresh();

        _clock.Advance(SteppedClock.Frequency);
        _assets.Refresh();

        await duck.Size.Should().BeEqualTo(new SizeI(8, 8));
    }

    [Test]
    public async Task RefreshShouldWarnOnceTheFileStaysLocked()
    {
        _ = _assets.Load(Asset.Image(Duck));
        Save("duck.png", TestAssets.LargeQuadrants);

        using (File.Open(Path.Combine(_root, Duck), FileMode.Open, FileAccess.Read, FileShare.None))
            RefreshAgain(5);

        string messages = Messages();
        await messages.Should().StartWith("assets/duck.png changed, but the game keeps the old one. ");
    }

    [Test]
    public async Task RefreshShouldWarnWhenTheFileOfTheGameIsReadOnly()
    {
        string copy = Path.Combine(_root, Duck);
        _ = _assets.Load(Asset.Image(Duck));
        Save("duck.png", TestAssets.LargeQuadrants);
        File.SetAttributes(copy, FileAttributes.ReadOnly);

        _assets.Refresh();
        File.SetAttributes(copy, FileAttributes.Normal);

        string messages = Messages();
        await messages.Should().StartWith("assets/duck.png changed, but the game keeps the old one. ");
    }

    private void Change(string name)
    {
        _queue.Add(_source, Path.Combine(_source, name));
        _clock.Advance(SteppedClock.Frequency);
    }

    private string Messages() => string.Join(Environment.NewLine, _logs.Entries.Select(static log => log.Message));

    private void RefreshAgain(int times)
    {
        for (int i = 0; i < times; i++)
        {
            _assets.Refresh();
            _clock.Advance(SteppedClock.Frequency);
        }
    }

    private void Save(string name, string image)
    {
        File.Copy(TestAssets.FullPathOf(image), Path.Combine(_source, name), true);
        Change(name);
    }
}
