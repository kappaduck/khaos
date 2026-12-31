// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Tests.Graphics;

[NotInParallel(Sequential.Engine)]
internal sealed class TextureLoadTests : IDisposable
{
    private readonly TestGraphics _graphics = new();

    private readonly Renderer _renderer;

    public TextureLoadTests()
    {
        _renderer = _graphics.Renderer;
    }

    public void Dispose() => _graphics.Dispose();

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

        await Assert.That(() => texture.Reload(_renderer))
                    .ThrowsExactly<AssetLoadException>();

        await unsafe ((nint)texture.Handle).Should().BeEqualTo(before);
    }
}
