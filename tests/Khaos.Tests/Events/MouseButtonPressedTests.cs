// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Tests.Events;

internal sealed class MouseButtonPressedTests
{
    private readonly Event _event = new(new MouseButtonPressed(MouseButton.Left, new Point(30f, 40f), 1));

    [Test]
    public async Task DeconstructShouldReadTheButton()
    {
        bool matches = _event is MouseButtonPressed(MouseButton.Left);

        await matches.Should().BeTrue();
    }

    [Test]
    public async Task DeconstructShouldTellTheButtonsApart()
    {
        bool matches = _event is MouseButtonPressed(MouseButton.Right);

        await matches.Should().BeFalse();
    }

    [Test]
    public async Task DeconstructShouldReadThePlace()
    {
        Point place = _event is MouseButtonPressed(MouseButton.Left, var position) ? position : default;

        await place.Should().BeEqualTo(new Point(30f, 40f));
    }
}
