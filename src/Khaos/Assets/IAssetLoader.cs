// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Reads a kind of file that Khaos does not know, such as the levels of your game.
/// </summary>
/// <remarks>
/// Write it on a class marked <see cref="AssetLoaderAttribute"/>. Khaos uses the same loader for all of the files, so
/// keep nothing from one to the next.
/// </remarks>
/// <typeparam name="T">What a file gives.</typeparam>
public interface IAssetLoader<T> where T : class
{
    /// <summary>
    /// Reads a file.
    /// </summary>
    /// <remarks>
    /// When it throws, the game receives an <see cref="AssetLoadException"/> with the path of the file.
    /// </remarks>
    /// <param name="file">What is in the file. Khaos closes it for you.</param>
    /// <returns>What the file gives.</returns>
    T Load(Stream file);
}
