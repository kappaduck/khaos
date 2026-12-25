// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Tests.Events;

internal sealed class DisplayAddedTests
{
    [Test]
    public async Task NativeConstructorShouldGiveTheScreenThatWasAdded()
    {
        SDL_DisplayEvent native = new(SDL_EventType.DisplayAdded, 7);

        DisplayAdded added = new(in native);

        await added.Display.Should().BeEqualTo(new Display(7));
    }
}
