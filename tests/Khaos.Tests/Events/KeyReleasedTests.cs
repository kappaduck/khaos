// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Events;

internal sealed class KeyReleasedTests
{
    private readonly Event _event = new(new KeyReleased(Scancode.Space));

    [Test]
    public async Task DeconstructShouldReadTheKey()
    {
        bool matches = _event is KeyReleased(Scancode.Space);

        await matches.Should().BeTrue();
    }

    [Test]
    public async Task DeconstructShouldTellTheKeysApart()
    {
        bool matches = _event is KeyReleased(Scancode.Escape);

        await matches.Should().BeFalse();
    }
}
