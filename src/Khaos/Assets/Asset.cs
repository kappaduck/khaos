// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Names a file of the game by its path, to load it with <see cref="AssetLibrary.Load{T}"/>.
/// </summary>
public static class Asset
{
    /// <summary>
    /// Names a file that a loader of your game reads.
    /// </summary>
    /// <typeparam name="T">What the file gives.</typeparam>
    /// <typeparam name="TLoader">The loader that reads it.</typeparam>
    /// <param name="path">The path of the file from the folder of the game, such as <c>assets/levels/harbor.pond</c>.</param>
    /// <returns>The name of the file.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or only spaces.</exception>
    public static Asset<T> Custom<T, TLoader>(string path) where T : class where TLoader : class, IAssetLoader<T>, new()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return new Asset<T>(path, SharedAssetLoader<TLoader>.Instance);
    }

    /// <summary>
    /// Names an image. Nothing is read until your game loads it.
    /// </summary>
    /// <param name="path">
    /// The path of the image from the folder of the game, such as <c>assets/sprites/duck.png</c>. Write it with the
    /// same upper and lower case as the file.
    /// </param>
    /// <returns>The name of the image.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or only spaces.</exception>
    public static Asset<Texture> Image(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return new Asset<Texture>(path);
    }

    /// <summary>
    /// Names an image that is not drawn yet. While its file is missing, loading it gives a magenta checker.
    /// </summary>
    /// <param name="path">The path the image will have, from the folder of the game.</param>
    /// <param name="width">The width of the checker, in pixels.</param>
    /// <param name="height">The height of the checker, in pixels.</param>
    /// <returns>The name of the image.</returns>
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
    /// Names a text file, such as a level or a story. Loading it gives its whole text.
    /// </summary>
    /// <param name="path">The path of the file from the folder of the game, such as <c>assets/levels/harbor.txt</c>.</param>
    /// <returns>The name of the file.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="path"/> is empty or only spaces.</exception>
    public static Asset<string> Text(string path) => Custom<string, TextAssetLoader>(path);
}
