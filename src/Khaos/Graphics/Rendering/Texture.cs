// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Graphics.Rendering;

/// <summary>
/// An image held by the graphics card, ready to be drawn.
/// </summary>
public sealed class Texture
{
    private readonly string _file;
    private readonly string _key;

    private SDL_Texture* _handle;

    /// <safety>
    /// <paramref name="handle"/> must be a texture SDL created that is not destroyed yet.
    /// The texture becomes its only owner and destroys it in Unload or Reload: nothing else destroys it.
    /// </safety>
    private unsafe Texture(SDL_Texture* handle, string file, string key, SizeI size, bool pixelArt)
    {
        _handle = handle;
        _file = file;
        _key = key;
        Size = size;
        PixelArt = pixelArt;
    }

    /// <summary>
    /// Gets or sets a value indicating whether the image is drawn as pixel art, with sharp pixels at any size.
    /// <see cref="GraphicsOptions.PixelArt"/> by default.
    /// </summary>
    /// <exception cref="InvalidOperationException">The game has exited and the texture is gone.</exception>
    /// <exception cref="PlatformException">The graphics driver refused the change.</exception>
    public bool PixelArt
    {
        get;
        set
        {
            SDL_ScaleMode mode = Renderer.ScaleModeOf(value);
            SDL3.ThrowIfFailed(unsafe (SDL3.SetTextureScaleMode(Handle, mode)));

            field = value;
        }
    }

    /// <summary>
    /// Gets the size of the image, in pixels. Drawn at its real size, one pixel covers one logical unit.
    /// </summary>
    public SizeI Size { get; }

    internal SDL_Texture* Handle
    {
        get
        {
            GameThread.ThrowIfElsewhere();
            return _handle is null ? throw new InvalidOperationException("The texture is gone: the game has exited.") : _handle;
        }
    }

    /// <summary>
    /// Describes the texture for the debugger and the logs, such as <c>Texture ship.png 64 × 64</c>.
    /// </summary>
    /// <returns>The name of its file and its size, or whether it is gone.</returns>
    public override string ToString()
    {
        string file = Path.GetFileName(_file);
        return _handle is null ? $"Texture {file}, gone" : $"Texture {file} {Size.Width} × {Size.Height}";
    }

    internal static Texture Load(Renderer renderer, string root, string key)
    {
        string file = Path.Combine(root, key);
        bool pixelArt = renderer.PixelArt;

        SDL_Texture* handle = Prepare(renderer, file, key, pixelArt, out SizeI size);

        return unsafe (new Texture(handle, file, key, size, pixelArt));
    }

    internal void Reload(Renderer renderer)
    {
        SDL_Texture* previous = Handle;
        _handle = Prepare(renderer, _file, _key, PixelArt, out _);

        unsafe
        {
            SDL3.DestroyTexture(previous);
        }
    }

    internal void Unload()
    {
        if (_handle is null)
            return;

        unsafe
        {
            SDL3.DestroyTexture(_handle);
        }

        _handle = null;
    }

    private static SDL_Texture* Prepare(Renderer renderer, string file, string key, bool pixelArt, out SizeI size)
    {
        SDL_Renderer* target = renderer.Handle;
        SDL_ScaleMode mode = Renderer.ScaleModeOf(pixelArt);
        SDL_Surface* surface = SDL3_image.Load(file);

        if (SDL3.Failed(surface is not null, out string? reason))
            throw new AssetLoadException(key, $"The image '{key}' could not be read: {reason}", null);

        unsafe
        {
            SDL_Texture* handle = SDL3.CreateTextureFromSurface(target, surface);
            bool refused = SDL3.Failed(handle is not null, out reason);

            SDL3.DestroySurface(surface);

            if (refused)
                throw new PlatformException($"The image '{key}' was read, but the graphics card could not hold it: {reason}");

            float width = 0f;
            float height = 0f;

            bool prepared = SDL3.SetTextureBlendMode(handle, SDL_BlendMode.Blend)
                && SDL3.SetTextureScaleMode(handle, mode)
                && SDL3.GetTextureSize(handle, out width, out height);

            if (SDL3.Failed(prepared, out reason))
            {
                SDL3.DestroyTexture(handle);
                throw new PlatformException($"The image '{key}' was loaded, but its texture could not be prepared: {reason}");
            }

            size = new SizeI((int)width, (int)height);
            return handle;
        }
    }
}
