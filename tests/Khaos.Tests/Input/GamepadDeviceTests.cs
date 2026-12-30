// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

[NotInParallel(Sequential.Engine)]
internal sealed class GamepadDeviceTests : IDisposable
{
    private static readonly TimeSpan _oneSecond = TimeSpan.FromSeconds(1);

    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly GamepadSeats _gamepads = new();

    private readonly RunningLoop _loop;
    private readonly VirtualGamepad _plugged;

    public GamepadDeviceTests()
    {
        _loop = TestEngine.Start(_game, _gamepads);
        _plugged = VirtualGamepad.AttachTo(_loop);
    }

    public void Dispose()
    {
        _plugged.Dispose();
        _loop.Dispose();
        GameMetadata.Clear();
    }

    [Test]
    public async Task NameShouldBeTheNameOfTheGamepad()
    {
        await _gamepads[0].Name.Should().BeEqualTo(GamepadModel.Default.Name);
    }

    [Test]
    public async Task NameShouldStillBeThereWhileTheGameHearsTheGamepadLeft()
    {
        string name = string.Empty;
        _game.OnEvent(static received => received is GamepadDisconnected).Callback(() => name = _gamepads[0].Name);

        _plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await name.Should().BeEqualTo(GamepadModel.Default.Name);
    }

    [Test]
    public async Task NameShouldBeEmptyOnceTheGamepadLeft()
    {
        _plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].Name.Should().BeEmpty();
    }

    [Test]
    [Arguments(GamepadButton.South, GamepadButtonLabel.A)]
    [Arguments(GamepadButton.East, GamepadButtonLabel.B)]
    [Arguments(GamepadButton.West, GamepadButtonLabel.X)]
    [Arguments(GamepadButton.North, GamepadButtonLabel.Y)]
    public async Task GetLabelShouldBeWhatIsPrintedOnTheGamepad(GamepadButton button, GamepadButtonLabel printed)
    {
        GamepadButtonLabel label = _gamepads[0].GetLabel(button);

        await label.Should().BeEqualTo(printed);
    }

    [Test]
    [Arguments(GamepadButton.South, GamepadButtonLabel.Cross)]
    [Arguments(GamepadButton.East, GamepadButtonLabel.Circle)]
    [Arguments(GamepadButton.West, GamepadButtonLabel.Square)]
    [Arguments(GamepadButton.North, GamepadButtonLabel.Triangle)]
    public async Task GetLabelShouldBeTheShapesOfAPlayStationGamepad(GamepadButton button, GamepadButtonLabel printed)
    {
        using VirtualGamepad dualSense = VirtualGamepad.AttachTo(_loop, GamepadModel.DualSense);

        GamepadButtonLabel label = _gamepads[1].GetLabel(button);

        await label.Should().BeEqualTo(printed);
    }

    [Test]
    public async Task GetLabelShouldBeUnknownForAButtonThatIsNotAFaceButton()
    {
        GamepadButtonLabel label = _gamepads[0].GetLabel(GamepadButton.Start);

        await label.Should().BeEqualTo(GamepadButtonLabel.Unknown);
    }

    [Test]
    public async Task GetLabelShouldBeUnknownOnceTheGamepadLeft()
    {
        _plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        GamepadButtonLabel label = _gamepads[0].GetLabel(GamepadButton.South);

        await label.Should().BeEqualTo(GamepadButtonLabel.Unknown);
    }

    [Test]
    public async Task CanRumbleShouldBeTrueForAGamepadWithMotors()
    {
        await _gamepads[0].CanRumble.Should().BeTrue();
    }

    [Test]
    public async Task CanRumbleShouldBeFalseOnceTheGamepadLeft()
    {
        _plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].CanRumble.Should().BeFalse();
    }

    [Test]
    public async Task CanRumbleTriggersShouldBeTrueForAGamepadWithMotorsInItsTriggers()
    {
        await _gamepads[0].CanRumbleTriggers.Should().BeTrue();
    }

    [Test]
    public async Task CanRumbleTriggersShouldBeFalseOnceTheGamepadLeft()
    {
        _plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].CanRumbleTriggers.Should().BeFalse();
    }

    [Test]
    public async Task RumbleShouldDriveTheTwoMotorsOfTheGamepad()
    {
        _gamepads[0].Rumble(1f, 0f, _oneSecond);

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((ushort.MaxValue, ushort.MinValue));
    }

    [Test]
    public async Task RumbleShouldKeepAStrengthBetweenZeroAndOne()
    {
        _gamepads[0].Rumble(-1f, 2f, _oneSecond);

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((ushort.MinValue, ushort.MaxValue));
    }

    [Test]
    public async Task RumbleShouldOnlyReachItsOwnGamepad()
    {
        using VirtualGamepad second = VirtualGamepad.AttachTo(_loop);

        _gamepads[1].Rumble(1f, 1f, _oneSecond);

        await (_plugged.RumbleCalls, second.RumbleCalls).Should().BeEqualTo((0, 1));
    }

    [Test]
    public async Task RumbleTriggersShouldDriveTheTwoTriggersOfTheGamepad()
    {
        _gamepads[0].RumbleTriggers(0f, 1f, _oneSecond);

        await (_plugged.LeftTriggerMotor, _plugged.RightTriggerMotor).Should().BeEqualTo((ushort.MinValue, ushort.MaxValue));
    }

    [Test]
    public async Task RumbleTriggersShouldKeepAStrengthBetweenZeroAndOne()
    {
        _gamepads[0].RumbleTriggers(2f, -1f, _oneSecond);

        await (_plugged.LeftTriggerMotor, _plugged.RightTriggerMotor).Should().BeEqualTo((ushort.MaxValue, ushort.MinValue));
    }

    [Test]
    public async Task RumbleTriggersShouldLeaveTheBodyOfTheGamepadAlone()
    {
        _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond);

        await _plugged.RumbleCalls.Should().BeZero();
    }

    [Test]
    public async Task RumbleTriggersShouldNotStartARumbleWithoutAnEnd()
    {
        _gamepads[0].RumbleTriggers(1f, 1f, TimeSpan.Zero);

        await _plugged.TriggerRumbleCalls.Should().BeZero();
    }

    [Test]
    public async Task RumbleStrengthShouldSoftenTheMotors()
    {
        _gamepads[0].RumbleStrength = 0.5f;
        _gamepads[0].Rumble(1f, 0f, _oneSecond);

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo(((ushort)32768, ushort.MinValue));
    }

    [Test]
    public async Task RumbleStrengthShouldSoftenTheTriggers()
    {
        _gamepads[0].RumbleStrength = 0.5f;
        _gamepads[0].RumbleTriggers(1f, 0f, _oneSecond);

        await (_plugged.LeftTriggerMotor, _plugged.RightTriggerMotor).Should().BeEqualTo(((ushort)32768, ushort.MinValue));
    }

    [Test]
    public async Task RumbleStrengthShouldLeaveTheMotorsStoppedAtZero()
    {
        _gamepads[0].RumbleStrength = 0f;
        _gamepads[0].Rumble(1f, 1f, _oneSecond);

        await _plugged.RumbleCalls.Should().BeZero();
    }

    [Test]
    public async Task RumbleStrengthShouldReachTheRumbleThatPlays()
    {
        _gamepads[0].Rumble(1f, 1f, _oneSecond);

        _gamepads[0].RumbleStrength = 0f;
        _gamepads.AdvanceRumble(0f);

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((ushort.MinValue, ushort.MinValue));
    }

    [Test]
    public async Task StopRumbleShouldStopTheMotorsOfTheGamepad()
    {
        _gamepads[0].Rumble(1f, 1f, _oneSecond);

        _gamepads[0].StopRumble();

        await (_plugged.StrongMotor, _plugged.WeakMotor).Should().BeEqualTo((ushort.MinValue, ushort.MinValue));
    }

    [Test]
    public async Task StopRumbleShouldStopTheTriggersOfTheGamepad()
    {
        _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond);

        _gamepads[0].StopRumble();

        await (_plugged.LeftTriggerMotor, _plugged.RightTriggerMotor).Should().BeEqualTo((ushort.MinValue, ushort.MinValue));
    }

    [Test]
    public async Task RumbleTriggersShouldEndEvenWhenItLastsLessThanAMillisecond()
    {
        _gamepads[0].RumbleTriggers(1f, 1f, TimeSpan.FromMicroseconds(100));
        await Task.Delay(5);
        VirtualGamepad.DeliverEventsTo(_loop);

        await _plugged.LeftTriggerMotor.Should().BeEqualTo(ushort.MinValue);
    }

    [Test]
    public async Task RumbleShouldThrowFromAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(() => _gamepads[0].Rumble(1f, 1f, _oneSecond)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task RumbleTriggersShouldThrowFromAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(() => _gamepads[0].RumbleTriggers(1f, 1f, _oneSecond)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task StopRumbleShouldThrowFromAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(_gamepads[0].StopRumble))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task HasLightShouldBeTrueForAGamepadWithALight()
    {
        await _gamepads[0].HasLight.Should().BeTrue();
    }

    [Test]
    public async Task HasLightShouldBeFalseOnceTheGamepadLeft()
    {
        _plugged.Detach();
        VirtualGamepad.DeliverEventsTo(_loop);

        await _gamepads[0].HasLight.Should().BeFalse();
    }

    [Test]
    public async Task SetLightShouldChangeTheColorOfTheLight()
    {
        _gamepads[0].SetLight(Color.Gold);

        await _plugged.Light.Should().BeEqualTo(Color.Gold);
    }

    [Test]
    public async Task SetLightShouldLeaveTheLightAloneUntilTheGameSetsOne()
    {
        await _plugged.Light.Should().BeNull();
    }

    [Test]
    public async Task SetLightShouldThrowFromAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(() => _gamepads[0].SetLight(Color.Gold)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task ToStringShouldGiveTheSeatAndTheName()
    {
        string text = _gamepads[0].ToString();

        await text.Should().BeEqualTo($"Gamepad #0 {_gamepads[0].Name}");
    }
}
