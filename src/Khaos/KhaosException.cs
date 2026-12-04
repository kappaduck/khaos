// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos;

/// <summary>
/// The base of the exceptions Khaos defines, such as <see cref="PlatformException"/>.
/// </summary>
public closed class KhaosException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="KhaosException"/> class.
    /// </summary>
    protected KhaosException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KhaosException"/> class with a message that describes the error.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    protected KhaosException(string? message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="KhaosException"/> class with a message that describes the error
    /// and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one, or <see langword="null"/>.</param>
    protected KhaosException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}
