// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// A file of the game is missing, or cannot be read.
/// </summary>
public sealed class AssetLoadException : KhaosException
{
    /// <summary>
    /// Creates an exception with a default message.
    /// </summary>
    public AssetLoadException()
    {
    }

    /// <summary>
    /// Creates an exception with this message.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    public AssetLoadException(string? message) : base(message)
    {
    }

    /// <summary>
    /// Creates an exception with this message, caused by another one.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    /// <param name="innerException">The exception that caused this one, or <see langword="null"/>.</param>
    public AssetLoadException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    /// <summary>
    /// Creates an exception about this file, caused by another one.
    /// </summary>
    /// <param name="path">The path of the file, from the folder of the game.</param>
    /// <param name="message">What went wrong.</param>
    /// <param name="innerException">The exception that caused this one, or <see langword="null"/>.</param>
    public AssetLoadException(string path, string? message, Exception? innerException) : base(message, innerException) => Path = path;

    /// <summary>
    /// The path of the file from the folder of the game, such as <c>assets/sprites/duck.png</c>, or
    /// <see langword="null"/> when it is not known.
    /// </summary>
    public string? Path { get; }
}
