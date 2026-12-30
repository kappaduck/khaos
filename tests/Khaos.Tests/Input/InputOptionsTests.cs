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
    [Test]
    public async Task ValueShouldTurnTheGamepadsOnByDefault()
    {
        InputOptions options = Resolve(Configuration([]), static _ => { });

        await options.Gamepads.Enabled.Should().BeTrue();
    }

    [Test]
    public async Task ValueShouldSetTheDeadZoneToFifteenPercentByDefault()
    {
        InputOptions options = Resolve(Configuration([]), static _ => { });

        await options.Gamepads.DeadZone.Should().BeEqualTo(0.15f);
    }

    [Test]
    public async Task ValueShouldReadNoMappingsByDefault()
    {
        InputOptions options = Resolve(Configuration([]), static _ => { });

        await options.Gamepads.MappingsPath.Should().BeNull();
    }

    [Test]
    public async Task ConfigureShouldGiveTheValueWhenTheSectionIsEmpty()
    {
        InputOptions options = Resolve(Configuration([]), static input => input.Gamepads.DeadZone = 0.3f);

        await options.Gamepads.DeadZone.Should().BeEqualTo(0.3f);
    }

    [Test]
    public async Task PostConfigureShouldLetConfigurationReplaceTheDeadZone()
    {
        IConfiguration configuration = Configuration(new() { ["input:gamepads:deadZone"] = "0.2" });

        InputOptions options = Resolve(configuration, static input => input.Gamepads.DeadZone = 0.3f);

        await options.Gamepads.DeadZone.Should().BeEqualTo(0.2f);
    }

    [Test]
    public async Task PostConfigureShouldLetConfigurationTurnTheGamepadsOff()
    {
        IConfiguration configuration = Configuration(new() { ["input:gamepads:enabled"] = "false" });

        InputOptions options = Resolve(configuration, static _ => { });

        await options.Gamepads.Enabled.Should().BeFalse();
    }

    [Test]
    public async Task PostConfigureShouldLetConfigurationSetTheMappings()
    {
        IConfiguration configuration = Configuration(new() { ["input:gamepads:mappingsPath"] = "gamepads.txt" });

        InputOptions options = Resolve(configuration, static _ => { });

        await options.Gamepads.MappingsPath.Should().BeEqualTo("gamepads.txt");
    }

    [Test]
    public async Task PostConfigureShouldReadTheDeadZoneFromTheCommandLine()
    {
        IConfiguration configuration = new ConfigurationBuilder().AddCommandLine(["--input:gamepads:deadZone", "0.25"]).Build();

        InputOptions options = Resolve(configuration, static _ => { });

        await options.Gamepads.DeadZone.Should().BeEqualTo(0.25f);
    }

    [Test]
    public async Task PostConfigureShouldKeepWhatTheCodeSetsWhenTheSectionIsEmpty()
    {
        InputOptions options = Resolve(Configuration([]), static input => input.Gamepads.Enabled = false);

        await options.Gamepads.Enabled.Should().BeFalse();
    }

    [Test]
    public async Task PostConfigureShouldAcceptARumbleStrengthOfZero()
    {
        IConfiguration configuration = Configuration(new() { ["input:gamepads:rumbleStrength"] = "0" });

        InputOptions options = Resolve(configuration, static _ => { });

        await options.Gamepads.RumbleStrength.Should().BeZero();
    }

    [Test]
    public async Task PostConfigureShouldAcceptADeadZoneOfZero()
    {
        IConfiguration configuration = Configuration(new() { ["input:gamepads:deadZone"] = "0" });

        InputOptions options = Resolve(configuration, static _ => { });

        await options.Gamepads.DeadZone.Should().BeZero();
    }

    [Test]
    public async Task ValueShouldThrowWhenTheRumbleStrengthIsAboveOne()
    {
        IConfiguration configuration = Configuration(new() { ["input:gamepads:rumbleStrength"] = "1.5" });

        OptionsValidationException exception = Assert.ThrowsExactly<OptionsValidationException>(() => Resolve(configuration, static _ => { }));

        await exception.Message.Should().Contain("input:gamepads:rumbleStrength must be between 0 and 1, but it is 1.5");
    }

    [Test]
    public async Task PostConfigureShouldLetConfigurationReplaceTheRumbleStrength()
    {
        IConfiguration configuration = Configuration(new() { ["input:gamepads:rumbleStrength"] = "0.2" });

        InputOptions options = Resolve(configuration, static input => input.Gamepads.RumbleStrength = 0.3f);

        await options.Gamepads.RumbleStrength.Should().BeEqualTo(0.2f);
    }

    [Test]
    public async Task ValueShouldThrowWhenTheDeadZoneIsNegative()
    {
        IConfiguration configuration = Configuration(new() { ["input:gamepads:deadZone"] = "-0.1" });

        OptionsValidationException exception = Assert.ThrowsExactly<OptionsValidationException>(() => Resolve(configuration, static _ => { }));

        await exception.Message.Should().Contain("input:gamepads:deadZone");
    }

    [Test]
    public async Task ValueShouldThrowWhenTheDeadZoneIsAboveNinetyFivePercent()
    {
        OptionsValidationException exception = Assert.ThrowsExactly<OptionsValidationException>(() => Resolve(Configuration([]), static input => input.Gamepads.DeadZone = 1f));

        await exception.Message.Should().Contain("input:gamepads:deadZone");
    }

    [Test]
    public async Task PostConfigureShouldReadTheBindingsOfAnActionInTheirOrder()
    {
        IConfiguration configuration = Configuration(new() { ["input:actions:Jump:0"] = "Key.Up", ["input:actions:Jump:1"] = "Gamepad.East" });
        string?[] expected = ["Key.Up", "Gamepad.East"];

        InputOptions options = Resolve(configuration, static _ => { });

        await options.ActionBindings!["Jump"].Should().BeEquivalentTo(expected, StringComparer.Ordinal, CollectionOrdering.Matching);
    }

    [Test]
    public async Task PostConfigureShouldReadOneBindingWrittenAsAString()
    {
        IConfiguration configuration = Json("""{ "input": { "actions": { "Jump": "Key.Up" } } }""");
        string?[] expected = ["Key.Up"];

        InputOptions options = Resolve(configuration, static _ => { });

        await options.ActionBindings!["Jump"].Should().BeEquivalentTo(expected, StringComparer.Ordinal, CollectionOrdering.Matching);
    }

    [Test]
    public async Task PostConfigureShouldReadAnEmptyListAsNoBinding()
    {
        IConfiguration configuration = Json("""{ "input": { "actions": { "Jump": [] } } }""");

        InputOptions options = Resolve(configuration, static _ => { });

        await options.ActionBindings!["Jump"].Should().BeEmpty();
    }

    [Test]
    public async Task PostConfigureShouldKeepANullForTheWarningOfTheActions()
    {
        IConfiguration configuration = Json("""{ "input": { "actions": { "Jump": null } } }""");
        string?[] expected = [null];

        InputOptions options = Resolve(configuration, static _ => { });

        await options.ActionBindings!["Jump"].Should().BeEquivalentTo(expected, StringComparer.Ordinal, CollectionOrdering.Matching);
    }

    [Test]
    public async Task PostConfigureShouldReadNoActionsWhenTheSectionIsEmpty()
    {
        InputOptions options = Resolve(Configuration([]), static _ => { });

        await options.ActionBindings.Should().BeNull();
    }

    [Test]
    public async Task PostConfigureShouldReadAnEmptyMappingsAsNone()
    {
        IConfiguration configuration = Configuration(new() { ["input:gamepads:mappingsPath"] = "" });

        InputOptions options = Resolve(configuration, static input => input.Gamepads.MappingsPath = "gamepads.txt");

        await options.Gamepads.MappingsPath.Should().BeNull();
    }

    private static IConfiguration Configuration(Dictionary<string, string?> values)
        => new ConfigurationBuilder().AddInMemoryCollection(values).Build();

    private static IConfiguration Json(string json)
        => new ConfigurationBuilder().AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes(json))).Build();

    private static InputOptions Resolve(IConfiguration configuration, Action<InputOptions> code)
    {
        ServiceCollection services = new();

        services.Configure(code);
        InputSettings.Register(services, configuration);

        return services.BuildServiceProvider().GetRequiredService<IOptions<InputOptions>>().Value;
    }
}
