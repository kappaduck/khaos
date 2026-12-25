// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Tests.Events;

internal sealed class WindowDisplayChangedTests
{
    [Test]
    public async Task NativeConstructorShouldGiveTheScreenTheWindowMovedTo()
    {
        SDL_WindowEvent native = new(SDL_EventType.WindowDisplayChanged, 7, 0);

        WindowDisplayChanged changed = new(in native);

        await changed.Display.Should().BeEqualTo(new Display(7));
    }
}
