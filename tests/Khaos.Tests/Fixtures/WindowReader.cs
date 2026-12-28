// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class WindowReader(Window window) : IDisposable
{
    internal string? TitleAtDispose { get; private set; }

    public void Dispose() => TitleAtDispose = window.Title;
}
