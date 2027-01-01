// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Names a file by its path, to load it with <see cref="AssetLibrary.Load{T}"/>.
/// </summary>
/// <remarks>
/// It is for a file that the game finds while it runs. Otherwise, use its name, such as <c>Assets.Sprites.Duck</c>, so
/// that a missing file is an error of the build.
/// </remarks>
public static class Asset
{
    /// <summary>
    /// Names a file that a loader of your game reads.
    /// </summary>
    /// <typeparam name="T">What the file gives.</typeparam>
    /// <typeparam name="TLoader">The loader that reads the file.</typeparam>
    /// <param name="path">
    /// The path from the folder of the game, such as <c>assets/levels/harbor.pond</c>. Upper and lower case count.
    /// </param>
    /// <returns>What to give to <see cref="AssetLibrary.Load{T}"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or only spaces.</exception>
    public static Asset<T> Custom<T, TLoader>(string path) where T : class where TLoader : class, IAssetLoader<T>, new()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return new Asset<T>(path, SharedAssetLoader<TLoader>.Instance);
    }

    /// <summary>
    /// Names an image.
    /// </summary>
    /// <param name="path">
    /// The path from the folder of the game, such as <c>assets/sprites/duck.png</c>. Upper and lower case count.
    /// </param>
    /// <returns>What to give to <see cref="AssetLibrary.Load{T}"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or only spaces.</exception>
    public static Asset<Texture> Image(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return new Asset<Texture>(path);
    }

    /// <summary>
    /// Names an image that is not drawn yet. The game shows a magenta checker until the file is there.
    /// </summary>
    /// <param name="path">The path that the image will have, from the folder of the game.</param>
    /// <param name="width">The width of the checker, in pixels.</param>
    /// <param name="height">The height of the checker, in pixels.</param>
    /// <returns>What to give to <see cref="AssetLibrary.Load{T}"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or only spaces.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width"/> or <paramref name="height"/> is less than 1.</exception>
    public static Asset<Texture> PlaceholderImage(string path, int width, int height)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        return new Asset<Texture>(path, new SizeI(width, height));
    }

    /// <summary>
    /// Names a text file, such as a level or a story. Loading it gives the whole text.
    /// </summary>
    /// <param name="path">
    /// The path from the folder of the game, such as <c>assets/levels/harbor.txt</c>. Upper and lower case count.
    /// </param>
    /// <returns>What to give to <see cref="AssetLibrary.Load{T}"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or only spaces.</exception>
    public static Asset<string> Text(string path) => Custom<string, TextAssetLoader>(path);
}
