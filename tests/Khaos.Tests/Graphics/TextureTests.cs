// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Tests.Graphics;

[NotInParallel(Sequential.Engine)]
internal sealed class TextureTests : IDisposable
{
    private readonly TestGraphics _graphics = new();

    private readonly Renderer _renderer;
    private readonly Texture _texture;

    public TextureTests()
    {
        _renderer = _graphics.Renderer;
        _texture = Texture.Load(_renderer, TestAssets.Root, TestAssets.Quadrants);
    }

    public void Dispose()
    {
        _texture.Unload();
        _graphics.Dispose();
    }

    [Test]
    public async Task HandleShouldThrowOnceTheTextureIsUnloaded()
    {
        _texture.Unload();

        await Assert.That(() => unsafe (_texture.Handle is not null))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }

    [Test]
    public async Task SizeShouldStayReadableOnceTheTextureIsUnloaded()
    {
        _texture.Unload();

        await _texture.Size.Should().BeEqualTo(new SizeI(TestAssets.QuadrantsSize, TestAssets.QuadrantsSize));
    }

    [Test]
    public async Task UnloadShouldDoNothingTheSecondTime()
    {
        _texture.Unload();

        await Assert.That(_texture.Unload)
                    .ThrowsNothing();
    }

    [Test]
    public async Task PixelArtShouldBeFalseByDefault()
    {
        bool pixelArt = _texture.PixelArt;

        await pixelArt.Should().BeFalse();
    }

    [Test]
    public async Task PixelArtShouldKeepTheValueItIsGiven()
    {
        _texture.PixelArt = true;
        bool pixelArt = _texture.PixelArt;

        await pixelArt.Should().BeTrue();
    }

    [Test]
    public async Task PixelArtShouldChangeTheNativeTexture()
    {
        _texture.PixelArt = true;
        SDL_ScaleMode mode = SDLRender.ReadScaleMode(_texture);

        await mode.Should().BeEqualTo(SDL_ScaleMode.PixelArt);
    }

    [Test]
    public async Task PixelArtShouldGoBackToSmooth()
    {
        _texture.PixelArt = true;

        _texture.PixelArt = false;
        SDL_ScaleMode mode = SDLRender.ReadScaleMode(_texture);

        await mode.Should().BeEqualTo(SDL_ScaleMode.Linear);
    }

    [Test]
    public async Task PixelArtShouldThrowOnceTheTextureIsUnloaded()
    {
        _texture.Unload();

        await Assert.That(() => _texture.PixelArt = true)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }

    [Test]
    public async Task ReloadShouldGiveTheTextureANewNativeTexture()
    {
        nint before = unsafe ((nint)_texture.Handle);

        _texture.Reload(_renderer);
        nint after = unsafe ((nint)_texture.Handle);

        await after.Should().NotBeEqualTo(before);
    }

    [Test]
    public async Task ReloadShouldKeepThePixelArt()
    {
        _texture.PixelArt = true;

        _texture.Reload(_renderer);
        SDL_ScaleMode mode = SDLRender.ReadScaleMode(_texture);

        await mode.Should().BeEqualTo(SDL_ScaleMode.PixelArt);
    }

    [Test]
    public async Task ReloadShouldThrowOnceTheTextureIsUnloaded()
    {
        _texture.Unload();

        await Assert.That(() => _texture.Reload(_renderer))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The texture is gone: the game has exited.");
    }

    [Test]
    public async Task PixelArtShouldThrowFromAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(() => _texture.PixelArt = true))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task ToStringShouldGiveTheFileAndTheSize()
    {
        string text = _texture.ToString();

        await text.Should().BeEqualTo("Texture quadrants.png 4 × 4");
    }

    [Test]
    public async Task ToStringShouldSayTheTextureIsGone()
    {
        _texture.Unload();

        string text = _texture.ToString();

        await text.Should().BeEqualTo("Texture quadrants.png, gone");
    }
}
