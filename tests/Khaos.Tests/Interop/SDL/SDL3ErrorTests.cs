// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL;
using System.Runtime.InteropServices;

namespace KappaDuck.Khaos.Tests.Interop.SDL;

internal sealed partial class SDL3ErrorTests
{
    [Test]
    public async Task FailedShouldGiveTheErrorOfTheSystemWhenTheCallFailed()
    {
        bool failed = SDL3.Failed(GetWindowIdOfNoWindow() != 0, out string? reason);

        await failed.Should().BeTrue();
        await reason.Should().NotBeEmpty();
    }

    [Test]
    public async Task FailedShouldGiveNoReasonWhenTheCallSucceededAfterAnError()
    {
        _ = GetWindowIdOfNoWindow();

        bool failed = SDL3.Failed(true, out string? reason);

        await failed.Should().BeFalse();
        await reason.Should().BeNull();
    }

    [Test]
    public async Task ThrowIfFailedShouldNotThrowWhenTheCallSucceeded()
    {
        await Assert.That(static () => SDL3.ThrowIfFailed(true))
                    .ThrowsNothing();
    }

    [Test]
    public async Task ThrowIfFailedShouldThrowAPlatformExceptionWhenTheCallFailed()
    {
        await Assert.That(static () => SDL3.ThrowIfFailed(false))
                    .ThrowsExactly<PlatformException>();
    }

    [Test]
    public async Task ThrowIfFailedShouldNameTheCallInTheMessage()
    {
        PlatformException exception = Assert.ThrowsExactly<PlatformException>(static () => SDL3.ThrowIfFailed(Hide(false)));

        await exception.Message.Should().StartWith("Hide(false) failed: ");
    }

    [Test]
    public async Task ThrowIfNullShouldReturnThePointerWhenItIsNotNull()
    {
        int* pointer = SDLMemory.Copy([42]);

        int* result = SDL3.ThrowIfNull(pointer);
        unsafe { SDL3.Free(pointer); }

        bool same = result == pointer;
        await same.Should().BeTrue();
    }

    [Test]
    public async Task ThrowIfNullShouldThrowWhenThePointerIsNull()
    {
        await Assert.That(static () => SDL3.ThrowIfNull<int>(null))
                    .ThrowsExactly<PlatformException>();
    }

    [Test]
    public async Task ThrowIfNullShouldReturnTheTextWhenItIsNotNull()
    {
        const string? name = "DELL U2720Q";

        string text = SDL3.ThrowIfNull(name);

        await text.Should().BeEqualTo(name);
    }

    [Test]
    public async Task ThrowIfNullShouldThrowWhenTheTextIsNull()
    {
        await Assert.That(static () => SDL3.ThrowIfNull(null))
                    .ThrowsExactly<PlatformException>();
    }

    [Test]
    public async Task ThrowIfZeroShouldReturnTheIdWhenItIsNotZero()
    {
        const uint id = 7;

        uint result = SDL3.ThrowIfZero(id);

        await result.Should().BeEqualTo(id);
    }

    [Test]
    public async Task ThrowIfZeroShouldThrowWhenTheIdIsZero()
    {
        await Assert.That(static () => SDL3.ThrowIfZero(0u))
                    .ThrowsExactly<PlatformException>();
    }

    [Test]
    public async Task ThrowIfZeroShouldPutTheErrorOfTheSystemInTheMessage()
    {
        const string call = "GetWindowIdOfNoWindow() failed: ";

        PlatformException exception = Assert.ThrowsExactly<PlatformException>(static () => SDL3.ThrowIfZero(GetWindowIdOfNoWindow()));

        string error = exception.Message[call.Length..];
        await error.Should().NotBeEmpty();
    }

    [Test]
    public async Task ThrowIfNegativeShouldReturnTheCountWhenItIsZeroOrMore()
    {
        const int count = 0;

        int result = SDL3.ThrowIfNegative(count);

        await result.Should().BeEqualTo(count);
    }

    [Test]
    public async Task ThrowIfNegativeShouldThrowWhenTheCountIsNegative()
    {
        await Assert.That(static () => SDL3.ThrowIfNegative(-1L))
                    .ThrowsExactly<PlatformException>();
    }

    [Test]
    public async Task PlatformExceptionShouldBeAKhaosException()
    {
        Action check = static () => throw new PlatformException("The window could not be created.");

        await check.Should().Throw<KhaosException>();
    }

    private static bool Hide(bool succeeded) => succeeded;

    private static uint GetWindowIdOfNoWindow() => unsafe (GetWindowId(null));

    /// <safety>
    /// <paramref name="window"/> must be null or a window SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetWindowID")]
    private static unsafe partial uint GetWindowId(void* window);
}
