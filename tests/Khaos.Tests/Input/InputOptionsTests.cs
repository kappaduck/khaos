// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Text;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputOptionsTests
{
    private readonly ServiceCollection _services = new();

    [Test]
    public async Task GamepadsShouldBeOnByDefault()
    {
        InputOptions input = Bind([]);

        await input.Gamepads.Enabled.Should().BeTrue();
    }

    [Test]
    public async Task DeadZoneShouldBeFifteenPercentByDefault()
    {
        InputOptions input = Bind([]);

        await input.Gamepads.DeadZone.Should().BeEqualTo(0.15f);
    }

    [Test]
    public async Task MappingsPathShouldBeNullByDefault()
    {
        InputOptions input = Bind([]);

        await input.Gamepads.MappingsPath.Should().BeNull();
    }

    [Test]
    public async Task BindShouldKeepTheCodeWithoutASetting()
    {
        _services.Configure<InputOptions>(static input => input.Gamepads.DeadZone = 0.3f);

        InputOptions input = Bind([]);

        await input.Gamepads.DeadZone.Should().BeEqualTo(0.3f);
    }

    [Test]
    public async Task BindShouldWinOverTheDeadZoneOfTheCode()
    {
        _services.Configure<InputOptions>(static input => input.Gamepads.DeadZone = 0.3f);

        InputOptions input = Bind(new() { ["input:gamepads:deadZone"] = "0.2" });

        await input.Gamepads.DeadZone.Should().BeEqualTo(0.2f);
    }

    [Test]
    public async Task BindShouldTurnTheGamepadsOff()
    {
        InputOptions input = Bind(new() { ["input:gamepads:enabled"] = "false" });

        await input.Gamepads.Enabled.Should().BeFalse();
    }

    [Test]
    public async Task BindShouldReadTheMappingsPath()
    {
        InputOptions input = Bind(new() { ["input:gamepads:mappingsPath"] = "gamepads.txt" });

        await input.Gamepads.MappingsPath.Should().BeEqualTo("gamepads.txt");
    }

    [Test]
    public async Task BindShouldReadTheDeadZoneFromTheCommandLine()
    {
        IConfiguration configuration = new ConfigurationBuilder().AddCommandLine(["--input:gamepads:deadZone", "0.25"]).Build();

        InputOptions input = _services.Bind<InputOptions>(InputSettings.Register, configuration);

        await input.Gamepads.DeadZone.Should().BeEqualTo(0.25f);
    }

    [Test]
    public async Task BindShouldKeepTheGamepadsTheCodeTurnsOff()
    {
        _services.Configure<InputOptions>(static input => input.Gamepads.Enabled = false);

        InputOptions input = Bind([]);

        await input.Gamepads.Enabled.Should().BeFalse();
    }

    [Test]
    public async Task BindShouldAcceptARumbleStrengthOfZero()
    {
        InputOptions input = Bind(new() { ["input:gamepads:rumbleStrength"] = "0" });

        await input.Gamepads.RumbleStrength.Should().BeZero();
    }

    [Test]
    public async Task BindShouldAcceptADeadZoneOfZero()
    {
        InputOptions input = Bind(new() { ["input:gamepads:deadZone"] = "0" });

        await input.Gamepads.DeadZone.Should().BeZero();
    }

    [Test]
    public async Task BindShouldRefuseARumbleStrengthAboveOne()
    {
        await Assert.That(() => Bind(new() { ["input:gamepads:rumbleStrength"] = "1.5" }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("input:gamepads:rumbleStrength must be between 0 and 1, but it is 1.5");
    }

    [Test]
    public async Task BindShouldWinOverTheRumbleStrengthOfTheCode()
    {
        _services.Configure<InputOptions>(static input => input.Gamepads.RumbleStrength = 0.3f);

        InputOptions input = Bind(new() { ["input:gamepads:rumbleStrength"] = "0.2" });

        await input.Gamepads.RumbleStrength.Should().BeEqualTo(0.2f);
    }

    [Test]
    public async Task BindShouldRefuseADeadZoneBelowZero()
    {
        await Assert.That(() => Bind(new() { ["input:gamepads:deadZone"] = "-0.1" }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("input:gamepads:deadZone");
    }

    [Test]
    public async Task BindShouldRefuseADeadZoneOfTheCodeAboveNinetyFivePercent()
    {
        _services.Configure<InputOptions>(static input => input.Gamepads.DeadZone = 1f);

        await Assert.That(() => Bind([]))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("input:gamepads:deadZone");
    }

    [Test]
    public async Task BindShouldReadTheBindingsOfAnActionInTheirOrder()
    {
        string?[] expected = ["Key.Up", "Gamepad.East"];

        InputOptions input = Bind(new() { ["input:actions:Jump:0"] = "Key.Up", ["input:actions:Jump:1"] = "Gamepad.East" });

        await input.ActionBindings!["Jump"].Should().BeEquivalentTo(expected, StringComparer.Ordinal, CollectionOrdering.Matching);
    }

    [Test]
    public async Task BindShouldReadOneBindingWrittenAsAString()
    {
        IConfiguration configuration = Json("""{ "input": { "actions": { "Jump": "Key.Up" } } }""");
        string?[] expected = ["Key.Up"];

        InputOptions input = _services.Bind<InputOptions>(InputSettings.Register, configuration);

        await input.ActionBindings!["Jump"].Should().BeEquivalentTo(expected, StringComparer.Ordinal, CollectionOrdering.Matching);
    }

    [Test]
    public async Task BindShouldReadAnEmptyListAsNoBinding()
    {
        IConfiguration configuration = Json("""{ "input": { "actions": { "Jump": [] } } }""");

        InputOptions input = _services.Bind<InputOptions>(InputSettings.Register, configuration);

        await input.ActionBindings!["Jump"].Should().BeEmpty();
    }

    [Test]
    public async Task BindShouldKeepANullForTheWarningOfTheActions()
    {
        IConfiguration configuration = Json("""{ "input": { "actions": { "Jump": null } } }""");
        string?[] expected = [null];

        InputOptions input = _services.Bind<InputOptions>(InputSettings.Register, configuration);

        await input.ActionBindings!["Jump"].Should().BeEquivalentTo(expected, StringComparer.Ordinal, CollectionOrdering.Matching);
    }

    [Test]
    public async Task BindShouldReadNoActionsWithoutASetting()
    {
        InputOptions input = Bind([]);

        await input.ActionBindings.Should().BeNull();
    }

    [Test]
    public async Task BindShouldReadAnEmptyMappingsPathAsNone()
    {
        _services.Configure<InputOptions>(static input => input.Gamepads.MappingsPath = "gamepads.txt");

        InputOptions input = Bind(new() { ["input:gamepads:mappingsPath"] = "" });

        await input.Gamepads.MappingsPath.Should().BeNull();
    }

    private static IConfiguration Json(string json)
        => new ConfigurationBuilder().AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes(json))).Build();

    private InputOptions Bind(Dictionary<string, string?> settings) => _services.Bind<InputOptions>(InputSettings.Register, settings);
}
