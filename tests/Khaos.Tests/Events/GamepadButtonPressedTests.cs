// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Events;

internal sealed class GamepadButtonPressedTests
{
    private readonly Event _event = new(new GamepadButtonPressed(2, GamepadButton.Start));

    [Test]
    public async Task DeconstructShouldReadTheButtonOfAnySeat()
    {
        bool matches = _event is GamepadButtonPressed(GamepadButton.Start);

        await matches.Should().BeTrue();
    }

    [Test]
    public async Task DeconstructShouldTellTheButtonsApart()
    {
        bool matches = _event is GamepadButtonPressed(GamepadButton.South);

        await matches.Should().BeFalse();
    }
}
