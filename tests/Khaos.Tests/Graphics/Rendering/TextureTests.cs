// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

[NotInParallel(Sequential.Engine)]
internal sealed class TextureTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    private readonly Renderer _renderer;

    public TextureTests()
    {
        _window.Open(null, _options);
        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
    }

    public void Dispose()
    {
        _renderer.Dispose();
        _window.Close();

        _session.Dispose();
    }

    [Test]
    public async Task LoadShouldReadTheSizeOfTheImageInPixels()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        SizeI size = texture.Size;
        texture.Unload();

        await size.Should().BeEqualTo(new SizeI(TestAssets.QuadrantsSize, TestAssets.QuadrantsSize));
    }

    [Test]
    public async Task LoadShouldThrowWhenTheFileIsNotAnImage()
    {
        await Assert.That(() => Texture.Load(_renderer, TestAssets.Root, TestAssets.Broken))
                    .ThrowsExactly<AssetLoadException>();
    }

    [Test]
    public async Task LoadShouldNameTheKeyOfAFileThatIsNotAnImage()
    {
        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => Texture.Load(_renderer, TestAssets.Root, TestAssets.Broken));

        await exception.Path.Should().BeEqualTo(TestAssets.Broken);
    }

    [Test]
    public async Task LoadShouldGiveTheReasonWhenTheFileIsNotAnImage()
    {
        const string withoutReason = $"The image '{TestAssets.Broken}' could not be read: ";

        AssetLoadException exception = Assert.ThrowsExactly<AssetLoadException>(() => Texture.Load(_renderer, TestAssets.Root, TestAssets.Broken));

        await exception.Message.Should().StartWith(withoutReason);
        await exception.Message[withoutReason.Length..].Should().NotBeEmpty();
    }

    [Test]
    public async Task LoadShouldMixAnImageWithoutTransparencyWithWhatIsBehind()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Opaque);

        SDL_BlendMode mode = SDLRender.ReadBlendMode(texture);
        texture.Unload();

        await mode.Should().BeEqualTo(SDL_BlendMode.Blend);
    }

    [Test]
    public async Task HandleShouldThrowOnceTheTextureIsUnloaded()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        texture.Unload();

        await Assert.That(() => unsafe (texture.Handle is not null))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }

    [Test]
    public async Task SizeShouldStayReadableOnceTheTextureIsUnloaded()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        texture.Unload();

        await texture.Size.Should().BeEqualTo(new SizeI(TestAssets.QuadrantsSize, TestAssets.QuadrantsSize));
    }

    [Test]
    public async Task UnloadShouldDoNothingTheSecondTime()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);
        texture.Unload();

        await Assert.That(texture.Unload).ThrowsNothing();
    }

    [Test]
    public async Task PixelArtShouldBeFalseByDefault()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        bool pixelArt = texture.PixelArt;
        texture.Unload();

        await pixelArt.Should().BeFalse();
    }

    [Test]
    public async Task PixelArtShouldBeTheOneOfTheRendererWhenTheImageIsLoaded()
    {
        _renderer.UsePixelArt(true);
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        bool pixelArt = texture.PixelArt;
        texture.Unload();

        await pixelArt.Should().BeTrue();
    }

    [Test]
    public async Task LoadShouldGiveThePixelArtOfTheRendererToTheNativeTexture()
    {
        _renderer.UsePixelArt(true);
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        SDL_ScaleMode mode = SDLRender.ReadScaleMode(texture);
        texture.Unload();

        await mode.Should().BeEqualTo(SDL_ScaleMode.PixelArt);
    }

    [Test]
    public async Task PixelArtShouldKeepTheValueItIsGiven()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        texture.PixelArt = true;
        bool pixelArt = texture.PixelArt;
        texture.Unload();

        await pixelArt.Should().BeTrue();
    }

    [Test]
    public async Task PixelArtShouldChangeTheNativeTexture()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        texture.PixelArt = true;
        SDL_ScaleMode mode = SDLRender.ReadScaleMode(texture);
        texture.Unload();

        await mode.Should().BeEqualTo(SDL_ScaleMode.PixelArt);
    }

    [Test]
    public async Task PixelArtShouldGoBackToSmooth()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);
        texture.PixelArt = true;

        texture.PixelArt = false;
        SDL_ScaleMode mode = SDLRender.ReadScaleMode(texture);
        texture.Unload();

        await mode.Should().BeEqualTo(SDL_ScaleMode.Linear);
    }

    [Test]
    public async Task PixelArtShouldThrowOnceTheTextureIsUnloaded()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        texture.Unload();

        await Assert.That(() => texture.PixelArt = true)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }

    [Test]
    public async Task ReloadShouldGiveTheTextureANewNativeTexture()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);
        nint before = unsafe ((nint)texture.Handle);

        texture.Reload(_renderer);
        nint after = unsafe ((nint)texture.Handle);
        texture.Unload();

        await after.Should().NotBeEqualTo(before);
    }

    [Test]
    public async Task ReloadShouldKeepThePixelArt()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);
        texture.PixelArt = true;

        texture.Reload(_renderer);
        SDL_ScaleMode mode = SDLRender.ReadScaleMode(texture);
        texture.Unload();

        await mode.Should().BeEqualTo(SDL_ScaleMode.PixelArt);
    }

    [Test]
    public async Task ReloadShouldMixTheNewTextureWithWhatIsBehind()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Opaque);

        texture.Reload(_renderer);
        SDL_BlendMode mode = SDLRender.ReadBlendMode(texture);
        texture.Unload();

        await mode.Should().BeEqualTo(SDL_BlendMode.Blend);
    }

    [Test]
    public async Task ReloadShouldKeepTheImageWhenItsFileIsGone()
    {
        DirectoryInfo folder = Directory.CreateTempSubdirectory("khaos-texture-");
        string file = Path.Combine(folder.FullName, "duck.png");
        File.Copy(TestAssets.FullPathOf(TestAssets.Quadrants), file);

        Texture texture = Texture.Load(_renderer, folder.FullName, "duck.png");
        nint before = unsafe ((nint)texture.Handle);
        folder.Delete(recursive: true);

        await Assert.That(() => texture.Reload(_renderer)).ThrowsExactly<AssetLoadException>();
        await unsafe ((nint)texture.Handle).Should().BeEqualTo(before);
    }

    [Test]
    public async Task ReloadShouldThrowOnceTheTextureIsUnloaded()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        texture.Unload();

        await Assert.That(() => texture.Reload(_renderer))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }

    [Test]
    public async Task PixelArtShouldThrowFromAnotherThread()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        await Assert.That(() => OtherThread.Call(() => texture.PixelArt = true))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task ToStringShouldGiveTheFileAndTheSize()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);

        string text = texture.ToString();

        await text.Should().BeEqualTo("Texture quadrants.png 4 × 4");
    }

    [Test]
    public async Task ToStringShouldSayTheTextureIsGone()
    {
        Texture texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);
        texture.Unload();

        string text = texture.ToString();

        await text.Should().BeEqualTo("Texture quadrants.png, gone");
    }
}
