// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// The exception that is thrown when the file of an asset is missing or is not a file Khaos can read.
/// </summary>
public sealed class AssetLoadException : KhaosException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AssetLoadException"/> class.
    /// </summary>
    public AssetLoadException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AssetLoadException"/> class with a message that describes the
    /// error.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public AssetLoadException(string? message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AssetLoadException"/> class with a message that describes the
    /// error and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one, or <see langword="null"/>.</param>
    public AssetLoadException(string? message, Exception? innerException) : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AssetLoadException"/> class with the path of the asset, a message
    /// that describes the error and the exception that caused it.
    /// </summary>
    /// <param name="path">The path of the asset from the folder of the game.</param>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one, or <see langword="null"/>.</param>
    public AssetLoadException(string path, string? message, Exception? innerException) : base(message, innerException) => Path = path;

    /// <summary>
    /// Gets the path of the asset from the folder of the game with <c>/</c> between folders, such as
    /// <c>assets/sprites/duck.png</c>, or <see langword="null"/> when it is not known.
    /// </summary>
    public string? Path { get; }
}
