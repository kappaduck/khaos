// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Marshalling;
using KappaDuck.Khaos.Tests.Helpers.Assertions;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Interop.SDL.Marshalling;

internal sealed partial class OwnedBufferMarshallerTests
{
    [Test]
    public async Task AllocateContainerForManagedElementsShouldOwnTheNativeElements()
    {
        int[] expected = [1, 2, 3];
        int* native = SDLMemory.Copy(expected);

        using OwnedBuffer<int> buffer = unsafe (OwnedBufferMarshaller<int, int>.AllocateContainerForManagedElements(native, expected.Length));

        int[] values = buffer.Span.ToArray();

        await values.Should().BeEquivalentTo(expected, EqualityComparer<int>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task AllocateContainerForManagedElementsShouldBeEmptyWhenThePointerIsNull()
    {
        using OwnedBuffer<int> buffer = unsafe (OwnedBufferMarshaller<int, int>.AllocateContainerForManagedElements(null, 3));

        await buffer.Length.Should().BeZero();
    }

    [Test]
    public async Task AllocateContainerForManagedElementsShouldRejectAnElementOfAnotherSize()
    {
        await Assert.That(static () =>
        {
            byte* native = SDLMemory.Copy<byte>([1, 2, 3, 4]);
            using OwnedBuffer<int> buffer = unsafe (OwnedBufferMarshaller<int, byte>.AllocateContainerForManagedElements(native, 4));
        }).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task AllocateContainerForManagedElementsShouldFreeTheElementsItRejects()
    {
        using SDLAllocationScope allocations = SDLAllocations.Track();

        await Assert.That(static () =>
        {
            byte* native = SDLMemory.Copy<byte>([1, 2, 3, 4]);
            using OwnedBuffer<int> buffer = unsafe (OwnedBufferMarshaller<int, byte>.AllocateContainerForManagedElements(native, 4));
        }).ThrowsExactly<InvalidOperationException>();

        await allocations.Should().BeFreed();
    }

    [Test]
    public async Task GetManagedValuesDestinationShouldBeEmpty()
    {
        int* native = SDLMemory.Copy([1, 2, 3]);
        using OwnedBuffer<int> buffer = unsafe (OwnedBufferMarshaller<int, int>.AllocateContainerForManagedElements(native, 3));

        Span<int> destination = OwnedBufferMarshaller<int, int>.GetManagedValuesDestination(in buffer);

        await destination.IsEmpty.Should().BeTrue();
    }

    [Test]
    public async Task GetUnmanagedValuesSourceShouldBeEmpty()
    {
        int[] native = [1, 2, 3];
        ReadOnlySpan<int> source;

        fixed (int* ptr = native)
            source = unsafe (OwnedBufferMarshaller<int, int>.GetUnmanagedValuesSource(ptr, native.Length));

        await source.IsEmpty.Should().BeTrue();
    }

    [Test]
    [NotInParallel(Sequential.Engine)]
    public async Task ReturnShouldHandOverTheArrayThatSDLAllocated()
    {
        using NativeSession session = TestEngine.StartSession(new AppMetadata { Name = "OwnedBufferMarshaller" });
        using OwnedBuffer<uint> screens = GetDisplays(out int count);

        await count.Should().BeGreaterThan(0);
        await screens.Length.Should().BeEqualTo(count);
    }

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetDisplays")]
    [return: MarshalUsing(typeof(OwnedBufferMarshaller<,>), CountElementName = nameof(count))]
    private static safe partial OwnedBuffer<uint> GetDisplays(out int count);
}
