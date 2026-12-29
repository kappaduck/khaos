// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

[NotInParallel(Sequential.Engine)]
internal sealed class GamepadDeviceTests : IDisposable
{
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly GamepadSeats _gamepads = new();

    public void Dispose() => GameMetadata.Clear();

    [Test]
    public async Task NameShouldBeEmptyOnAnEmptySeat()
    {
        string name = _gamepads[0].Name;

        await name.Should().BeEmpty();
    }

    [Test]
    public async Task NameShouldBeTheNameOfTheGamepad()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        await _gamepads[0].Name.Should().BeEqualTo(GamepadModel.Default.Name);
    }

    [Test]
    public async Task NameShouldStillBeThereWhileTheGameHearsTheGamepadLeft()
    {
        string name = string.Empty;
        _game.OnEvent(static received => received is GamepadDisconnected).Callback(() => name = _gamepads[0].Name);
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        await name.Should().BeEqualTo(GamepadModel.Default.Name);
    }

    [Test]
    public async Task NameShouldBeEmptyOnceTheGamepadLeft()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads[0].Name.Should().BeEmpty();
    }

    [Test]
    public async Task GetLabelShouldBeUnknownOnAnEmptySeat()
    {
        GamepadButtonLabel label = _gamepads[0].GetLabel(GamepadButton.South);

        await label.Should().BeEqualTo(GamepadButtonLabel.Unknown);
    }

    [Test]
    [Arguments(GamepadButton.South, GamepadButtonLabel.A)]
    [Arguments(GamepadButton.East, GamepadButtonLabel.B)]
    [Arguments(GamepadButton.West, GamepadButtonLabel.X)]
    [Arguments(GamepadButton.North, GamepadButtonLabel.Y)]
    public async Task GetLabelShouldBeWhatIsPrintedOnTheGamepad(GamepadButton button, GamepadButtonLabel printed)
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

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
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop, GamepadModel.DualSense);

        GamepadButtonLabel label = _gamepads[0].GetLabel(button);

        await label.Should().BeEqualTo(printed);
    }

    [Test]
    public async Task GetLabelShouldBeUnknownForAButtonThatIsNotAFaceButton()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        GamepadButtonLabel label = _gamepads[0].GetLabel(GamepadButton.Start);

        await label.Should().BeEqualTo(GamepadButtonLabel.Unknown);
    }

    [Test]
    public async Task GetLabelShouldBeUnknownOnceTheGamepadLeft()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        GamepadButtonLabel label = _gamepads[0].GetLabel(GamepadButton.South);

        await label.Should().BeEqualTo(GamepadButtonLabel.Unknown);
    }

    [Test]
    public async Task HasLightShouldBeTrueForAGamepadWithALight()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        await _gamepads[0].HasLight.Should().BeTrue();
    }

    [Test]
    public async Task HasLightShouldBeFalseForAGamepadWithoutALight()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop, GamepadModel.Plain);

        await _gamepads[0].HasLight.Should().BeFalse();
    }

    [Test]
    public async Task HasLightShouldBeFalseOnceTheGamepadLeft()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        plugged.Detach();
        VirtualGamepad.DeliverEventsTo(loop);

        await _gamepads[0].HasLight.Should().BeFalse();
    }

    [Test]
    public async Task SetLightShouldChangeTheColorOfTheLight()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        _gamepads[0].SetLight(Color.Gold);

        await plugged.Light.Should().BeEqualTo(Color.Gold);
    }

    [Test]
    public async Task SetLightShouldLeaveTheLightAloneUntilTheGameSetsOne()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);

        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        await plugged.Light.Should().BeNull();
    }

    [Test]
    public async Task SetLightShouldGiveItsColorToAGamepadThatTakesTheSeatLater()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        _gamepads[0].SetLight(Color.Gold);

        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        await plugged.Light.Should().BeEqualTo(Color.Gold);
    }

    [Test]
    public async Task SetLightShouldDoNothingOnAGamepadWithoutALight()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop, GamepadModel.Plain);

        await Assert.That(() => _gamepads[0].SetLight(Color.Gold))
                    .ThrowsNothing();
    }

    [Test]
    public async Task SetLightShouldThrowFromAnotherThread()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        await Assert.That(() => OtherThread.Call(() => _gamepads[0].SetLight(Color.Gold)))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task ToStringShouldSayTheSeatIsEmpty()
    {
        string text = _gamepads[2].ToString();

        await text.Should().BeEqualTo("Gamepad #2, empty");
    }

    [Test]
    public async Task ToStringShouldGiveTheSeatAndTheName()
    {
        using RunningLoop loop = TestEngine.Start(_game, _gamepads);
        using VirtualGamepad plugged = VirtualGamepad.AttachTo(loop);

        string text = _gamepads[0].ToString();

        await text.Should().BeEqualTo($"Gamepad #0 {_gamepads[0].Name}");
    }
}
