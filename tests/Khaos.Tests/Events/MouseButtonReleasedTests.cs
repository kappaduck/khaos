// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Tests.Events;

internal sealed class MouseButtonReleasedTests
{
    private readonly Event _event = new(new MouseButtonReleased(MouseButton.Left, new Point(30f, 40f)));

    [Test]
    public async Task DeconstructShouldReadTheButton()
    {
        bool matches = _event is MouseButtonReleased(MouseButton.Left);

        await matches.Should().BeTrue();
    }

    [Test]
    public async Task DeconstructShouldTellTheButtonsApart()
    {
        bool matches = _event is MouseButtonReleased(MouseButton.Right);

        await matches.Should().BeFalse();
    }
}
