// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Reads the files of a kind that your game knows, such as its levels. Mark the class with
/// <see cref="AssetLoaderAttribute"/> to say which files.
/// </summary>
/// <remarks>
/// Khaos makes one loader and uses it for every file, so it keeps nothing from one file to the next.
/// </remarks>
/// <typeparam name="T">What a file gives.</typeparam>
public interface IAssetLoader<T> where T : class
{
    /// <summary>
    /// Reads a file. An exception stops the load, and the game receives it inside an <see cref="AssetLoadException"/>.
    /// </summary>
    /// <param name="file">The content of the file. Khaos closes it.</param>
    /// <returns>What the file gives.</returns>
    T Load(Stream file);
}
