// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Input.Actions;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputMaxActionsTests
{
    private const int Last = 63;

    private readonly InputDevices _input;
    private readonly InputActionTable _table;

    public InputMaxActionsTests()
    {
        InputActionDefinition last = InputActionDefinition.Button("Last", GamepadButton.South);
        InputActionDefinition[] actions = [.. Enumerable.Repeat(InputActionDefinition.Button("Jump", Scancode.Space), Last), last];

        Keyboard keyboard = new();
        Mouse mouse = new();
        GamepadSeats gamepads = new();

        _table = new InputActionTable(actions, keyboard, mouse, gamepads);
        _input = new InputDevices(keyboard, mouse, gamepads, _table);

        _input.Apply(new Event(new GamepadConnected(0)));
        _input.Apply(new Event(new GamepadButtonPressed(0, GamepadButton.South)));
    }

    [Test]
    public async Task IsDownShouldBeTrueForTheLastAction()
    {
        bool down = _table.Everyone.Button(Last).IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeFalseForTheLastActionOnceTheGamepadLeaves()
    {
        _input.Apply(new Event(new GamepadDisconnected(0)));

        bool down = _table.Everyone.Button(Last).IsDown;

        await down.Should().BeFalse();
    }
}
