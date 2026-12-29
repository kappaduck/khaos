// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Marshalling;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace KappaDuck.Khaos.Tests.Interop.SDL.Marshalling;

internal sealed partial class BorrowedSpanMarshallerTests
{
    [Test]
    public async Task AllocateContainerForManagedElementsShouldReadTheNativeElementsInPlace()
    {
        byte[] array = [1, 0, 1];
        ReadOnlySpan<byte> bytes;

        fixed (byte* ptr = array)
            bytes = unsafe (BorrowedSpanMarshaller<byte, byte>.AllocateContainerForManagedElements(ptr, array.Length));

        bool same = Unsafe.AreSame(ref unsafe (MemoryMarshal.GetReference(bytes)), ref array[0]);

        await same.Should().BeTrue();
        await bytes.Length.Should().BeEqualTo(array.Length);
    }

    [Test]
    public async Task AllocateContainerForManagedElementsShouldBeEmptyWhenThePointerIsNull()
    {
        ReadOnlySpan<byte> bytes = unsafe (BorrowedSpanMarshaller<byte, byte>.AllocateContainerForManagedElements(null, 3));

        await bytes.IsEmpty.Should().BeTrue();
    }

    [Test]
    public async Task AllocateContainerForManagedElementsShouldRejectAnElementOfAnotherSize()
    {
        await Assert.That(static () =>
        {
            unsafe
            {
                _ = BorrowedSpanMarshaller<int, byte>.AllocateContainerForManagedElements(null, 0);
            }
        }).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task AllocateContainerForManagedElementsShouldReadTheArrayThatSDLKeepsInPlace()
    {
        ReadOnlySpan<byte> first = GetKeyboardState(out int count);
        ReadOnlySpan<byte> second = GetKeyboardState(out _);

        bool overlaps = first.Overlaps(second, out int offset);

        await first.Length.Should().BeEqualTo(count);
        await overlaps.Should().BeTrue();
        await offset.Should().BeZero();
    }

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetKeyboardState")]
    [return: MarshalUsing(typeof(BorrowedSpanMarshaller<,>), CountElementName = nameof(count))]
    private static safe partial ReadOnlySpan<byte> GetKeyboardState(out int count);
}
