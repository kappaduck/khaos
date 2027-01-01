// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos;

/// <summary>
/// The operating system or the graphics card refused something that the game needs.
/// </summary>
/// <remarks>
/// Its message says what failed, and why.
/// </remarks>
public sealed class PlatformException : KhaosException
{
    /// <summary>
    /// Creates an exception with a default message.
    /// </summary>
    public PlatformException()
    {
    }

    /// <summary>
    /// Creates an exception with this message.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    public PlatformException(string? message) : base(message)
    {
    }

    /// <summary>
    /// Creates an exception with this message, caused by another one.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    /// <param name="innerException">The exception that caused this one, or <see langword="null"/>.</param>
    public PlatformException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}
