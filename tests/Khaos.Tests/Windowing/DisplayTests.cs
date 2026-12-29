// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Tests.Windowing;

[NotInParallel(Sequential.Engine)]
internal sealed class DisplayTests : IDisposable
{
    private const int OffscreenHeight = 768;
    private const int OffscreenWidth = 1024;

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Display" });

    public void Dispose() => _session.Dispose();

    [Test]
    public async Task ConnectedShouldReturnFalseForAScreenThatIsNotConnected()
    {
        Display unplugged = new(SDLVideo.UnpluggedDisplayId);

        await unplugged.Connected.Should().BeFalse();
    }

    [Test]
    public async Task ConnectedShouldReturnTrueForThePrimaryScreen()
    {
        Display display = Display.Primary;

        await display.Connected.Should().BeTrue();
    }

    [Test]
    public async Task NameShouldNotBeEmpty()
    {
        Display display = Display.Primary;

        await display.Name.Should().NotBeEmpty();
    }

    [Test]
    public async Task NameShouldThrowForAScreenThatIsNotConnected()
    {
        Display unplugged = new(SDLVideo.UnpluggedDisplayId);

        await Assert.That(() => unplugged.Name)
                    .ThrowsExactly<PlatformException>();
    }

    [Test]
    [OffscreenOnly]
    public async Task KeyShouldBeTheNameForASingleScreen()
    {
        Display primary = Display.Primary;

        await primary.Key.Should().BeEqualTo(primary.Name);
    }

    [Test]
    [OffscreenOnly]
    public async Task RefreshRateShouldBe0WhenTheSystemDoesNotSay()
    {
        Display display = Display.Primary;

        await display.RefreshRate.Should().BeZero();
    }

    [Test]
    [OffscreenOnly]
    public async Task PixelDensityShouldBe1()
    {
        Display display = Display.Primary;

        await display.PixelDensity.Should().BeEqualTo(1f);
    }

    [Test]
    [OffscreenOnly]
    public async Task SizeInPixelsShouldBeTheSizeAtAScaleOf1()
    {
        SizeI pixels = Display.Primary.SizeInPixels;

        await pixels.Should().BeEqualTo(new SizeI(OffscreenWidth, OffscreenHeight));
    }

    [Test]
    [OffscreenOnly]
    public async Task SizeShouldBeTheSizeOfTheScreen()
    {
        SizeI size = Display.Primary.Size;

        await size.Should().BeEqualTo(new SizeI(OffscreenWidth, OffscreenHeight));
    }

    [Test]
    [OffscreenOnly]
    public async Task UsableAreaShouldBeTheWholeScreenWhenTheSystemDoesNotSay()
    {
        RectI area = Display.Primary.UsableArea;

        await area.Should().BeEqualTo(new RectI(0, 0, OffscreenWidth, OffscreenHeight));
    }

    [Test]
    [OffscreenOnly]
    public async Task UsableAreaInPixelsShouldBeTheUsableAreaAtAScaleOf1()
    {
        RectI pixels = Display.Primary.UsableAreaInPixels;

        await pixels.Should().BeEqualTo(new RectI(0, 0, OffscreenWidth, OffscreenHeight));
    }

    [Test]
    public async Task UsableAreaShouldFitInsideEveryScreen()
    {
        IReadOnlyList<Display> screens = Display.GetAll();

        bool everyAreaFits = screens.All(static screen => new RectI(PointI.Zero, screen.Size).Contains(screen.UsableArea));

        await everyAreaFits.Should().BeTrue();
    }

    [Test]
    public async Task GetAllShouldContainThePrimaryScreen()
    {
        bool found = Display.GetAll().Contains(Display.Primary);

        await found.Should().BeTrue();
    }

    [Test]
    [OffscreenOnly]
    public async Task GetAllShouldHoldOnlyThePrimaryScreen()
    {
        IReadOnlyList<Display> all = Display.GetAll();

        await all.Count.Should().BeEqualTo(1);
        await all[0].Should().BeEqualTo(Display.Primary);
    }

    [Test]
    public async Task PrimaryShouldThrowWhenTheEngineIsNotStarted()
    {
        _session.Dispose();

        await Assert.That(static () => Display.Primary)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The screens are read only while the game runs. Use them from Initialize until it exits.");
    }

    [Test]
    public async Task GetAllShouldThrowWhenTheEngineIsNotStarted()
    {
        _session.Dispose();

        await Assert.That(static () => Display.GetAll())
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The screens are read only while the game runs. Use them from Initialize until it exits.");
    }

    [Test]
    public async Task ConnectedShouldThrowOnceTheEngineIsStopped()
    {
        Display primary = Display.Primary;
        _session.Dispose();

        await Assert.That(() => primary.Connected)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The screens are read only while the game runs. Use them from Initialize until it exits.");
    }

    [Test]
    public async Task NameShouldThrowOnceTheEngineIsStopped()
    {
        Display primary = Display.Primary;
        _session.Dispose();

        await Assert.That(() => primary.Name)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The screens are read only while the game runs. Use them from Initialize until it exits.");
    }

    [Test]
    public async Task EqualsShouldReturnTrueForTheSameScreen()
    {
        Display display = Display.Primary;

        bool result = display.Equals(Display.Primary);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldReturnFalseForAnotherScreen()
    {
        Display display = Display.Primary;

        bool result = display.Equals(new Display(SDLVideo.UnpluggedDisplayId));

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnTrueForTheSameScreenBoxed()
    {
        Display display = Display.Primary;
        object boxed = Display.Primary;

        bool result = display.Equals(boxed);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForNull()
    {
        Display display = Display.Primary;

        bool result = display.Equals(null);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task EqualsObjectShouldReturnFalseForAnotherType()
    {
        Display display = Display.Primary;
        object key = display.Key;

        bool result = display.Equals(key);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task GetHashCodeShouldMatchForTheSameScreen()
    {
        int expected = Display.Primary.GetHashCode();

        int hash = Display.Primary.GetHashCode();

        await hash.Should().BeEqualTo(expected);
    }

    [Test]
    public async Task EqualityShouldReturnTrueForTheSameScreen()
    {
        Display display = Display.Primary;

        bool result = display == Display.Primary;

        await result.Should().BeTrue();
    }

    [Test]
    public async Task EqualityShouldReturnFalseForAnotherScreen()
    {
        Display display = Display.Primary;

        bool result = display == new Display(SDLVideo.UnpluggedDisplayId);

        await result.Should().BeFalse();
    }

    [Test]
    public async Task InequalityShouldReturnTrueForAnotherScreen()
    {
        bool result = Display.Primary != new Display(SDLVideo.UnpluggedDisplayId);

        await result.Should().BeTrue();
    }

    [Test]
    public async Task InequalityShouldReturnFalseForTheSameScreen()
    {
        Display primary = Display.Primary;

        bool result = primary != Display.Primary;

        await result.Should().BeFalse();
    }

    [Test]
    public async Task FindShouldGiveBackEveryScreenFromItsKey()
    {
        IReadOnlyList<Display> screens = Display.GetAll();

        bool everyKeyFindsItsScreen = screens.All(static screen => Display.Find(screen.Key) == screen);

        await everyKeyFindsItsScreen.Should().BeTrue();
    }

    [Test]
    public async Task FindShouldGiveNullForAnUnknownName()
    {
        Display? display = Display.Find("No Such Screen");

        await display.Should().BeNull();
    }

    [Test]
    public async Task FindShouldThrowForANullKey()
    {
        await Assert.That(static () => Display.Find(null!))
                    .ThrowsExactly<ArgumentNullException>();
    }

    [Test]
    [OffscreenOnly]
    public async Task FindShouldGiveTheRemainingScreenWhenTheSecondIsGone()
    {
        Display primary = Display.Primary;

        bool found = Display.Find($"{primary.Name} #2") == primary;

        await found.Should().BeTrue();
    }

    [Test]
    [OffscreenOnly]
    public async Task UsableAreaShouldLeaveOutWhatTheSystemReserves()
    {
        const string TaskbarOf40 = "0,0,1024,728";
        const string UsableBoundsHint = NativeNames.DisplayUsableBounds;
        SDLHints.Set(UsableBoundsHint, TaskbarOf40);

        try
        {
            RectI area = Display.Primary.UsableArea;

            await area.Should().BeEqualTo(new RectI(0, 0, OffscreenWidth, OffscreenHeight - 40));
        }
        finally
        {
            SDLHints.Reset(UsableBoundsHint);
        }
    }

    [Test]
    public async Task ForgetShouldReturnTrueForAScreenWhoseNameWasRead()
    {
        Display display = Display.Primary;
        _ = display.Name;

        bool forgotten = Display.Forget(display);

        await forgotten.Should().BeTrue();
    }

    [Test]
    public async Task ForgetShouldReturnFalseForAScreenWhoseNameWasNeverRead()
    {
        Display unplugged = new(SDLVideo.UnpluggedDisplayId);

        bool forgotten = Display.Forget(unplugged);

        await forgotten.Should().BeFalse();
    }

    [Test]
    public async Task NameShouldBeReadAgainOnceTheScreenIsForgotten()
    {
        Display display = Display.Primary;
        string name = display.Name;
        _ = Display.Forget(display);

        await display.Name.Should().BeEqualTo(name);
    }

    [Test]
    public async Task StopShouldForgetTheNamesOfTheScreens()
    {
        Display display = Display.Primary;
        _ = display.Name;

        _session.Dispose();
        bool forgotten = Display.Forget(display);

        await forgotten.Should().BeFalse();
    }

    [Test]
    public async Task NameShouldThrowFromAnotherThread()
    {
        Display primary = Display.Primary;

        await Assert.That(() => OtherThread.Call(() => _ = primary.Name))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task ToStringShouldGiveTheNameOfTheScreen()
    {
        Display primary = Display.Primary;

        string text = primary.ToString();

        await text.Should().BeEqualTo(primary.Name);
    }

    [Test]
    public async Task ToStringShouldGiveTheNameAlreadyReadFromAnotherThread()
    {
        Display primary = Display.Primary;
        string name = primary.Name;
        string text = string.Empty;

        OtherThread.Call(() => text = primary.ToString());

        await text.Should().BeEqualTo(name);
    }

    [Test]
    public async Task ToStringShouldGiveTheIdOfAScreenThatIsGone()
    {
        Display unplugged = new(SDLVideo.UnpluggedDisplayId);

        string text = unplugged.ToString();

        await text.Should().BeEqualTo($"Display {SDLVideo.UnpluggedDisplayId}");
    }

    [Test]
    public async Task ToStringShouldNameTheScreenInTheEventsAboutIt()
    {
        Display primary = Display.Primary;

        string text = new DisplayAdded(primary).ToString();

        await text.Should().BeEqualTo($"DisplayAdded {{ Display = {primary.Name} }}");
    }
}
