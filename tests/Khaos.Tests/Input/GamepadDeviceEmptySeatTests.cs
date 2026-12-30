// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

[NotInParallel(Sequential.Engine)]
internal sealed class GamepadDeviceEmptySeatTests : IDisposable
{
    private static readonly TimeSpan _oneSecond = TimeSpan.FromSeconds(1);

    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly GamepadSeats _gamepads = new();

    private readonly RunningLoop _loop;

    public GamepadDeviceEmptySeatTests()
    {
        _loop = TestEngine.Start(_game, _gamepads);
    }

    public void Dispose()
    {
        _loop.Dispose();
        GameMetadata.Clear();
    }

    [Test]
    public async Task NameShouldBeEmptyOnAnEmptySeat()
    {
        string name = _gamepads[0].Name;

        await name.Should().BeEmpty();
    }

    [Test]
    public async Task GetLabelShouldBeUnknownOnAnEmptySeat()
    {
        GamepadButtonLabel label = _gamepads[0].GetLabel(GamepadButton.South);

        await label.Should().BeEqualTo(GamepadButtonLabel.Unknown);
    }

    [Test]
    public async Task CanRumbleShouldBeFalseOnAnEmptySeat()
    {
        bool canRumble = _gamepads[0].CanRumble;

        await canRumble.Should().BeFalse();
    }

    [Test]
    public async Task CanRumbleTriggersShouldBeFalseOnAnEmptySeat()
    {
        bool canRumble = _gamepads[0].CanRumbleTriggers;

        await canRumble.Should().BeFalse();
    }

    [Test]
    public async Task RumbleShouldDoNothingOnAnEmptySeat()
    {
        await Assert.That(() => _gamepads[0].Rumble(1f, 1f, _oneSecond))
                    .ThrowsNothing();
    }

    [Test]
    public async Task RumbleShouldRefuseADurationBelowZero()
    {
        TimeSpan belowZero = TimeSpan.FromSeconds(-1);

        await Assert.That(() => _gamepads[0].Rumble(1f, 1f, belowZero))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task RumbleTriggersShouldDoNothingOnAnEmptySeat()
    {
        await Assert.That(() => _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond))
                    .ThrowsNothing();
    }

    [Test]
    public async Task RumbleTriggersShouldRefuseADurationBelowZero()
    {
        TimeSpan belowZero = TimeSpan.FromSeconds(-1);

        await Assert.That(() => _gamepads[0].RumbleTriggers(1f, 1f, belowZero))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task RumbleStrengthShouldStayWithTheSeat()
    {
        _gamepads[0].RumbleStrength = 0.5f;
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        await _gamepads[0].RumbleStrength.Should().BeEqualTo(0.5f);
    }

    [Test]
    public async Task StopRumbleShouldDoNothingOnAnEmptySeat()
    {
        await Assert.That(_gamepads[0].StopRumble)
                    .ThrowsNothing();
    }

    [Test]
    public async Task RumbleShouldThrowFromAnotherThreadOnAnEmptySeatToo()
    {
        await Assert.That(() => OtherThread.Call(() => _gamepads[0].Rumble(1f, 1f, _oneSecond)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task SetLightShouldGiveItsColorToAGamepadThatTakesTheSeatLater()
    {
        _gamepads[0].SetLight(Color.Gold);

        using VirtualGamepad plugged = VirtualGamepad.AttachTo(_loop);

        await plugged.Light.Should().BeEqualTo(Color.Gold);
    }

    [Test]
    public async Task ToStringShouldSayTheSeatIsEmpty()
    {
        string text = _gamepads[2].ToString();

        await text.Should().BeEqualTo("Gamepad #2, empty");
    }
}
