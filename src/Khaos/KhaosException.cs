// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos;

/// <summary>
/// The base of the exceptions of Khaos, such as <see cref="PlatformException"/>. Catch it to catch all of them.
/// </summary>
public closed class KhaosException : Exception
{
    /// <summary>
    /// Creates an exception with a default message.
    /// </summary>
    protected KhaosException()
    {
    }

    /// <summary>
    /// Creates an exception with this message.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    protected KhaosException(string? message) : base(message)
    {
    }

    /// <summary>
    /// Creates an exception with this message, caused by another one.
    /// </summary>
    /// <param name="message">What went wrong.</param>
    /// <param name="innerException">The exception that caused this one, or <see langword="null"/>.</param>
    protected KhaosException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}
