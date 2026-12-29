// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Hosting;

internal sealed class SettingReaderTests
{
    [Test]
    public async Task ApplyToShouldReadEveryKindOfSetting()
    {
        GameOptions options = Apply(new() { ["game:boolean"] = "TRUE", ["game:enum"] = "absolute", ["game:integer"] = "-5", ["game:single"] = "0.25", ["game:text"] = "Lagoon" });

        await options.Boolean.Should().BeEqualTo(true);
        await options.Enum.Should().BeEqualTo(UriKind.Absolute);
        await options.Integer.Should().BeEqualTo(-5);
        await options.Single.Should().BeEqualTo(0.25f);
        await options.Text.Should().BeEqualTo("Lagoon");
    }

    [Test]
    public async Task ApplyToShouldKeepTheValuesOfTheCodeWhenTheSettingsAreMissing()
    {
        GameOptions options = Apply([]);

        await options.Should().BeEqualTo(new GameOptions());
    }

    [Test]
    public async Task ApplyToShouldKeepTheValuesOfTheCodeWhenTheSettingsAreEmpty()
    {
        GameOptions options = Apply(new() { ["game:boolean"] = "", ["game:enum"] = "", ["game:integer"] = "", ["game:single"] = "" });

        await options.Should().BeEqualTo(new GameOptions());
    }

    [Test]
    public async Task ApplyToShouldReadAnEnumFromItsNumber()
    {
        GameOptions options = Apply(new() { ["game:enum"] = "2" });

        await options.Enum.Should().BeEqualTo(UriKind.Relative);
    }

    [Test]
    public async Task ApplyToShouldTakeAnEmptyText()
    {
        GameOptions options = Apply(new() { ["game:text"] = "" });

        await options.Text.Should().BeEmpty();
    }

    [Test]
    public async Task ApplyToShouldLetAnEmptySettingHideTheOneOfAWeakerSource()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["game:integer"] = "5" })
            .AddCommandLine(["--game:integer="])
            .Build();

        GameOptions options = new();
        new GameSettings(configuration.GetSection("game")).ApplyTo(options);

        await options.Integer.Should().BeEqualTo(1);
    }

    [Test]
    [Arguments("boolean", "yes", "true or false")]
    [Arguments("enum", "Rainbow", "RelativeOrAbsolute, Absolute or Relative")]
    [Arguments("enum", "Auto, Always", "RelativeOrAbsolute, Absolute or Relative")]
    [Arguments("enum", "3", "RelativeOrAbsolute, Absolute or Relative")]
    [Arguments("enum", "-1", "RelativeOrAbsolute, Absolute or Relative")]
    [Arguments("integer", "1.5", "a whole number")]
    [Arguments("integer", "ten", "a whole number")]
    [Arguments("integer", "99999999999", "a whole number")]
    [Arguments("single", "0,5", "a number, such as 0.5")]
    public async Task ApplyToShouldNameTheSettingAndTheValueItRefuses(string key, string value, string expected)
    {
        OptionsValidationException exception = Assert.ThrowsExactly<OptionsValidationException>(() => Apply(new() { [$"game:{key}"] = value }));

        await exception.Message.Should().BeEqualTo($"The setting game:{key} must be {expected}, but it is '{value}'");
    }

    [Test]
    public async Task ApplyToShouldReportEveryFailureInOrder()
    {
        OptionsValidationException exception = Assert.ThrowsExactly<OptionsValidationException>(() => Apply(new() { ["game:integer"] = "ten", ["game:boolean"] = "yes", ["game:text"] = "refused" }));

        string[] expected =
        [
            "The setting game:boolean must be true or false, but it is 'yes'",
            "The setting game:integer must be a whole number, but it is 'ten'",
            "The text is refused"
        ];

        await exception.Failures.Should().BeEquivalentTo(expected, StringComparer.Ordinal, CollectionOrdering.Matching);
        await exception.OptionsType.Should().BeEqualTo(typeof(GameOptions));
    }

    private static GameOptions Apply(Dictionary<string, string?> settings)
    {
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        GameOptions options = new();

        new GameSettings(configuration.GetSection("game")).ApplyTo(options);

        return options;
    }

    private sealed record GameOptions
    {
        public bool Boolean { get; set; }

        public UriKind Enum { get; set; } = UriKind.Absolute;

        public int Integer { get; set; } = 1;

        public float Single { get; set; } = 1f;

        public string Text { get; set; } = "code";
    }

    private sealed class GameSettings(IConfigurationSection section) : SettingReader<GameOptions>(section)
    {
        protected override void Bind(GameOptions options)
        {
            options.Boolean = ReadBoolean("boolean", options.Boolean);
            options.Enum = ReadEnum("enum", options.Enum);
            options.Integer = ReadInteger("integer", options.Integer);
            options.Single = ReadSingle("single", options.Single);
            options.Text = ReadText("text", options.Text);

            if (options.Text == "refused")
                Fail("The text is refused");
        }
    }
}
