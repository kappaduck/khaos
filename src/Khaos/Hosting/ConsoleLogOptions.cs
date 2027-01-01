// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting;

/// <summary>
/// How the logs look, in the terminal and in the console of the browser.
/// </summary>
public sealed class ConsoleLogOptions
{
    internal const string Section = "logging:console";

    /// <summary>
    /// When the level of a log is in color. <see cref="ConsoleColorMode.Auto"/> by default.
    /// </summary>
    public ConsoleColorMode ColorMode { get; set; }

    /// <summary>
    /// How many logs can wait for the terminal to write them. 2500 by default.
    /// </summary>
    public int MaxQueueLength { get; set; } = 2500;

    /// <summary>
    /// What happens to a log when too many are already waiting. <see cref="ConsoleQueueFullMode.Wait"/> by default.
    /// </summary>
    public ConsoleQueueFullMode QueueFullMode { get; set; }

    /// <summary>
    /// How the time looks at the start of a log. <c>HH:mm:ss.fff</c> by default, and an empty text hides it.
    /// </summary>
    /// <remarks>
    /// It is a <see href="https://learn.microsoft.com/dotnet/standard/base-types/custom-date-and-time-format-strings">date and time format</see> of .NET.
    /// </remarks>
    public string TimestampFormat { get; set; } = "HH:mm:ss.fff";

    /// <summary>
    /// Whether the time is in UTC, and not in the time zone of the computer. <see langword="false"/> by default.
    /// </summary>
    public bool UseUtcTimestamp { get; set; }
}
