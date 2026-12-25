// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Interop.SDL.Primitives;

namespace KappaDuck.Khaos.Tests.Events;

internal sealed class WindowPixelDensityChangedTests
{
    [Test]
    public async Task NativeConstructorShouldTakeThePixelDensityOfTheContext()
    {
        SDL_WindowEvent native = new(SDL_EventType.WindowDisplayScaleChanged, 0, 0);
        EventContext context = new(1f, 1.5f);

        WindowPixelDensityChanged changed = new(in native, in context);

        await changed.PixelDensity.Should().BeEqualTo(1.5f);
    }
}
