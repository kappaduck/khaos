// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Events;

internal sealed class GamepadButtonReleasedTests
{
    private readonly Event _event = new(new GamepadButtonReleased(2, GamepadButton.Start));

    [Test]
    public async Task DeconstructShouldReadTheButtonOfAnySeat()
    {
        bool matches = _event is GamepadButtonReleased(GamepadButton.Start);

        await matches.Should().BeTrue();
    }

    [Test]
    public async Task DeconstructShouldTellTheButtonsApart()
    {
        bool matches = _event is GamepadButtonReleased(GamepadButton.South);

        await matches.Should().BeFalse();
    }
}
