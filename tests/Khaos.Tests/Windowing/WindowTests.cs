// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using TUnit.Core.Enums;

namespace KappaDuck.Khaos.Tests.Windowing;

[NotInParallel(Sequential.Engine)]
internal sealed class WindowTests : IDisposable
{
    private static readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    public WindowTests()
    {
        _window.Open(null, _options);
    }

    public void Dispose()
    {
        _window.Close();
        _session.Dispose();
    }

    [Test]
    [OffscreenOnly]
    public async Task CanMoveShouldReturnFalseWithoutARealScreen()
    {
        await _window.CanMove.Should().BeFalse();
    }

    [Test]
    [RealScreenOnly]
    [RunOn(OS.Windows)]
    public async Task CanMoveShouldReturnTrueOnWindows()
    {
        await _window.CanMove.Should().BeTrue();
    }

    [Test]
    [OffscreenOnly]
    public async Task PositionShouldDoNothingWhenTheWindowCannotMove()
    {
        await Assert.That(() => _window.Position = new PointI(50, 60))
                    .ThrowsNothing();
    }

    [Test]
    public async Task DisplayShouldUseThePrimaryScreenForTheDefaultDisplay()
    {
        _window.Display = default;
        SDLVideo.Sync(_window);

        await _window.Display.Should().BeEqualTo(Display.Primary);
    }

    [Test]
    public async Task MoveToShouldUseThePrimaryScreenForAnUnpluggedDisplay()
    {
        Display unplugged = new(SDLVideo.UnpluggedDisplayId);

        _window.MoveTo(unplugged, new PointI(50, 60));
        SDLVideo.Sync(_window);

        await _window.Display.Should().BeEqualTo(Display.Primary);
    }

    [Test]
    [RealScreenOnly]
    public async Task PositionShouldMoveTheWindow()
    {
        _window.Position = new PointI(50, 60);
        SDLVideo.Sync(_window);

        await _window.Position.Should().BeEqualTo(new PointI(50, 60));
    }

    [Test]
    [MultipleScreensOnly]
    public async Task MoveToShouldPlaceTheWindowOnThatDisplay()
    {
        Display second = SecondDisplay();

        _window.MoveTo(second, new PointI(20, 20));
        SDLVideo.Sync(_window);

        await _window.Display.Should().BeEqualTo(second);
        await _window.Position.Should().BeEqualTo(new PointI(20, 20));
    }

    [Test]
    [MultipleScreensOnly]
    public async Task MoveToShouldKeepTheLogicalSizeOnAScreenWithAnotherScale()
    {
        Display second = SecondDisplay();

        _window.MoveTo(second, new PointI(20, 20));
        SDLVideo.Sync(_window);

        await _window.Size.Should().BeEqualTo(new SizeI(640, 360));
    }

    [Test]
    [MultipleScreensOnly]
    public async Task MoveToShouldKeepTheLimitsOnAScreenWithAnotherScale()
    {
        Display second = SecondDisplay();
        _window.MaximumSize = new SizeI(640, 360);

        _window.MoveTo(second, new PointI(20, 20));
        SDLVideo.Sync(_window);

        await _window.MaximumSize.Should().BeEqualTo(new SizeI(640, 360));
        await _window.Size.Should().BeEqualTo(new SizeI(640, 360));
    }

    [Test]
    [MultipleScreensOnly]
    public async Task DisplayShouldMoveTheWindowToAnotherDisplay()
    {
        Display second = SecondDisplay();

        _window.Display = second;
        SDLVideo.Sync(_window);

        await _window.Display.Should().BeEqualTo(second);
    }

    [Test]
    public async Task TitleShouldChangeTheNativeTitle()
    {
        _window.Title = "Rubber Duck! - Level 2";

        await _window.Title.Should().BeEqualTo("Rubber Duck! - Level 2");
    }

    [Test]
    public async Task SetTitleShouldUseOnlyTheCharactersOfTheSpan()
    {
        ReadOnlySpan<char> level = "Rubber Duck! - Level 2 - Boss".AsSpan(0, 22);

        _window.SetTitle(level);

        await _window.Title.Should().BeEqualTo("Rubber Duck! - Level 2");
    }

    [Test]
    public async Task SetTitleShouldFormatAnInterpolatedString()
    {
        const int level = 2;

        _window.SetTitle($"Rubber Duck! - Level {level}");

        await _window.Title.Should().BeEqualTo("Rubber Duck! - Level 2");
    }

    [Test]
    public async Task SetTitleShouldKeepCharactersOutsideAscii()
    {
        _window.SetTitle("Canard — Niveau 2 🦆");

        await _window.Title.Should().BeEqualTo("Canard — Niveau 2 🦆");
    }

    [Test]
    public async Task SetTitleShouldAcceptATitleTooLongForTheStack()
    {
        string longTitle = new('Q', 1000);

        _window.SetTitle(longTitle);

        await _window.Title.Should().BeEqualTo(longTitle);
    }

    [Test]
    public async Task SetTitleShouldAcceptAnEmptyTitle()
    {
        _window.SetTitle([]);

        await _window.Title.Should().BeEqualTo(string.Empty);
    }

    [Test]
    public async Task SizeShouldResizeTheWindow()
    {
        _window.Size = new SizeI(800, 600);
        SDLVideo.Sync(_window);

        await _window.Size.Should().BeEqualTo(new SizeI(800, 600));
    }

    [Test]
    [Arguments(0, 600)]
    [Arguments(800, 0)]
    public async Task SizeShouldRejectAnEmptySize(int width, int height)
    {
        await Assert.That(() => _window.Size = new SizeI(width, height))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task SizeInPixelsShouldBeTheSizeTimesThePixelDensity()
    {
        SizeI expected = (_window.Size * _window.PixelDensity).Round();

        await _window.SizeInPixels.Should().BeEqualTo(expected);
    }

    [Test]
    public async Task MinimumSizeShouldStoreTheLimit()
    {
        _window.MinimumSize = new SizeI(320, 180);

        await _window.MinimumSize.Should().BeEqualTo(new SizeI(320, 180));
    }

    [Test]
    public async Task MaximumSizeShouldStoreTheLimit()
    {
        _window.MaximumSize = new SizeI(1920, 1080);

        await _window.MaximumSize.Should().BeEqualTo(new SizeI(1920, 1080));
    }

    [Test]
    public async Task MinimumSizeShouldLimitTheNativeWindow()
    {
        _window.MinimumSize = new SizeI(320, 180);

        SizeI native = SDLVideo.MinimumSizeOf(_window);

        await native.Width.Should().BeGreaterThanOrEqualTo(320);
        await native.Height.Should().BeGreaterThanOrEqualTo(180);
    }

    [Test]
    public async Task MinimumSizeShouldRejectANegativeSize()
    {
        await Assert.That(() => _window.MinimumSize = new SizeI(-1, 180))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task MinimumSizeShouldNameTheNegativeSide()
    {
        ArgumentOutOfRangeException exception = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _window.MinimumSize = new SizeI(-1, 180));

        await exception.ParamName.Should().BeEqualTo("value.Width");
    }

    [Test]
    public async Task MaximumSizeShouldRejectANegativeSize()
    {
        await Assert.That(() => _window.MaximumSize = new SizeI(640, -1))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task MinimumSizeShouldRejectASizeLargerThanTheMaximum()
    {
        _window.MaximumSize = new SizeI(800, 600);

        await Assert.That(() => _window.MinimumSize = new SizeI(1024, 480))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task MaximumSizeShouldRejectASizeSmallerThanTheMinimum()
    {
        _window.MinimumSize = new SizeI(320, 180);

        await Assert.That(() => _window.MaximumSize = new SizeI(640, 120))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task MaximumSizeShouldLimitOneSideOnly()
    {
        _window.MaximumSize = new SizeI(800, 0);

        SizeI native = SDLVideo.MaximumSizeOf(_window);

        await native.Width.Should().BeGreaterThan(0);
        await native.Height.Should().BeEqualTo(short.MaxValue);
    }

    [Test]
    public async Task MaximumSizeShouldRemoveTheLimit()
    {
        _window.MaximumSize = new SizeI(800, 600);

        _window.MaximumSize = default;

        await SDLVideo.MaximumSizeOf(_window).Should().BeEqualTo(default);
    }

    [Test]
    public async Task MaximumSizeShouldAcceptNoLimitOnASideTheMinimumLimits()
    {
        _window.MinimumSize = new SizeI(320, 180);

        _window.MaximumSize = new SizeI(0, 600);

        await _window.MaximumSize.Should().BeEqualTo(new SizeI(0, 600));
    }

    [Test]
    [RealScreenOnly]
    public async Task ResizableShouldChangeTheNativeFlag()
    {
        _window.Resizable = true;

        await _window.Resizable.Should().BeTrue();
    }

    [Test]
    public async Task FullscreenShouldEnterAndLeaveFullscreen()
    {
        _window.Fullscreen = true;
        SDLVideo.Sync(_window);
        bool entered = _window.Fullscreen;

        _window.Fullscreen = false;
        SDLVideo.Sync(_window);
        bool left = !_window.Fullscreen;

        await entered.Should().BeTrue();
        await left.Should().BeTrue();
    }

    [Test]
    public async Task HideShouldHideTheWindow()
    {
        _window.Hide();

        await _window.Hidden.Should().BeTrue();
    }

    [Test]
    public async Task ShowShouldShowAHiddenWindow()
    {
        _window.Hide();

        _window.Show();

        await _window.Hidden.Should().BeFalse();
    }

    [Test]
    [RealScreenOnly]
    public async Task MaximizeShouldMaximizeTheWindow()
    {
        _window.Resizable = true;

        _window.Maximize();
        SDLVideo.Sync(_window);

        await _window.Maximized.Should().BeTrue();
    }

    [Test]
    [RealScreenOnly]
    public async Task FocusableShouldChangeTheNativeFlag()
    {
        _window.Focusable = false;

        await _window.Focusable.Should().BeFalse();
    }

    [Test]
    public async Task OpacityShouldRejectAValueAboveOne()
    {
        await Assert.That(() => _window.Opacity = 1.5f)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task OpacityShouldRejectAValueBelowZero()
    {
        await Assert.That(() => _window.Opacity = -0.5f)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task OpacityShouldRejectNaN()
    {
        await Assert.That(() => _window.Opacity = float.NaN)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task OpacityShouldRejectANaNWithoutItsSignBit()
    {
        float positiveNaN = BitConverter.Int32BitsToSingle(0x7FC00000);

        await Assert.That(() => _window.Opacity = positiveNaN)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task OpacityShouldBe1ByDefault()
    {
        await _window.Opacity.Should().BeEqualTo(1f);
    }

    [Test]
    [OffscreenOnly]
    public async Task OpacityShouldThrowWhenTheScreenCannotChangeIt()
    {
        await Assert.That(() => _window.Opacity = 0.5f)
                    .ThrowsExactly<PlatformException>();
    }

    [Test]
    public async Task FocusableShouldReturnTrueByDefault()
    {
        await _window.Focusable.Should().BeTrue();
    }

    [Test]
    public async Task MinimizedShouldReturnFalseForANewWindow()
    {
        await _window.Minimized.Should().BeFalse();
    }

    [Test]
    public async Task MaximizedShouldReturnFalseForANewWindow()
    {
        await _window.Maximized.Should().BeFalse();
    }

    [Test]
    [OffscreenOnly]
    public async Task OccludedShouldReturnFalseWithoutARealScreen()
    {
        await _window.Occluded.Should().BeFalse();
    }

    [Test]
    public async Task CloseShouldMakeEveryMemberThrow()
    {
        _window.Close();

        await Assert.That(() => _window.Title)
                    .ThrowsExactly<InvalidOperationException>();
        await Assert.That(() => _window.SetTitle("Rubber Duck!"))
                    .ThrowsExactly<InvalidOperationException>();
        await Assert.That(() => _window.Size)
                    .ThrowsExactly<InvalidOperationException>();
        await Assert.That(() => _window.MaximumSize)
                    .ThrowsExactly<InvalidOperationException>();
        await Assert.That(() => _window.MinimumSize)
                    .ThrowsExactly<InvalidOperationException>();
        await Assert.That(_window.Show)
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task CloseShouldSayTheWindowIsClosed()
    {
        _window.Close();

        await Assert.That(() => _window.Title)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The window is closed: the game has exited.");
    }

    [Test]
    public async Task CloseShouldBeSafeToCallTwice()
    {
        _window.Close();

        await Assert.That(_window.Close)
                    .ThrowsNothing();
    }

    [Test]
    public async Task PixelDensityShouldMatchTheDisplayOfTheWindow()
    {
        float density = _window.Display.PixelDensity;

        await density.Should().BeCloseTo(_window.PixelDensity, 0.001f);
    }

    [Test]
    public async Task TitleShouldThrowFromAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(() => _ = _window.Title))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task ToStringShouldGiveTheTitleAndTheSize()
    {
        string text = _window.ToString();

        await text.Should().BeEqualTo("Window \"Rubber Duck!\" 640 × 360");
    }

    [Test]
    public async Task ToStringShouldSayTheWindowIsClosed()
    {
        _window.Close();

        string text = _window.ToString();

        await text.Should().BeEqualTo("Window, closed");
    }

    [Test]
    public async Task ToStringShouldNotReadTheWindowFromAnotherThread()
    {
        string text = string.Empty;

        OtherThread.Call(() => text = _window.ToString());

        await text.Should().BeEqualTo("Window, open");
    }

    private static Display SecondDisplay()
    {
        Display primary = Display.Primary;
        return Display.GetAll().First(display => display != primary);
    }
}
