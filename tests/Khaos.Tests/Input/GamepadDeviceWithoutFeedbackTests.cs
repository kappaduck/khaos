// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

[NotInParallel(Sequential.Engine)]
internal sealed class GamepadDeviceWithoutFeedbackTests : IDisposable
{
    private static readonly TimeSpan _oneSecond = TimeSpan.FromSeconds(1);

    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly GamepadSeats _gamepads = new();

    private readonly RunningLoop _loop;
    private readonly VirtualGamepad _plugged;

    public GamepadDeviceWithoutFeedbackTests()
    {
        _loop = TestEngine.Start(_game, _gamepads);
        _plugged = VirtualGamepad.AttachTo(_loop, GamepadModel.Plain);
    }

    public void Dispose()
    {
        _plugged.Dispose();
        _loop.Dispose();
        GameMetadata.Clear();
    }

    [Test]
    public async Task CanRumbleShouldBeFalseForAGamepadWithoutMotors()
    {
        await _gamepads[0].CanRumble.Should().BeFalse();
    }

    [Test]
    public async Task CanRumbleTriggersShouldBeFalseForAGamepadWithoutMotors()
    {
        await _gamepads[0].CanRumbleTriggers.Should().BeFalse();
    }

    [Test]
    public async Task RumbleShouldDoNothingOnAGamepadWithoutMotors()
    {
        await Assert.That(() => _gamepads[0].Rumble(1f, 1f, _oneSecond))
                    .ThrowsNothing();
    }

    [Test]
    public async Task RumbleTriggersShouldDoNothingOnAGamepadWithoutMotors()
    {
        await Assert.That(() => _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond))
                    .ThrowsNothing();
    }

    [Test]
    public async Task HasLightShouldBeFalseForAGamepadWithoutALight()
    {
        await _gamepads[0].HasLight.Should().BeFalse();
    }

    [Test]
    public async Task SetLightShouldDoNothingOnAGamepadWithoutALight()
    {
        await Assert.That(() => _gamepads[0].SetLight(Color.Gold))
                    .ThrowsNothing();
    }
}
