// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// The name of a file of the game, and what the file gives once <see cref="AssetLibrary.Load{T}"/> loads it.
/// </summary>
/// <typeparam name="T">What the file gives, such as a <see cref="Texture"/> for an image.</typeparam>
public readonly struct Asset<T> : IEqualityOperators<Asset<T>, Asset<T>, bool>, IEquatable<Asset<T>> where T : class
{
    internal Asset(string path, SizeI placeholder = default)
    {
        Path = path;
        Placeholder = placeholder;
    }

    internal Asset(string path, IAssetLoader<T> loader)
    {
        Path = path;
        Loader = loader;
    }

    /// <summary>
    /// Gets the path of the file from the folder of the game, such as <c>assets/sprites/duck.png</c>. Empty for an asset
    /// that names no file.
    /// </summary>
    public string Path => field ?? string.Empty;

    internal IAssetLoader<T>? Loader { get; }

    internal SizeI Placeholder { get; }

    /// <inheritdoc/>
    public static bool operator ==(Asset<T> left, Asset<T> right) => left.Equals(right);

    /// <inheritdoc/>
    public static bool operator !=(Asset<T> left, Asset<T> right) => !left.Equals(right);

    /// <inheritdoc/>
    public bool Equals(Asset<T> other)
        => string.Equals(Path, other.Path, StringComparison.Ordinal) && ReferenceEquals(Loader, other.Loader);

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Asset<T> asset && Equals(asset);

    /// <inheritdoc/>
    public override int GetHashCode() => Path.GetHashCode(StringComparison.Ordinal);

    /// <summary>
    /// Returns the path of the file.
    /// </summary>
    /// <returns>The path of the file, as <see cref="Path"/>.</returns>
    public override string ToString() => Path;
}
