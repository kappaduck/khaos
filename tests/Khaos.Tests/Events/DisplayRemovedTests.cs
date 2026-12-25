// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Tests.Events;

internal sealed class DisplayRemovedTests
{
    [Test]
    public async Task NativeConstructorShouldGiveTheScreenThatWasRemoved()
    {
        SDL_DisplayEvent native = new(SDL_EventType.DisplayRemoved, 7);

        DisplayRemoved removed = new(in native);

        await removed.Display.Should().BeEqualTo(new Display(7));
    }
}
