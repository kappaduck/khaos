// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Input.Actions;
using Microsoft.Extensions.Logging;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Input.Actions;

internal sealed class ConfiguredBindingsTests : IDisposable
{
    private readonly TestInput _input = new();
    private readonly ILogger _logger;
    private readonly ILoggerFactory _loggers;
    private readonly LogRecorder _logs = new();

    public ConfiguredBindingsTests()
    {
        _loggers = _logs.Factory(LogLevel.Debug);
        _logger = _loggers.CreateLogger<InputActions>();
    }

    private InputButton Jump => _input.Everyone.Button(TestInput.Jump);

    public void Dispose()
    {
        _loggers.Dispose();
        _logs.Dispose();
    }

    [Test]
    public async Task ApplyShouldReplaceTheBindingsOfAnAction()
    {
        InputBinding[] expected = [Scancode.Up, GamepadButton.East];
        Dictionary<string, string?[]> settings = new() { ["Jump"] = ["Key.Up", "Gamepad.East"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);
        InputBinding[] bindings = Jump.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ApplyShouldMatchTheNameOfTheActionInAnyCase()
    {
        InputBinding[] expected = [Scancode.Up];
        Dictionary<string, string?[]> settings = new() { ["jump"] = ["Key.Up"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);
        InputBinding[] bindings = Jump.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ApplyShouldReadAStickMadeOfFourKeys()
    {
        InputBinding[] expected = [InputBinding.Keys(Scancode.Left, Scancode.Right, Scancode.Up, Scancode.Down), GamepadStick.Right];
        Dictionary<string, string?[]> settings = new() { ["Move"] = ["Key.Left Key.Right Key.Up Key.Down", "Stick.Right"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);
        InputBinding[] bindings = _input.Everyone.Stick(TestInput.Move).Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ApplyShouldLeaveTheOtherActionsAlone()
    {
        InputBinding[] expected = [MouseButton.Left];
        Dictionary<string, string?[]> settings = new() { ["Jump"] = ["Key.Up"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);
        InputBinding[] bindings = _input.Everyone.Button(TestInput.Fire).Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ApplyShouldMakeTheNewBindingsTheOnesToResetTo()
    {
        InputBinding[] expected = [Scancode.Up];
        Dictionary<string, string?[]> settings = new() { ["Jump"] = ["Key.Up"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);
        Jump.Rebind(Scancode.Enter);
        Jump.ResetBindings();
        InputBinding[] bindings = Jump.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ApplyShouldLogNothingForValidSettings()
    {
        Dictionary<string, string?[]> settings = new() { ["Jump"] = ["Key.Up"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);

        await _logs.Entries.Count.Should().BeZero();
    }

    [Test]
    public async Task ApplyShouldWarnAboutAnActionTheGameDoesNotDeclare()
    {
        Dictionary<string, string?[]> settings = new() { ["Dash"] = ["Key.Up"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);

        await _logs.Entries.Count(static log => log.Level == LogLevel.Warning && log.Message.Contains("input:actions:Dash", StringComparison.Ordinal)).Should().BeEqualTo(1);
    }

    [Test]
    public async Task ApplyShouldNameTheActionsOfTheGameInTheWarning()
    {
        Dictionary<string, string?[]> settings = new() { ["Dash"] = ["Key.Up"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);

        await _logs.Entries.Single().Message.Should().Contain("Jump, Fire, Turn, Move");
    }

    [Test]
    public async Task ApplyShouldWarnAboutABindingItCannotRead()
    {
        Dictionary<string, string?[]> settings = new() { ["Jump"] = ["Key.Spacebar"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);

        await _logs.Entries.Count(static log => log.Level == LogLevel.Warning && log.Message.Contains("Key.Spacebar", StringComparison.Ordinal)).Should().BeEqualTo(1);
    }

    [Test]
    public async Task ApplyShouldKeepTheBindingsOfAnActionWithABindingItCannotRead()
    {
        InputBinding[] expected = [Scancode.Space, GamepadButton.South];
        Dictionary<string, string?[]> settings = new() { ["Jump"] = ["Key.Up", "Key.Spacebar"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);
        InputBinding[] bindings = Jump.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ApplyShouldWarnAboutABindingThatDoesNotFitTheAction()
    {
        Dictionary<string, string?[]> settings = new() { ["Jump"] = ["Stick.Left"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);

        await _logs.Entries.Count(static log => log.Level == LogLevel.Warning && log.Message.Contains("Stick.Left", StringComparison.Ordinal)).Should().BeEqualTo(1);
    }

    [Test]
    public async Task ApplyShouldKeepTheBindingsOfAnActionWithABindingThatDoesNotFit()
    {
        InputBinding[] expected = [Scancode.Space, GamepadButton.South];
        Dictionary<string, string?[]> settings = new() { ["Jump"] = ["Stick.Left"] };

        ConfiguredBindings.Apply(settings, _input.Table, _logger);
        InputBinding[] bindings = Jump.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ApplyShouldReadTheNewKeyRightAway()
    {
        Dictionary<string, string?[]> settings = new() { ["Jump"] = ["Key.Up"] };
        _input.Press(Scancode.Up);

        ConfiguredBindings.Apply(settings, _input.Table, _logger);

        await Jump.IsDown.Should().BeTrue();
    }
}
