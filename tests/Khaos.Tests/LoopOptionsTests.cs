// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace KappaDuck.Khaos.Tests;

internal sealed class LoopOptionsTests
{
    private readonly ServiceCollection _services = new();

    [Test]
    public async Task FixedRateShouldBe60ByDefault()
    {
        LoopOptions loop = Bind([]);

        await loop.FixedRate.Should().BeEqualTo(60);
    }

    [Test]
    public async Task MaxFrameTimeShouldBeAQuarterOfASecondByDefault()
    {
        LoopOptions loop = Bind([]);

        await loop.MaxFrameTime.Should().BeEqualTo(TimeSpan.FromSeconds(0.25));
    }

    [Test]
    public async Task BindShouldKeepTheCodeWithoutASetting()
    {
        _services.Configure<LoopOptions>(static loop => loop.FixedRate = 120);

        LoopOptions loop = Bind([]);

        await loop.FixedRate.Should().BeEqualTo(120);
    }

    [Test]
    public async Task BindShouldIgnoreAFixedRate()
    {
        _services.Configure<LoopOptions>(static loop => loop.FixedRate = 120);

        LoopOptions loop = Bind(new() { ["loop:fixedRate"] = "30" });

        await loop.FixedRate.Should().BeEqualTo(120);
    }

    [Test]
    public async Task BindShouldWinOverTheMaxFrameTimeOfTheCode()
    {
        _services.Configure<LoopOptions>(static loop => loop.MaxFrameTime = TimeSpan.FromSeconds(0.1));

        LoopOptions loop = Bind(new() { ["loop:maxFrameTime"] = "0.5" });

        await loop.MaxFrameTime.Should().BeEqualTo(TimeSpan.FromSeconds(0.5));
    }

    [Test]
    public async Task BindShouldIgnoreAFixedRateOnTheCommandLine()
    {
        IConfiguration configuration = new ConfigurationBuilder().AddCommandLine(["--loop:fixedRate", "50"]).Build();

        LoopOptions loop = _services.Bind<LoopOptions>(LoopSettings.Register, configuration);

        await loop.FixedRate.Should().BeEqualTo(60);
    }

    [Test]
    public async Task BindShouldRefuseAFixedRateOfZero()
    {
        _services.Configure<LoopOptions>(static loop => loop.FixedRate = 0);

        await Assert.That(() => Bind([]))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("LoopOptions.FixedRate");
    }

    [Test]
    public async Task BindShouldRefuseAFixedRateAboveOneThousand()
    {
        _services.Configure<LoopOptions>(static loop => loop.FixedRate = 1001);

        await Assert.That(() => Bind([]))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("LoopOptions.FixedRate");
    }

    [Test]
    public async Task BindShouldAcceptAFixedRateOfOneThousand()
    {
        _services.Configure<LoopOptions>(static loop => loop.FixedRate = 1000);

        LoopOptions loop = Bind([]);

        await loop.FixedRate.Should().BeEqualTo(1000);
    }

    [Test]
    public async Task BindShouldRefuseAMaxFrameTimeShorterThanAStep()
    {
        _services.Configure<LoopOptions>(static loop => loop.MaxFrameTime = TimeSpan.FromSeconds(0.01));

        await Assert.That(() => Bind([]))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("loop:maxFrameTime");
    }

    [Test]
    public async Task BindShouldRefuseAMaxFrameTimeLongerThanASecond()
    {
        await Assert.That(() => Bind(new() { ["loop:maxFrameTime"] = "2" }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("loop:maxFrameTime");
    }

    [Test]
    [Arguments("NaN")]
    [Arguments("soon")]
    public async Task BindShouldRefuseAMaxFrameTimeThatIsNotANumber(string value)
    {
        await Assert.That(() => Bind(new() { ["loop:maxFrameTime"] = value }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("loop:maxFrameTime");
    }

    [Test]
    public async Task BindShouldRefuseAnInfiniteMaxFrameTime()
    {
        await Assert.That(() => Bind(new() { ["loop:maxFrameTime"] = "Infinity" }))
                    .ThrowsExactly<OptionsValidationException>()
                    .WithMessageContaining("loop:maxFrameTime");
    }

    [Test]
    public async Task PauseWhenMinimizedShouldBeTrueByDefault()
    {
        LoopOptions loop = Bind([]);

        await loop.PauseWhenMinimized.Should().BeTrue();
    }

    [Test]
    public async Task BindShouldTurnOffThePauseWhenMinimized()
    {
        LoopOptions loop = Bind(new() { ["loop:pauseWhenMinimized"] = "false" });

        await loop.PauseWhenMinimized.Should().BeFalse();
    }

    [Test]
    public async Task BindShouldKeepThePauseOfTheCode()
    {
        _services.Configure<LoopOptions>(static loop => loop.PauseWhenMinimized = false);

        LoopOptions loop = Bind([]);

        await loop.PauseWhenMinimized.Should().BeFalse();
    }

    private LoopOptions Bind(Dictionary<string, string?> settings) => _services.Bind<LoopOptions>(LoopSettings.Register, settings);
}
